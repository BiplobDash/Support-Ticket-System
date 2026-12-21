using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; private set; }     
        public Guid TicketId { get; private set; }
        public NotificationType Type { get; private set; }
        public string Message { get; private set; } = null!;
        public bool IsRead { get; private set; }

        public Notification() : base(Guid.NewGuid()) { }

        public void MarkAsRead()
        {
            IsRead = true;
            MarkAsModified();
        }
    }
}
