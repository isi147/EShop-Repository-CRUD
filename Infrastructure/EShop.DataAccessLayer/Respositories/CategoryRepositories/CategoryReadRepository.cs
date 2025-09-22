using EShop.Application.Repositories.CategoryRepositories;
using EShop.DataAccessLayer.Respositories.Common;
using EShop.Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.DataAccessLayer.Respositories.CategoryRepositories
{
    public class CategoryReadRepository:GenericReadRepository<Category>, ICategoryReadRepository<Category>
    {
        public CategoryReadRepository(EShopDbContext context) : base(context)
        {
        }
    }
  
}
