using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketHistory : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Guid ChangedById { get; private set; }
        public string Action { get; private set; } = null!;
        public string? OldValue { get; private set; }
        public string? NewValue { get; private set; }

        public TicketHistory() : base(Guid.NewGuid()) { }
    }
}
