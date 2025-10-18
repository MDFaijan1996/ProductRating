using ProductRating.Models;
using Microsoft.AspNetCore.Identity;

namespace ProductRating.DataAccess.Repository.Interface
{
    public interface IProductRepo : IRepository<prd02product, long>
    {

    }
}
