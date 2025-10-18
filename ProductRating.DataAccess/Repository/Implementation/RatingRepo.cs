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
    public class RatingRepo : Repository<rat01rating_reviews, long>, IRatingRepo
    {
        private ApplicationDbContext _db;
        SystemInfoForSession _ActiveSession;

        public RatingRepo(ApplicationDbContext db, SystemInfoForSession ActiveSession) : base(db)
        {
            _db = db;
            _ActiveSession = ActiveSession;
        }

        public override IQueryable<rat01rating_reviews> GetListWithInactive()
        {
            var dataList = _db.rat01rating_reviews.Include(x => x.prd02product);
            return dataList;
        }

        public override IQueryable<rat01rating_reviews> GetList()
        {
            var dataList = GetListWithInactive();
            return dataList;
        }

        public override async Task<bool> Create(rat01rating_reviews rat01rating_reviews)
        {
            rat01rating_reviews.UserId = _ActiveSession.UserId;
            rat01rating_reviews.UserName = _ActiveSession.UserName;
            rat01rating_reviews.rat01created_date = _ActiveSession.CurrentDate;
            rat01rating_reviews.rat01updated_date = _ActiveSession.CurrentDate;

            await base.Create(rat01rating_reviews);
            await base.SaveAsync();
            return true;
        }

        public override async Task<bool> Update(rat01rating_reviews rat01rating_reviews)
        {
            rat01rating_reviews.rat01updated_date = _ActiveSession.CurrentDate;

            await base.Update(rat01rating_reviews);
            await base.SaveAsync();
            return true;
        }
    }
}
