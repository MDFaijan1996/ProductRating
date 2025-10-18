using System.Linq.Expressions;

namespace ProductRating.DataAccess.Repository.Interface
{
    public interface IRepository<Entity, PKType> where Entity : class
    {
        IQueryable<Entity> GetList();
        IQueryable<Entity> GetListWithInactive();
        Entity GetDetail(PKType id);
        Task<Entity> GetDetailAsync(PKType id);
        Task<bool> Create(Entity entity);
        Task<bool> Update(Entity entity);
        Task<bool> Delete(Entity entity);
        void Save();
        Task<bool> SaveAsync();
    }
}
