using Ecommerce_web_api.Models;
using Ecommerce_web_api.Services.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public ActionResult<List<Product>> GetAllProduct()
        {
            var data= _productService.GetProducts();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public ActionResult<Product> GetProduct(int id)
        {
            var data=_productService.GetProductById(id);
            if (data == null)
                return NotFound("product not found with Id: "+id);
            return Ok(data);
        }
        [HttpPost("{id}")]
        public ActionResult<Product> PostProduct(Product product,int id)
        {
            var data= _productService.AddProduct(product,id);
            if (data == null)
                return BadRequest();
            return Created("", data);
        }
        [HttpPut("{id}/{catId}")]
        public ActionResult<Product> PutProduct(int id, Product product,int catId)
        {
            var data = _productService.GetProductById(id);
            if (data == null)
                return NotFound("product not found with Id: " + id);
            var response=_productService.UpdateProduct(id, product,catId);
            return Ok(response);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var data = _productService.GetProductById(id);
            if (data == null)
                return NotFound("product not found with Id: " + id);
            _productService.DeleteProduct(id);
            return Ok("Deleted");
        }
        [HttpGet("category/{catId}")]
        public ActionResult<List<Product>> GetProductByCatId(int catId)
        {
            var data=_productService.GetProductByCatId(catId);
            if (data == null)
                return NotFound("not product found with catId:" + catId);
            return Ok(data);
        }
    }
}
