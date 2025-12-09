using MediatR;
using ProductCategoryService.Application.DTOs;

namespace ProductCategoryService.Application.Commands
{
    public class CreateProductCommand  : IRequest<ProductDto>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
    }
}
