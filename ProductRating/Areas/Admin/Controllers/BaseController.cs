using ProductRating.DataAccess.Repository;
using ProductRating.DataAcess.Data;
using ProductRating.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ProductRatingWeb.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _db;
        protected readonly SystemInfoForSession _ActiveSession;
        protected readonly MainRepo _MainRepo;
        protected ILogger<Controller> _logger;

        public BaseController(ApplicationDbContext db, SystemInfoForSession ActiveSession, ILogger<Controller> logger, MainRepo MainRepo)
        {
            _db = db;
            _ActiveSession = ActiveSession;
            _MainRepo = MainRepo;
            _logger = logger;
        }
    }
}
