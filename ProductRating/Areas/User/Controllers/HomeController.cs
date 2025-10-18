using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductRating.DataAccess.Repository;
using ProductRating.DataAcess.Data;
using ProductRating.Models;
using ProductRating.Models.ViewModels;
using ProductRating.Utility;
using ProductRatingWeb.Areas.Admin.Controllers;
using Serilog;
using System.Diagnostics;

namespace ProductRatingWeb.Areas.User.Controllers;

[Area("User")]
[AllowAnonymous]
public class HomeController : BaseController
{
    private readonly SignInManager<IdentityUser> _signInManager;

    public HomeController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<HomeController> logger, MainRepo MainRepo, SignInManager<IdentityUser> signInManager) : base(db, ActiveSession, logger, MainRepo)
    {
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index(long? id)
    {
        var dataList = await _MainRepo._CategoryRepo.GetList().OrderBy(x => x.prd01display_order).ToListAsync();
        return View(dataList);
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        _ActiveSession.IsLoggedIn = false;
        return RedirectToAction("Index", "Home");
    }

    public async Task<PartialViewResult> ProductList(long id)
    {
        var dataList = await _MainRepo._ProductRepo.GetList().Where(x => x.prd02prd01uin == id).ToListAsync();
        return PartialView(dataList);
    }

    public async Task<PartialViewResult> Rating(long id)
    {
        var data = await _MainRepo._ProductRepo.GetDetailAsync(id);
        return PartialView(data);
    }

    public async Task<JsonResult> SubmitReview(rat01rating_reviews rat01rating_reviews)
    {
        try
        {
            bool IsUpdate = true;
            var old_data = await _MainRepo._RatingRepo.GetDetailAsync(rat01rating_reviews.rat01uin);
            if (old_data == null)
            {
                IsUpdate = false;
                old_data = new rat01rating_reviews();
            }

            old_data.rat01prd02uin = rat01rating_reviews.rat01prd02uin;
            old_data.rat01message = rat01rating_reviews.rat01message;
            old_data.rat01rating = rat01rating_reviews.rat01rating;

            if (IsUpdate)
            {
                await _MainRepo._RatingRepo.Update(old_data);
            }
            else
            {
                await _MainRepo._RatingRepo.Create(old_data);
            }
        }
        catch (Exception ex)
        {
            return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
        }
        return Json(new { Status = true, msg = "Your feedback has been submitted. Thank you!" });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
