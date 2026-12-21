using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    internal class TicketAssignment : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Guid AgentId { get; private set; }
        public Guid AssignedById { get; private set; }
        public AssignmentStatus Status { get; private set; } = AssignmentStatus.Pending; 
        public DateTime? RespondedAt { get; private set; }

        public TicketAssignment() : base(Guid.NewGuid())
        {
                    
        }
    }
}
