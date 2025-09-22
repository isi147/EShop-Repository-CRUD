using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.CategoryRepositories;

public interface ICategoryWriteRepository<T> : IGenericWriteRepository<T> where T : class, IBaseEntity, new()
{
}
