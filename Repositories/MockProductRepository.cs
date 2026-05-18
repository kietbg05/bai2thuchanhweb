using Bai2_ASPNetCoreMVC.Models;

namespace Bai2_ASPNetCoreMVC.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public MockProductRepository()
        {
            // Dữ liệu mẫu ban đầu
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop Dell XPS 15", Price = 1500,
                    Description = "Laptop cao cấp, màn hình 4K OLED", CategoryId = 1,
                    ImageUrl = "https://picsum.photos/id/0/400/300" },
                new Product { Id = 2, Name = "Chuột Logitech MX Master", Price = 80,
                    Description = "Chuột không dây cao cấp", CategoryId = 2,
                    ImageUrl = "https://picsum.photos/id/1/400/300" },
                new Product { Id = 3, Name = "Bàn phím Keychron K2", Price = 120,
                    Description = "Bàn phím cơ compact 75%", CategoryId = 2,
                    ImageUrl = "https://picsum.photos/id/2/400/300" },
            };
        }

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index != -1)
                _products[index] = product;
        }

        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                _products.Remove(product);
        }
    }
}
