using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.Common;

public interface IGenericReadRepository<T>:IGenericRepository<T> where T : class , IBaseEntity, new()
{
    Task<T> GetByIdAsync(int id);
    Task<ICollection<T>> GetAllAsync();

}
