using ProductRating.DataAccess.Repository.Interface;
using ProductRating.DataAcess.Data;
using ProductRating.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ProductRating.Models;

namespace ProductRating.DataAccess.Repository.Implementation
{
    public class CategoryRepo : Repository<prd01category, long>, ICategoryRepo
    {
        private ApplicationDbContext _db;
        SystemInfoForSession _ActiveSession;

        public CategoryRepo(ApplicationDbContext db, SystemInfoForSession ActiveSession) : base(db)
        {
            _db = db;
            _ActiveSession = ActiveSession;
        }

        public override IQueryable<prd01category> GetListWithInactive()
        {
            var dataList = _db.prd01categories.Where(x => x.prd01deleted == false);
            return dataList;
        }

        public override IQueryable<prd01category> GetList()
        {
            var dataList = GetListWithInactive().Where(x => x.prd01status == true);
            return dataList;
        }

        public override async Task<bool> Create(prd01category prd01category)
        {
            prd01category.prd01created_name = _ActiveSession.UserName;
            prd01category.prd01created_date = _ActiveSession.CurrentDate;
            prd01category.prd01updated_name = _ActiveSession.UserName;
            prd01category.prd01updated_date = _ActiveSession.CurrentDate;

            await base.Create(prd01category);
            await base.SaveAsync();
            return true;
        }

        public override async Task<bool> Update(prd01category prd01category)
        {
            prd01category.prd01updated_name = _ActiveSession.UserName;
            prd01category.prd01updated_date = _ActiveSession.CurrentDate;

            await base.Update(prd01category);
            await base.SaveAsync();
            return true;
        }
    }
}
