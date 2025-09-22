using EShop.Domain.Entities.Abstracts;

namespace EShop.Application.Repositories.Common;

public interface IGenericRepository<T> where T : class,IBaseEntity, new()
{

}
