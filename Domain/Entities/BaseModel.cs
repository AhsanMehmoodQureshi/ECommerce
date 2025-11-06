using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BaseModel
    {
        public Guid AddedBy { get; set; }
        public Guid? LastUpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }     // Record creation time
        public DateTime? UpdatedAt { get; set; }    // Optional update time

    }
}
