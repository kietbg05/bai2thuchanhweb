using Bai2_ASPNetCoreMVC.Models;

namespace Bai2_ASPNetCoreMVC.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllCategories();
    }

    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categoryList;

        public MockCategoryRepository()
        {
            _categoryList = new List<Category>
            {
                new Category { Id = 1, Name = "Laptop" },
                new Category { Id = 2, Name = "Phụ kiện" },
                new Category { Id = 3, Name = "Màn hình" },
                new Category { Id = 4, Name = "Điện thoại" },
            };
        }

        public IEnumerable<Category> GetAllCategories() => _categoryList;
    }
}
