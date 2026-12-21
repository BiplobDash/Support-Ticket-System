
namespace SupportTicketSystem.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public Guid CustomerId { get; private set; }
        public Guid? AssignedAgentId { get; private set; }   
        public Guid CategoryId { get; private set; }
        public string Title { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public TicketStatus Status { get; private set; } = TicketStatus.Open;
        public TicketPriority Priority { get; private set; } = TicketPriority.Medium;
        public DateTime? ResolvedAt { get; private set; }
        public DateTime? ClosedAt { get; private set; }
        public DateTime? CancelledAt { get; private set; }
        public Feedback? Feedback { get; private set; }


        Ticket() : base(Guid.NewGuid()) { }
    }
}
