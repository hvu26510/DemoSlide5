using DemoSlide5.Models;
using DemoSlide5.Repo;
using Microsoft.AspNetCore.Mvc;

namespace DemoSlide5.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class ProductsController : Controller
    {
        private IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository; 
        }

        [Route("")]
        [HttpGet("list")]
        public IActionResult Index()
        {
            return Ok(_productRepository.GetAll());
        }

        [HttpGet("get/{id}")]
        public IActionResult GetByID(int id)
        {
            var sp = _productRepository.GetById(id);
            if (sp == null) {
            return NotFound();
            }
            return Ok(sp);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            
            if (product == null)
            {
                return BadRequest();
            }

            product.Id = _productRepository.GetAll().Count() +1;
            _productRepository.Add(product);

            return CreatedAtAction(nameof(GetByID), new {product.Id}, product);
        }

    }
}
