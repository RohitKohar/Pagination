using Pagination.DTOs;
using Pagination.Models;

namespace Pagination.Services
{
    public interface IProductService
    {
        Task<PagedResult<Product>> GetPagedResult(int page, int pageSize);
        Task<Product> AddProduct(CreateProductDto dto);

    }
}
