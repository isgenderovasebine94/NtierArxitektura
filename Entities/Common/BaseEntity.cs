
using Core.Enitities.Abstract;

namespace Entities.Common
{
    public abstract class BaseEntity:IEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
