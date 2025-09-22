using EShop.Application.Repositories.Common;
using EShop.Domain.Entities.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace EShop.DataAccessLayer.Respositories.Common;

public class GenericRepository<T> : IGenericRepository<T> where T : class,IBaseEntity, new()
{
    protected readonly EShopDbContext _context;
    protected  DbSet<T> _table;
    public GenericRepository(EShopDbContext context)
    {
        _context = context;
        _table = _context.Set<T>();
    }
}
