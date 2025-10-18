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
    public class ProductRepo : Repository<prd02product, long>, IProductRepo
    {
        private ApplicationDbContext _db;
        SystemInfoForSession _ActiveSession;

        public ProductRepo(ApplicationDbContext db, SystemInfoForSession ActiveSession) : base(db)
        {
            _db = db;
            _ActiveSession = ActiveSession;
        }

        public override IQueryable<prd02product> GetListWithInactive()
        {
            var dataList = _db.prd02products.Include(x => x.prd03product_sizes).Include(x => x.prd04product_images).Include(x => x.rat01rating_reviews).Where(x => x.prd02deleted == false);
            return dataList;
        }

        public override IQueryable<prd02product> GetList()
        {
            var dataList = GetListWithInactive().Where(x => x.prd02status == true);
            return dataList;
        }

        public override async Task<prd02product> GetDetailAsync(long id)
        {
            var data = await GetListWithInactive().FirstOrDefaultAsync(x => x.prd02uin == id);
            return data;
        }

        public override async Task<bool> Create(prd02product prd02product)
        {
            prd02product.prd02created_name = _ActiveSession.UserName;
            prd02product.prd02created_date = _ActiveSession.CurrentDate;
            prd02product.prd02updated_name = _ActiveSession.UserName;
            prd02product.prd02updated_date = _ActiveSession.CurrentDate;

            await base.Create(prd02product);
            await base.SaveAsync();
            return true;
        }

        public override async Task<bool> Update(prd02product prd02product)
        {
            prd02product.prd02updated_name = _ActiveSession.UserName;
            prd02product.prd02updated_date = _ActiveSession.CurrentDate;

            await base.Update(prd02product);
            await base.SaveAsync();
            return true;
        }
    }
}
