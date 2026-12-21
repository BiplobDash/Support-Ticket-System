using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketReply : BaseEntity
    {
        public Guid TicketId { get; private set; }    
        public Guid AuthorId { get; private set; }    
        public string Message { get; private set; } = null!;

        public TicketReply() : base(Guid.NewGuid())
        {
                    
        }
    }
}
