using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.Common;

public interface IGenericWriteRepository<T> : IGenericRepository<T> where T : class, IBaseEntity, new()
{
    Task AddAsync(T entity);
    Task Update(T entity);
    Task Delete(T entity);
    Task SaveChangeAsync();
}
