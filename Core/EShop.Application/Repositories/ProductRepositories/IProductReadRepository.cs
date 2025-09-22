using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.ProductRepositories;

public interface IProductReadRepository<T> : IGenericReadRepository<T> where T : class, IBaseEntity, new()
{
}
