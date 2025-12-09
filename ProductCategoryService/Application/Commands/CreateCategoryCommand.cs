using MediatR;
using ProductCategoryService.Application.DTOs;

namespace ProductCategoryService.Application.Commands
{
    public class CreateCategoryCommand : IRequest<CategoryDto>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Guid CategoryId { get; set; }
    }
}
