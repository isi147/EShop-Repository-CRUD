using EShop.Domain.Entities.Common;

namespace EShop.Domain.Entities.Concretes;

public class Category:BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public virtual ICollection<Product>? Products { get; set; }

}
