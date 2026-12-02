using GameStore.Data;
using GameStore.Models;
using Microsoft.EntityFrameworkCore;
namespace GameStore.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) { _context = context; }
        public IEnumerable<Product> GetAllProducts() => _context.Products.ToList();
        public Product GetProductById(int id) => _context.Products.FirstOrDefault(p => p.Id == id);
        public void SaveProduct(Product product)
        {
            if (product.Id == 0)
                _context.Products.Add(product); // Если ID нет, добавляем новый
            else
            {
                var existing = _context.Products.Find(product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Price = product.Price;
                    existing.Description = product.Description;
                    existing.CategoryId = product.CategoryId;
                }
            }
            _context.SaveChanges(); // Сохраняем в базу
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

    }
}
