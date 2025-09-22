using EShop.Domain.Entities.Abstracts;

namespace EShop.Domain.Entities.Common;

public class BaseEntity : IBaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
}
