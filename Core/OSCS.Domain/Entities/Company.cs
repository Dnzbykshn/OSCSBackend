using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSCS.Domain.Entities
{
    public class Company : BaseEntity
    {
        public Guid OwnerId { get; private set; }
        public string Name { get; private set; }

        private Company() { }

        public Company(Guid ownerId, string name)
        {
            OwnerId = ownerId;
            Name = name;
        }


    }
}
