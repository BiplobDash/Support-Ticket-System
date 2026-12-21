
namespace SupportTicketSystem.Domain.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set;  }
        public DateTime? ModifiedAt {  get; private set; }

        public BaseEntity(Guid id)
        {
            Id = id;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkAsModified()
        {
            ModifiedAt = DateTime.UtcNow;
        }
    }
}
