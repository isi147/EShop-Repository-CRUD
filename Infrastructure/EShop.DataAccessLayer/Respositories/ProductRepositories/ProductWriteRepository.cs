using EShop.Application.Repositories.ProductRepositories;
using EShop.DataAccessLayer.Respositories.Common;
using EShop.Domain.Entities.Concretes;

namespace EShop.DataAccessLayer.Respositories.ProductRepositories;

public class ProductWriteRepository : GenericWriteRepository<Product>, IProductWriteRepository<Product>
{
    public ProductWriteRepository(EShopDbContext context) : base(context)
    {
    }
}
