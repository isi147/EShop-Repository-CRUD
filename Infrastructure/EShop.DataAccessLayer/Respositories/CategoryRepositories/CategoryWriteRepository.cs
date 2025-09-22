using EShop.Application.Repositories.CategoryRepositories;
using EShop.DataAccessLayer.Respositories.Common;
using EShop.Domain.Entities.Concretes;

namespace EShop.DataAccessLayer.Respositories.CategoryRepositories;

public class CategoryWriteRepository : GenericWriteRepository<Category>, ICategoryWriteRepository<Category>
{
    public CategoryWriteRepository(EShopDbContext context) : base(context)
    {
    }
}
