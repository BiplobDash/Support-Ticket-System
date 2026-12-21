using System;
using System.Collections.Generic;
using System.Text;

namespace SupportTicketSystem.Domain.Entities
{
    public class Attachment : BaseEntity
    {
        public Guid TicketId { get; private set; }
        public Guid UploadedById { get; private set; }
        public string FileName { get; private set; } = null!;
        public string StoragePath { get; private set; } = null!;   
        public string ContentType { get; private set; } = null!;   
        public long SizeInBytes { get; private set; }

        public Attachment() : base(Guid.NewGuid())
        {
                    
        }
    }
}
