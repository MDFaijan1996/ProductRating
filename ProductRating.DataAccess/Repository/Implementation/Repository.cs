using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ProductRating.DataAccess.Repository.Interface;
using ProductRating.DataAcess.Data;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ProductRating.DataAccess.Repository.Implementation
{
    public class Repository<Entity, PKType> : IRepository<Entity, PKType> where Entity : class
    {
        private readonly ApplicationDbContext _db;
        internal DbSet<Entity> dbSet;

        public Repository(ApplicationDbContext db)
        {
            _db = db;
            dbSet = _db.Set<Entity>();
        }

        public virtual IQueryable<Entity> GetList()
        {
            IQueryable<Entity> query = dbSet;
            return query;
        }

        public virtual IQueryable<Entity> GetListWithInactive()
        {
            IQueryable<Entity> query = dbSet;
            return query;
        }

        public virtual Entity GetDetail(PKType id)
        {
            return dbSet.Find(id);
        }

        public virtual async Task<Entity> GetDetailAsync(PKType id)
        {
            return await dbSet.FindAsync(id);
        }

        public virtual async Task<bool> Create(Entity entity)
        {
            dbSet.Add(entity);
            return true;
        }

        public virtual async Task<bool> Update(Entity entity)
        {
            dbSet.Entry(entity).State = EntityState.Modified;
            return true;
        }

        public virtual async Task<bool> Delete(Entity entity)
        {
            dbSet.Remove(entity);
            return true;
        }

        public virtual void Save()
        {
            _db.SaveChanges();
        }

        public virtual async Task<bool> SaveAsync()
        {
            await _db.SaveChangesAsync();
            return true;
        }
    }

}
