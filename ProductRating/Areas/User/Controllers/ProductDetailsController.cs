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
using ProductRatingWeb.Areas.Admin.Controllers;
using System.Data;
using System.Threading.Tasks;

namespace ProductRatingWeb.Areas.User.Controllers
{
    [Area("User")]
    [AllowAnonymous]
    public class ProductDetailsController : BaseController
    {
        public ProductDetailsController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<ProductDetailsController> logger, MainRepo MainRepo) : base(db, ActiveSession, logger, MainRepo)
        {
        }

        public async Task<IActionResult> Index(long id)
        {
            prd02product? prd02product = await _MainRepo._ProductRepo.GetList().Include(x => x.prd03product_sizes).Include(x=>x.prd04product_images).Include(x=>x.rat01rating_reviews).FirstOrDefaultAsync(x => x.prd02uin == id);
            return View(prd02product);
        }
    }
}
