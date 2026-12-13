using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAkademi_IdentityEmailProject.Context;
using MYAkademi_IdentityEmailProject.Entities;
using MYAkademi_IdentityEmailProject.Models;

namespace MYAkademi_IdentityEmailProject.ViewComponents
{
    public class _MessageLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageLayoutSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new SidebarViewModel
            {
                Categories = await _context.Categories.ToListAsync()
            };

            var user = await _userManager.GetUserAsync(UserClaimsPrincipal);
            if (user != null)
            {
                var email = user.Email;

                model.UnreadCount = await _context.Messages.CountAsync(m =>
                    m.ReceiverEmail == email && !m.IsRead && !m.IsTrashedByReceiver && !m.IsDraft);

                model.StarredCount = await _context.Messages.CountAsync(m =>
                    m.ReceiverEmail == email && m.IsFavorite && !m.IsTrashedByReceiver && !m.IsDraft);

                model.TrashCount = await _context.Messages.CountAsync(m =>
                    (m.ReceiverEmail == email && m.IsTrashedByReceiver && !m.IsDeletedByReceiver) ||
                    (m.SenderEmail == email && m.IsTrashedBySender && !m.IsDeletedBySender));

                model.DraftCount = await _context.Messages.CountAsync(m =>
                     m.SenderEmail == email && m.IsDraft);
            }

            return View(model);
        }
    }
}