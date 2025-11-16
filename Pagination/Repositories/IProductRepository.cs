using Pagination.DTOs;
using Pagination.Models;
namespace Pagination.Repositories
{
    public interface IProductRepository
    {
        Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize);
        Task<Product> AddAsync(Product product);
    }
}
