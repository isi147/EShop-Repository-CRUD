using EShop.Application.Repositories.CategoryRepositories;
using EShop.Domain.Entities.Concretes;
using EShop.Domain.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShopWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryReadRepository<Category> _categoryReadRepository;
        private readonly ICategoryWriteRepository<Category> _categoryWriteRepository;

        public CategoryController(ICategoryReadRepository<Category> categoryReadRepository, ICategoryWriteRepository<Category> categoryWriteRepository)
        {
            _categoryReadRepository = categoryReadRepository;
            _categoryWriteRepository = categoryWriteRepository;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM createCategoryVM)
        {
            Category category = new()
            {
                Name = createCategoryVM.Name,
                Description = createCategoryVM.Description
            };
            await _categoryWriteRepository.AddAsync(category);
            return Ok();

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryReadRepository.GetAllAsync();
            return Ok(categories);
        }
    }
}
