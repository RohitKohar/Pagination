using Microsoft.EntityFrameworkCore;
using Pagination.Data;
using Pagination.DTOs;
using Pagination.Models;

namespace Pagination.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

       public async Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1)pageSize = 10;
            var query = _db.products.AsNoTracking().OrderBy(p => p.Id);

            var total = await query.CountAsync();

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                Pages = page,
                PageSize=pageSize,
                TotalItems=total
            };

        }

        public async Task<Product> AddAsync(Product product)
        {
            await _db.products.AddAsync(product);
            await _db.SaveChangesAsync();
            return product;
        }
    }
}
