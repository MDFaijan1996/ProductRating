using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using ProductRating.Utility;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductRating.Models.ViewModels;

namespace ProductRatingWeb.ViewComponents
{
    public class ProfileViewComponent : ViewComponent
    {
        private readonly SystemInfoForSession _ActiveSession;

        public ProfileViewComponent(SystemInfoForSession activeSession)
        {
            _ActiveSession = activeSession;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Default", _ActiveSession.UserName);
        }
    }
}
