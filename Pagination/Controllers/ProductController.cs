using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pagination.DTOs;
using Pagination.Services;

namespace Pagination.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> Get(int page=1,int pageSize=10)
        {
            var result = await _service.GetPagedResult(page, pageSize);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var created = await _service.AddProduct(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
    }
}


