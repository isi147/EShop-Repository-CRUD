using EShop.Application.Repositories.ProductRepositories;
using EShop.DataAccessLayer.Respositories.Common;
using EShop.Domain.Entities.Concretes;

namespace EShop.DataAccessLayer.Respositories.ProductRepositories;

public class ProductReadRepository : GenericReadRepository<Product>, IProductReadRepository<Product>
{
    public ProductReadRepository(EShopDbContext context) : base(context)
    {
    }
}
