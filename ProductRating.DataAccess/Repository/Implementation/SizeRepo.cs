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
    public class SizeRepo : Repository<prd00size, int>, ISizeRepo
    {
        private ApplicationDbContext _db;
        SystemInfoForSession _ActiveSession;

        public SizeRepo(ApplicationDbContext db, SystemInfoForSession ActiveSession) : base(db)
        {
            _db = db;
            _ActiveSession = ActiveSession;
        }

        public override IQueryable<prd00size> GetListWithInactive()
        {
            var dataList = _db.prd00sizes.Where(x => x.prd00deleted == false);
            return dataList;
        }

        public override IQueryable<prd00size> GetList()
        {
            var dataList = GetListWithInactive().Where(x => x.prd00status == true);
            return dataList;
        }

        public override async Task<bool> Create(prd00size prd00size)
        {
            prd00size.prd00created_name = _ActiveSession.UserName;
            prd00size.prd00created_date = _ActiveSession.CurrentDate;
            prd00size.prd00updated_name = _ActiveSession.UserName;
            prd00size.prd00updated_date = _ActiveSession.CurrentDate;

            await base.Create(prd00size);
            await base.SaveAsync();
            return true;
        }

        public override async Task<bool> Update(prd00size prd00size)
        {
            prd00size.prd00updated_name = _ActiveSession.UserName;
            prd00size.prd00updated_date = _ActiveSession.CurrentDate;

            await base.Update(prd00size);
            await base.SaveAsync();
            return true;
        }
    }
}
