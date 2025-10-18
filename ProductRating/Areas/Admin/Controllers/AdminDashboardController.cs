using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductRating.DataAccess.Repository;
using ProductRating.DataAcess.Data;
using ProductRating.Models;
using ProductRating.Models.ViewModels;
using ProductRating.Utility;
using Serilog;
using System.Diagnostics;

namespace ProductRatingWeb.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "SuperAdmin")]
public class AdminDashboardController : BaseController
{
    public AdminDashboardController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<AdminDashboardController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
    {
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<PartialViewResult> Summary()
    {
        DashboardVM DashboardVM = new DashboardVM()
        {
            CategoryCount = await _MainRepo._CategoryRepo.GetList().CountAsync(),
            ProductCount = await _MainRepo._ProductRepo.GetList().CountAsync(),
            TotalRating = await _MainRepo._RatingRepo.GetList().CountAsync(),
        };

        return PartialView(DashboardVM);
    }

    public async Task<PartialViewResult> LatestReview()
    {
        var dataList = await _MainRepo._RatingRepo.GetList().OrderByDescending(x => x.rat01created_date).Take(10).ToListAsync();
        return PartialView(dataList);
    }
}
