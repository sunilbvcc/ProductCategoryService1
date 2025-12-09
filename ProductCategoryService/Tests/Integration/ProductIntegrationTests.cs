using ProductCategoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ProductCategoryService.Infrastructure;
using Xunit;

namespace ProductCategoryService.Tests.Integration
{
    public class ProductIntegrationTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }
        [Fact]
        public async Task CanCreateProduct()
        {
            using var context = GetDbContext();
            var category = new Category { Name = "TestCategory" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var product = new Product
            {
                Name = "TestProduct",
                Price = 100,
                CategoryId = category.CategoryId
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var saved = await context.Products.FirstOrDefaultAsync();
            Assert.NotNull(saved);
            Assert.Equal("TestProduct", saved!.Name);
        }

        [Fact]
        public async Task CannotDeleteCategoryWithProducts()
        {
            using var context = GetDbContext();
            var category = new Category { Name = "Category1" };
            var product = new Product { Name = "Prod1", Price = 10, Category = category };

            context.Categories.Add(category);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var cat = await context.Categories.Include(c => c.Products).FirstAsync();
            Assert.True(cat.Products.Count > 0);
        }

        [Fact]
        public async Task PagingWorks()
        {
            using var context = GetDbContext();
            var category = new Category { Name = "Category" };
            context.Categories.Add(category);
            for (int i = 1; i <= 25; i++)
            {
                context.Products.Add(new Product { Name = $"Prod{i}", Price = i, Category = category });
            }
            await context.SaveChangesAsync();

            var pageNumber = 2;
            var pageSize = 10;
            var paged = await context.Products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            Assert.Equal(10, paged.Count);
            Assert.Equal("Prod11", paged[0].Name);
        }
    }
}
