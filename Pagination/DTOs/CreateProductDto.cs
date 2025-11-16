using System.ComponentModel.DataAnnotations;

namespace Pagination.DTOs
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
