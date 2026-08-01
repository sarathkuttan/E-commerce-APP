using Ecommerce_web_api.Database;
using Ecommerce_web_api.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_web_api.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly DatabaseContext _databaseContext;
        public ProductService(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public Product AddProduct(Product product,int catid)
        {
            //find category by catId
            Category category =_databaseContext.Categories.FirstOrDefault(cat=>cat.CategoryId==catid);
            //set category for the product
            product.ProductCategory = category;
            //add new product
            _databaseContext.Products.Add(product);
            _databaseContext.SaveChanges();
            return product;
        }

        public void DeleteProduct(int id)
        {
            Product saved= _databaseContext.Products.FirstOrDefault(x => x.ProductId == id);
            _databaseContext.Products.Remove(saved);
            _databaseContext.SaveChanges();
        }

        public Product GetProductById(int id)
        {
            return _databaseContext.Products.Where(x => x.ProductId == id).Include(x => x.ProductCategory).FirstOrDefault();
        }

        public List<Product> GetProducts()
        {
            return _databaseContext.Products.Include(p=>p.ProductCategory).ToList();
        }

        public Product UpdateProduct(int id, Product product,int catId)
        {
            
            Category category=_databaseContext.Categories.FirstOrDefault(c=>c.CategoryId==catId);
            Product saved= GetProductById(id);
            saved.ProductTitle = product.ProductTitle;
            saved.ProductDescription = product.ProductDescription;
            saved.ProductPrice = product.ProductPrice;
            saved.ProductImage = product.ProductImage;
            saved.ProductCategory = product.ProductCategory;
            _databaseContext.SaveChanges();
            return saved;
            
        }
        List<Product> IProductService.GetProductByCatId(int catId)
        {
            return _databaseContext.Products.Where(x => x.ProductCategory.CategoryId == catId).Include(x => x.ProductCategory).ToList();
        }
    }
}
