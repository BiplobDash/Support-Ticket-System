using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    public class Feedback : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Guid CustomerId { get; private set; }
        public int Rating { get; private set; }
        public string? Comment { get; private set; }
        public Feedback() : base(Guid.NewGuid()) { }
    }
}
