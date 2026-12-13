using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAkademi_IdentityEmailProject.Context;
using MYAkademi_IdentityEmailProject.Entities;

namespace MYAkademi_IdentityEmailProject.ViewComponents
{
    public class _MessageLayoutHeaderComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public _MessageLayoutHeaderComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(UserClaimsPrincipal);

            if (user != null)
            {
                var unread = _context.Messages.Where(m =>
                    m.ReceiverEmail == user.Email && !m.IsRead && !m.IsTrashedByReceiver && !m.IsDraft);

                ViewData["NotifCount"] = await unread.CountAsync();
                ViewData["Notifs"] = await unread.OrderByDescending(m => m.SendDate).Take(3).ToListAsync();
            }

            return View(user);
        }
    }
}