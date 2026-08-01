using Ecommerce_web_api.Database;
using Ecommerce_web_api.Models;

namespace Ecommerce_web_api.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        public readonly DatabaseContext _context;
        public CategoryService(DatabaseContext context)
        {
            _context = context;
        }
        public Category AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return category;
        }

        public void DeleteCategory(int id)
        {
            Category categorysaved = _context.Categories.FirstOrDefault(x => x.CategoryId == id);
            _context.Categories.Remove(categorysaved);
            _context.SaveChanges();
        }

        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }

        public Category GetCategoryById(int id)
        {
            return _context.Categories.FirstOrDefault(x => x.CategoryId == id);
        }

        public Category UpdateCategory(int id,Category category)
        {
            Category saved = GetCategoryById(id);
            saved.CategoryName = category.CategoryName;
            saved.CategoryImage = category.CategoryImage;
            _context.SaveChanges();
            return saved;
        }
    }
}
