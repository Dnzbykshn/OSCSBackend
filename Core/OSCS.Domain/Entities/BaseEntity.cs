using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSCS.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Guid { get; set; } = Guid.CreateVersion7();

        public DateTime? CreatedByDateTime { get; set; }

        public DateTime? UptatedByDateTime { get; set; }
    }
}
