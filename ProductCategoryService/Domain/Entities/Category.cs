using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductCategoryService.Domain.Entities
{
    public class Category
    {
        [Key]
        public Guid CategoryId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Please write something in Name")]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
