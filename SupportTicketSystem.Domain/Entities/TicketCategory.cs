

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketCategory : BaseEntity
    {
        public string Title { get; private set; } = null!;
        public string? Description { get; private set; }
        public TicketCategory() : base(Guid.NewGuid()) { }
    }
}
