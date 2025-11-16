using Pagination.DTOs;
using Pagination.Models;
using Pagination.Repositories;

namespace Pagination.Services
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public Task<PagedResult<Product>> GetPagedResult(int page, int pageSize)
        {
            return _repo.GetPagedAsync(page, pageSize);
        }

        public async Task<Product> AddProduct(CreateProductDto dto)
        {
            var newProduct = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };
            return await _repo.AddAsync(newProduct);
        }
    }
}
