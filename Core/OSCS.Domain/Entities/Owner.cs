using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSCS.Domain.Entities
{
    public class Owner : BaseEntity
    {
        public Guid UserId { get; private set; }
        public string SubTitle { get; private set; }

        private Owner() { }

        public Owner(Guid userId, string subTitle)
        {
            UserId = userId;
            SubTitle = subTitle;
        }
    }
}
