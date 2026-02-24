using OSCS.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSCS.Domain.Entities
{
    public class ComplainMessage : BaseEntity
    {
        public Guid ComplainId { get; private set; }

        public Guid SenderId { get; private set; }
        public SenderType SenderType { get; private set; }

        public string Message { get; private set; }

        public string? ImageUrl { get; private set; }
        public string? VideoUrl { get; private set; }

        public bool IsRead { get; private set; }

        private ComplainMessage() { }

        private ComplainMessage(
            Guid complainId,
            Guid senderId,
            SenderType senderType,
            string message)
        {
            ComplainId = complainId;
            SenderId = senderId;
            SenderType = senderType;
            Message = message;
            IsRead = false;
        }

        public static ComplainMessage CreateOwnerMessage(
            Guid complainId,
            Guid ownerId,
            string message)
            => new(complainId, ownerId, SenderType.Owner, message);

        public static ComplainMessage CreateUserMessage(
            Guid complainId,
            Guid userId,
            string message)
            => new(complainId, userId, SenderType.User, message);

        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}
