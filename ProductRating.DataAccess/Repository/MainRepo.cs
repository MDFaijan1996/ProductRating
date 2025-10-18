using ProductRating.DataAccess.Repository.Implementation;
using ProductRating.DataAccess.Repository.Interface;
using ProductRating.DataAcess.Data;
using ProductRating.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.DataAccess.Repository
{
    public class MainRepo
    {
        public readonly ApplicationDbContext _db;

        public RoleManager<IdentityRole> _roleManager;
        public UserManager<IdentityUser> _userManager;
        public IApplicationUserRepository _ApplicationUser;
        public ISizeRepo _SizeRepo;
        public ICategoryRepo _CategoryRepo;
        public IProductRepo _ProductRepo;
        public IRatingRepo _RatingRepo;

        public MainRepo(ApplicationDbContext db,
            UserManager<IdentityUser> UserManager,
            RoleManager<IdentityRole> RoleManager,
            IApplicationUserRepository ApplicationUser,
            ISizeRepo SizeRepo,
            ICategoryRepo CategoryRepo,
            IProductRepo ProductRepo,
            IRatingRepo RatingRepo
            )
        {
            _db = db;
            _roleManager = RoleManager;
            _userManager = UserManager;
            _ApplicationUser = ApplicationUser;
            _SizeRepo = SizeRepo;
            _CategoryRepo = CategoryRepo;
            _ProductRepo = ProductRepo;
            _RatingRepo = RatingRepo;
        }
    }
}
