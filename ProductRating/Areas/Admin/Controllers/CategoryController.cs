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

namespace ProductRatingWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SuperAdmin")]
    public class CategoryController : BaseController
    {
        public CategoryController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<CategoryController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
        {
        }

        public async Task<IActionResult> Index()
        {
            var dataList = await _MainRepo._CategoryRepo.GetListWithInactive().OrderBy(x => x.prd01name).ToListAsync();
            return View(dataList);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create(long? id)
        {
            prd01category prd01category = null;
            if (id != null)
            {
                prd01category = await _MainRepo._CategoryRepo.GetDetailAsync(id.Value);
            }
            if (prd01category == null)
            {
                prd01category = new prd01category();
            }
            InitCommon(prd01category);
            return View(prd01category);
        }

        private void InitCommon(prd01category prd01category)
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Save(prd01category prd01category)
        {
            try
            {

                bool IsUpdate = true;
                var old_data = await _MainRepo._CategoryRepo.GetDetailAsync(prd01category.prd01uin);
                if (old_data == null)
                {
                    IsUpdate = false;
                    old_data = new prd01category();
                }

                old_data.prd01name = prd01category.prd01name;
                old_data.prd01status = prd01category.prd01status;
                old_data.prd01description = prd01category.prd01description;
                old_data.prd01display_order = prd01category.prd01display_order;

                if (IsUpdate)
                {
                    await _MainRepo._CategoryRepo.Update(old_data);
                }
                else
                {
                    await _MainRepo._CategoryRepo.Create(old_data);
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Updated Successfully" });
        }

        public async Task<JsonResult> Delete(long id)
        {
            try
            {
                var old_data = await _MainRepo._CategoryRepo.GetDetailAsync(id);
                old_data.prd01deleted = true;
                await _MainRepo._CategoryRepo.Update(old_data);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Deleted Successfully", id = id });
        }
    }
}
