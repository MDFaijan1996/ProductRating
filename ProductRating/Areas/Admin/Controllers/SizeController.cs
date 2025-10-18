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
    public class SizeController : BaseController
    {
        public SizeController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<SizeController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
        {
        }

        public async Task<IActionResult> Index()
        {
            var dataList = await _MainRepo._SizeRepo.GetListWithInactive().OrderBy(x => x.prd00size_name).ToListAsync();
            return View(dataList);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create(int? id)
        {
            prd00size prd00size = null;
            if (id != null)
            {
                prd00size = await _MainRepo._SizeRepo.GetDetailAsync(id.Value);
            }
            if (prd00size == null)
            {
                prd00size = new prd00size();
            }
            InitCommon(prd00size);
            return View(prd00size);
        }

        private void InitCommon(prd00size prd00size)
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Save(prd00size prd00size)
        {
            try
            {

                bool IsUpdate = true;
                var old_data = await _MainRepo._SizeRepo.GetDetailAsync(prd00size.prd00uin);
                if (old_data == null)
                {
                    IsUpdate = false;
                    old_data = new prd00size();
                }

                old_data.prd00size_name = prd00size.prd00size_name;
                old_data.prd00status = prd00size.prd00status;

                if (IsUpdate)
                {
                    await _MainRepo._SizeRepo.Update(old_data);
                }
                else
                {
                    await _MainRepo._SizeRepo.Create(old_data);
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Updated Successfully" });
        }

        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                var old_data = await _MainRepo._SizeRepo.GetDetailAsync(id);
                old_data.prd00deleted = true;
                await _MainRepo._SizeRepo.Update(old_data);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Deleted Successfully", id = id });
        }
    }
}
