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
using System.Threading.Tasks;

namespace ProductRatingWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SuperAdmin")]
    public class ProductController : BaseController
    {
        public ProductController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<ProductController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
        {
        }

        public async Task<IActionResult> Index()
        {
            var dataList = await _MainRepo._CategoryRepo.GetListWithInactive().OrderBy(x => x.prd01name).ToListAsync();
            return View(dataList);
        }

        public async Task<PartialViewResult> ProductList(long id)
        {
            var dataList = await _MainRepo._ProductRepo.GetList().Include(x => x.prd03product_sizes).Where(x => x.prd02prd01uin == id).ToListAsync();
            return PartialView(dataList);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create(long? id)
        {
            prd02product? prd02product = await _MainRepo._ProductRepo.GetList().Include(x => x.prd03product_sizes).Include(x => x.prd04product_images).FirstOrDefaultAsync(x => x.prd02uin == id);
            if (prd02product == null)
            {
                prd02product = new prd02product();
            }
            await InitCommon(prd02product);
            return View(prd02product);
        }

        private async Task InitCommon(prd02product prd02product)
        {
            var Sizes = await _MainRepo._SizeRepo.GetList().ToListAsync();
            ViewBag.Sizes = new SelectList(Sizes, "prd00uin", "prd00size_name");

            var categories = await _MainRepo._CategoryRepo.GetList().ToListAsync();
            ViewBag.prd02prd01uin = new SelectList(categories, "prd01uin", "prd01name", prd02product.prd02prd01uin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Save(prd02product prd02product)
        {
            try
            {
                if (prd02product.prd04product_images == null || prd02product.prd04product_images.Count() == 0)
                {
                    throw new Exception("Please add at least one photo");
                }

                bool IsUpdate = true;
                var old_data = await _MainRepo._ProductRepo.GetDetailAsync(prd02product.prd02uin);
                if (old_data == null)
                {
                    IsUpdate = false;
                    old_data = new prd02product();
                }

                old_data.prd02prd01uin = prd02product.prd02prd01uin;
                old_data.prd02name = prd02product.prd02name;
                old_data.prd02status = prd02product.prd02status;
                old_data.prd02description = prd02product.prd02description;
                old_data.prd02display_order = prd02product.prd02display_order;
                old_data.prd02price = prd02product.prd02price;
                old_data.prd02quantity = prd02product.prd02quantity;
                old_data.prd02has_size = prd02product.prd02has_size;

                _db.prd03product_sizes.RemoveRange(old_data.prd03product_sizes);

                if (prd02product.prd02has_size)
                {
                    foreach (var data in prd02product.prd03product_sizes)
                    {
                        old_data.prd03product_sizes.Add(data);
                    }
                    old_data.prd02quantity = 0;
                    old_data.prd02price = 0;
                }
                string path = "/upload/product_image/";
                string file_path = Directory.GetCurrentDirectory() + path;
                if (!Directory.Exists(file_path))
                {
                    Directory.CreateDirectory(file_path);
                }

                var old_img = prd02product.prd04product_images.Where(x => x.prd04uin != 0 || x.SelectedFile != null).Select(x => x.prd04uin);
                var removed_data = old_data.prd04product_images.Where(x => !old_img.Contains(x.prd04uin)).ToList();

                _db.prd04product_images.RemoveRange(removed_data);

                string[] AllowedExt = Properties.Resources.ImageTypes.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var images in prd02product.prd04product_images.Where(x => x.SelectedFile != null))
                {
                    string fileName = await UploadFile(images.SelectedFile, file_path, AllowedExt);

                    prd04product_image prd04product_images = new prd04product_image()
                    {
                        prd04image_path = "~" + path,
                        prd04image_name = fileName,
                    };
                    old_data.prd04product_images.Add(prd04product_images);
                }

                if (IsUpdate)
                {
                    await _MainRepo._ProductRepo.Update(old_data);
                }
                else
                {
                    await _MainRepo._ProductRepo.Create(old_data);
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Updated Successfully" });
        }

        public async Task<string> UploadFile(IFormFile file, string path, string[] allowedExtensions)
        {
            var newExt = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(newExt))
            {
                throw new Exception(newExt + " is not allowed. Please use " + string.Join(", ", allowedExtensions));
            }
            var fileName = Guid.NewGuid().ToString() + newExt; // Generate a unique filename
            var filePath = Path.Combine(path, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return fileName;
        }

        public async Task<JsonResult> Delete(long id)
        {
            try
            {
                var old_data = await _MainRepo._ProductRepo.GetDetailAsync(id);
                old_data.prd02deleted = true;
                await _MainRepo._ProductRepo.Update(old_data);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, msg = ErrorHelper.GetMsg(ex) });
            }
            return Json(new { Status = true, msg = "Data Deleted Successfully", id = id });
        }
    }
}
