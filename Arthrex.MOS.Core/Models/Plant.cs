using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Plant : Entity
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Site { get; set; }

        public virtual ICollection<Department> Departments { get; set; }
    }
}
