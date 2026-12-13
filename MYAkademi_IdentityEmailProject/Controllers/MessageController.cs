using Ganss.Xss;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MYAkademi_IdentityEmailProject.Context;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;
using System.Globalization;
using System.Net;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public MessageController(EmailContext context, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var values = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.ReceiverEmail == user.Email && !m.IsTrashedByReceiver && !m.IsDraft)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            return View(values);
        }

        public async Task<IActionResult> Sendbox()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var values = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.SenderEmail == user.Email && !m.IsTrashedBySender && !m.IsDraft)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            return View(values);
        }
        public async Task<IActionResult> Starred()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var values = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.ReceiverEmail == user.Email
                            && m.IsFavorite
                            && !m.IsTrashedByReceiver
                            && !m.IsDraft)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            return View(values);
        }
        public async Task<IActionResult> Trash()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var values = await _context.Messages
                .Include(m => m.Category)
                .Where(m =>!m.IsDraft && (m.ReceiverEmail == user.Email && m.IsTrashedByReceiver && !m.IsDeletedByReceiver)
                         || (m.SenderEmail == user.Email && m.IsTrashedBySender && !m.IsDeletedBySender))
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewBag.UserEmail = user.Email;
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(List<int> ids)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var messages = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) &&
                            (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email) && !m.IsDraft)
                .ToListAsync();

            foreach (var m in messages)
            {
                if (m.ReceiverEmail == user.Email && !m.IsDeletedByReceiver) m.IsTrashedByReceiver = false;
                if (m.SenderEmail == user.Email && !m.IsDeletedBySender) m.IsTrashedBySender = false;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteForever(List<int> ids)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var messages = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) &&
                            (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email) && !m.IsDraft)
                .ToListAsync();

            foreach (var m in messages)
            {
                
                if (m.ReceiverEmail == user.Email && m.IsTrashedByReceiver) m.IsDeletedByReceiver = true;
                if (m.SenderEmail == user.Email && m.IsTrashedBySender) m.IsDeletedBySender = true;
            }

           
            _context.Messages.RemoveRange(messages.Where(m => m.IsDeletedByReceiver && m.IsDeletedBySender));

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrashFromSent(List<int> ids)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var messages = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) && m.SenderEmail == user.Email && !m.IsDraft)
                .ToListAsync();

            foreach (var m in messages)
                m.IsTrashedBySender = true;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage(int? draftId, int? replyId, int? forwardId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var model = new CreateMessageViewModel();

            if (draftId.HasValue)
            {
                var draft = await _context.Messages.FirstOrDefaultAsync(m =>
                    m.MessageId == draftId && m.SenderEmail == user.Email && m.IsDraft);
                if (draft == null) return NotFound();

                model.DraftId = draft.MessageId;
                model.ReceiverEmail = draft.ReceiverEmail;
                model.Subject = draft.Subject;
                model.MessageDetail = draft.MessageDetail;
                model.CategoryId = draft.CategoryId ?? 0;
            }
            else if (replyId.HasValue || forwardId.HasValue)
            {
                var sourceId = replyId ?? forwardId!.Value;

                var original = await _context.Messages.FirstOrDefaultAsync(m =>
                    m.MessageId == sourceId && !m.IsDraft &&
                    ((m.ReceiverEmail == user.Email && !m.IsDeletedByReceiver) ||
                     (m.SenderEmail == user.Email && !m.IsDeletedBySender)));
                if (original == null) return NotFound();

                var tr = new CultureInfo("tr-TR");
                var quotedBody = new HtmlSanitizer().Sanitize(original.MessageDetail ?? "");
                var header = $"<p><br></p><hr><p>Kimden: {WebUtility.HtmlEncode(original.SenderEmail)}<br>" +
                             $"Tarih: {original.SendDate.ToString("d MMMM yyyy HH:mm", tr)}<br>" +
                             $"Konu: {WebUtility.HtmlEncode(original.Subject)}</p>";

                model.MessageDetail = header + "<blockquote>" + quotedBody + "</blockquote>";
                model.CategoryId = original.CategoryId ?? 0;

                if (replyId.HasValue)
                {
                    
                    model.ReceiverEmail = original.SenderEmail == user.Email ? original.ReceiverEmail : original.SenderEmail;
                    model.Subject = original.Subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
                        ? original.Subject : "Re: " + original.Subject;
                }
                else
                {
                    model.Subject = original.Subject.StartsWith("Fwd:", StringComparison.OrdinalIgnoreCase)
                        ? original.Subject : "Fwd: " + original.Subject;
                }
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(CreateMessageViewModel model, string? submitType)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var isDraft = submitType == "draft";

            var sanitizer = new HtmlSanitizer();
            model.MessageDetail = sanitizer.Sanitize(model.MessageDetail ?? "");

            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == model.CategoryId);

            if (isDraft)
            {
               
                ModelState.Clear();
                if ((model.Subject?.Length ?? 0) > 200)
                    ModelState.AddModelError(nameof(model.Subject), "Konu en fazla 200 karakter olabilir.");
            }
            else if (!categoryExists)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Geçerli bir kategori seçin.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
                return View(model);
            }

            
            Message? message = null;
            if (model.DraftId.HasValue)
            {
                message = await _context.Messages.FirstOrDefaultAsync(m =>
                    m.MessageId == model.DraftId && m.SenderEmail == user.Email && m.IsDraft);
                if (message == null) return NotFound();
            }

            
            if (!isDraft)
            {
                var receiverIsRegistered = await _userManager.FindByEmailAsync(model.ReceiverEmail) != null;
                if (!receiverIsRegistered)
                {
                    try
                    {
                        await SendExternalMailAsync(user, model);
                    }
                    catch
                    {
                        ModelState.AddModelError(string.Empty, "E-posta gönderilemedi. Adresi kontrol edip tekrar deneyin.");
                        ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
                        return View(model);
                    }
                }
            }

            if (message == null)
            {
                message = new Message { SenderEmail = user.Email };
                _context.Messages.Add(message);
            }

            message.ReceiverEmail = model.ReceiverEmail ?? "";
            message.Subject = model.Subject ?? "";
            message.MessageDetail = model.MessageDetail;
            message.CategoryId = categoryExists ? model.CategoryId : null;
            message.SendDate = DateTime.Now;
            message.IsDraft = isDraft;

            if (!isDraft)
            {
                message.IsRead = false;
                message.IsFavorite = false;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(isDraft ? "Drafts" : "Sendbox");
        }


        public async Task<IActionResult> Detail(int id, string? from)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

           
            var message = await _context.Messages
                         .Include(m => m.Category)
                         .FirstOrDefaultAsync(m => m.MessageId == id && !m.IsDraft &&
                         ((m.ReceiverEmail == user.Email && !m.IsDeletedByReceiver) ||
                         (m.SenderEmail == user.Email && !m.IsDeletedBySender)));

            if (message == null)
                return NotFound();

           
            if (message.ReceiverEmail == user.Email && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            ViewBag.From = from;
            ViewBag.IsSent = message.SenderEmail == user.Email && message.ReceiverEmail != user.Email;
            var otherQuery = _context.Messages.Where(m => m.MessageId != message.MessageId && !m.IsDraft);

            otherQuery = (message.SenderEmail == user.Email && message.ReceiverEmail != user.Email)
                ? otherQuery.Where(m => m.SenderEmail == user.Email && !m.IsTrashedBySender)
                : otherQuery.Where(m => m.ReceiverEmail == user.Email && !m.IsTrashedByReceiver);

            ViewBag.OtherMessages = await otherQuery
                .OrderByDescending(m => m.SendDate)
                .Take(4)
                .ToListAsync();
            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStar(int id, bool starred)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.MessageId == id && m.ReceiverEmail == user.Email && !m.IsDraft);

            if (message == null) return NotFound();

            message.IsFavorite = starred;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(List<int> ids) => await SetRead(ids, true);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnread(List<int> ids) => await SetRead(ids, false);

        private async Task<IActionResult> SetRead(List<int> ids, bool isRead)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

           
            var messages = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) && m.ReceiverEmail == user.Email && !m.IsDraft)
                .ToListAsync();

            foreach (var m in messages)
                m.IsRead = isRead;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(List<int> ids)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var messages = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) && m.ReceiverEmail == user.Email && !m.IsDraft)
                .ToListAsync();

            foreach (var m in messages)
                m.IsTrashedByReceiver = true;

            await _context.SaveChangesAsync();
            return Ok();
        }

        private async Task SendExternalMailAsync(AppUser sender, CreateMessageViewModel model)
        {
            var smtp = _configuration.GetSection("Smtp");

            var message = new MimeMessage();
           
            message.From.Add(new MailboxAddress($"{sender.Name} {sender.Surname} (Mailora)", smtp["Username"]));
            message.ReplyTo.Add(new MailboxAddress($"{sender.Name} {sender.Surname}", sender.Email));
            message.To.Add(MailboxAddress.Parse(model.ReceiverEmail));
            message.Subject = model.Subject;
            message.Body = new BodyBuilder { HtmlBody = model.MessageDetail }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(smtp["Host"], int.Parse(smtp["Port"]!), SecureSocketOptions.StartTls);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(smtp["Username"], smtp["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task<IActionResult> Drafts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var values = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.SenderEmail == user.Email && m.IsDraft)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewBag.UserEmail = user.Email;
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDraft(List<int> ids)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var drafts = await _context.Messages
                .Where(m => ids.Contains(m.MessageId) && m.SenderEmail == user.Email && m.IsDraft)
                .ToListAsync();

            _context.Messages.RemoveRange(drafts);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
