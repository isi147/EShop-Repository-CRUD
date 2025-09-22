using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.CategoryRepositories;

public interface ICategoryReadRepository<T> : IGenericReadRepository<T> where T : class, IBaseEntity, new()
{
}
