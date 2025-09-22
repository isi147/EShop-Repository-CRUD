using EShop.Application.Repositories.ProductRepositories;
using EShop.Domain.Entities.Concretes;
using EShop.Domain.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EShopWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductReadRepository<Product> _productReadRepository;
        private readonly IProductWriteRepository<Product> _productWriteRepository;

        public ProductController(IProductReadRepository<Product> productReadRepository, IProductWriteRepository<Product> productWriteRepository)
        {
            _productReadRepository = productReadRepository;
            _productWriteRepository = productWriteRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productReadRepository.GetAllAsync();

            var productViewModels = products.Select(p => new GetAllProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Stock = p.Stock,
                CategoryName = p.Category?.Name // Lazy loading sayesinde erişilebilir
            }).ToList();

            return Ok(productViewModels);


        }
        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductVM product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.Name) || product.CategoryId == null)
            {
                return BadRequest("Ürün bilgileri eksik.");
            }

            var newProduct = new Product
            {
                Name = product.Name!,
                Description = product.Description ?? "",
                Price = product.Price ?? 0,
                CategoryId = product.CategoryId.Value
            };

            _productWriteRepository.AddAsync(newProduct);

            return Ok();
        }
    }
}
