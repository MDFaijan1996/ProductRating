using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ProductRatingWeb.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class EmailNotConfirmedModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public EmailNotConfirmedModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [Required]
        [BindProperty]
        public string Email { get; set; } = "";

        public IActionResult OnGet(string email = "")
        {
            Email = email;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user != null && !await _userManager.IsEmailConfirmedAsync(user))
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code = token },
                    protocol: Request.Scheme);

                //await _emailSender.SendEmailAsync("Confirm your email",
                //    $"Please confirm your account by <a href='{callbackUrl}'>clicking here</a>.", Email);
                TempData["Message"] = "A new confirmation email has been sent.";
            }

            return RedirectToPage("./Login");
        }
    }
}
