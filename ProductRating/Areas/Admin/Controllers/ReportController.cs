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
using System.Data;
using System.Text;

namespace ProductRatingWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SuperAdmin")]
    public class ReportController : BaseController
    {
        public ReportController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<ReportController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
        {
        }

        public async Task<IActionResult> Index(SearchVM SearchVM)
        {
            var dataList = await GetReportData(SearchVM);
            var ReviewCategoryList = EnumHelper.GetEnumList<EnumReviewCategory>();
            ViewBag.ReviewCategoryId = new SelectList(ReviewCategoryList, "BindField", "DisplayField", SearchVM?.ReviewCategoryId);

            ViewBag.FromDate = SearchVM?.FromDate;
            ViewBag.ToDate = SearchVM?.ToDate;
            ViewBag.ReviewCategory = SearchVM?.ReviewCategoryId;

            return View(dataList);
        }

        private async Task<List<rat01rating_reviews>> GetReportData(SearchVM SearchVM)
        {
            var data = _MainRepo._RatingRepo.GetList();
            if (SearchVM != null && SearchVM.ReviewCategoryId != null)
            {
                double from_rating = 0, to_rating = 0;
                switch (SearchVM.ReviewCategoryId)
                {
                    case 0:
                        from_rating = 3;
                        to_rating = 6;
                        break;
                    case 1:
                        from_rating = 2;
                        to_rating = 3;
                        break;
                    case 2:
                        from_rating = 0;
                        to_rating = 2;
                        break;
                }
                data = data.Where(x => x.rat01rating >= from_rating && x.rat01rating < to_rating);
            }
            if (SearchVM != null && SearchVM.FromDate == null)
            {
                SearchVM.FromDate = _ActiveSession.CurrentDate.AddMonths(-1);
            }
            if (SearchVM != null && SearchVM.ToDate == null)
            {
                SearchVM.ToDate = _ActiveSession.CurrentDate;
            }

            data = data.Where(x => x.rat01created_date.Date >= SearchVM.FromDate.Value.Date && x.rat01created_date.Date <= SearchVM.ToDate.Value.Date);

            var dataList = await data.OrderByDescending(x => x.rat01created_date).ToListAsync();

            return dataList;
        }

        public async Task<IActionResult> DownloadCSV(SearchVM SearchVM)
        {
            var dataList = await GetReportData(SearchVM);

            var csv = new StringBuilder();
            csv.AppendLine("SN,Review Date,Product Name,Rating,Review,Review Category");
            int sn = 0;
            foreach (var data in dataList)
            {
                csv.AppendLine($"{++sn},{DateHelper.GetDateTime(data.rat01created_date)},{data.prd02product?.prd02name},{data.rat01rating},{data.rat01message},{data.GetCategory}");
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Report" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv");
        }
    }
}
