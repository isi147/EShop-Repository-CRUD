using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;

namespace EShop.DataAccessLayer.Respositories.Common;

public class GenericWriteRepository<T> : GenericRepository<T>, IGenericWriteRepository<T> where T : class, IBaseEntity, new()
{
    public GenericWriteRepository(EShopDbContext context) : base(context)
    {
    }

    public async Task AddAsync(T entity)
    {
        await _table.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(T entity)
    {
        _table.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public Task SaveChangeAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task Update(T entity)
    {
        _table.Update(entity);
        await _context.SaveChangesAsync();
    }
}
