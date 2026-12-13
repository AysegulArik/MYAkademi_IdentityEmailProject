using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAkademi_IdentityEmailProject.Context;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;
using System.Globalization;

namespace MYAkademi_IdentityEmailProject.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var email = user.Email;

            var inbox = _context.Messages.Where(m =>
                m.ReceiverEmail == email && !m.IsTrashedByReceiver && !m.IsDraft);
            var sent = _context.Messages.Where(m =>
                m.SenderEmail == email && !m.IsTrashedBySender && !m.IsDraft);

           
            const int days = 30;
            var since = DateTime.Today.AddDays(-(days - 1));
            var receivedDates = await inbox.Where(m => m.SendDate >= since).Select(m => m.SendDate).ToListAsync();
            var sentDates = await sent.Where(m => m.SendDate >= since).Select(m => m.SendDate).ToListAsync();

            var tr = new CultureInfo("tr-TR");
            var model = new DashboardViewModel
            {
                FirstName = user.Name ?? user.UserName ?? "",
                InboxCount = await inbox.CountAsync(),
                UnreadCount = await inbox.CountAsync(m => !m.IsRead),
                StarredCount = await inbox.CountAsync(m => m.IsFavorite),
                SentCount = await sent.CountAsync(),
                DraftCount = await _context.Messages.CountAsync(m => m.SenderEmail == email && m.IsDraft),
                TodayCount = receivedDates.Count(d => d.Date == DateTime.Today),

                LastMessages = await inbox.Include(m => m.Category)
                    .OrderByDescending(m => m.SendDate).Take(5).ToListAsync(),

                Categories = await inbox
                    .GroupBy(m => m.Category != null ? m.Category.CategoryName : "Kategorisiz")
                    .Select(g => new CategoryStat { Name = g.Key, Count = g.Count() })
                    .OrderByDescending(c => c.Count)
                    .ToListAsync()
            };

            for (var i = 0; i < days; i++)
            {
                var day = since.AddDays(i);
                model.TrafficLabels.Add(day.ToString("d MMM", tr));
                model.TrafficReceived.Add(receivedDates.Count(d => d.Date == day));
                model.TrafficSent.Add(sentDates.Count(d => d.Date == day));
            }

            return View(model);
        }
    }
}