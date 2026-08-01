using Ecommerce_web_api.Models;

namespace Ecommerce_web_api.Services.Products
{
    public interface IProductService
    {
        List<Product> GetProducts();
        Product GetProductById(int id);
        Product AddProduct(Product product,int id);
        Product UpdateProduct(int id,Product product,int catId);
        void DeleteProduct(int id);
        List<Product> GetProductByCatId(int catId);
    }
}
