using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;

namespace EShop.DataAccessLayer.Respositories.Common;

public class GenericReadRepository<T> : GenericRepository<T>, IGenericReadRepository<T> where T : class, IBaseEntity, new()
{
    public GenericReadRepository(EShopDbContext context) : base(context)
    {
    }

    public async Task<ICollection<T>> GetAllAsync()
    {
        return _table.ToList();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _table.FindAsync(id);
    }
}
