using OSCS.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSCS.Domain.Entities
{
    public class Complain : BaseEntity
    {
        public Guid UserId { get; private set; }
        public Guid CompanyId { get; private set; }

        public string Title { get; private set; }
        public string Content { get; private set; }

        public ComplainStatus Status { get; private set; }

        private readonly List<ComplainMessage> _messages = new();
        public IReadOnlyCollection<ComplainMessage> Messages => _messages;

        private Complain() { } // EF Core

        public Complain(Guid userId, Guid companyId, string title, string content)
        {
            UserId = userId;
            CompanyId = companyId;
            Title = title;
            Content = content;
            Status = ComplainStatus.Open;
        }

        public void OwnerReply(Guid ownerId, string message)
        {
            _messages.Add(ComplainMessage.CreateOwnerMessage(this.Guid, ownerId, message));
            Status = ComplainStatus.WaitingUser;
        }

        public void UserReply(Guid userId, string message, bool solved)
        {
            _messages.Add(ComplainMessage.CreateUserMessage(this.Guid, userId, message));

            Status = solved
                ? ComplainStatus.Closed
                : ComplainStatus.WaitingOwner;
        }
    }
}
