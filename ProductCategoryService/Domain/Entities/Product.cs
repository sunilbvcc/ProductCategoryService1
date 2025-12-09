using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductCategoryService.Domain.Entities
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage ="Please write something in Name")]

        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        [Required]
        
        public decimal Price { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
        [JsonIgnore]
        public Category? Category { get; set; }
     
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
    public class ProductRequestDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
    }

    public class ProductResponseDto
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CategoryDto? Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public class CategoryDto
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }

}
