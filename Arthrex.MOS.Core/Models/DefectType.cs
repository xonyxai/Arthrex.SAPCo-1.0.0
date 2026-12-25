using System;
using System.Collections.Generic;

namespace Arthrex.MOS.Core.Models
{
    public class DefectType : Entity
    {
        public string Group { get; set; }

        public virtual ICollection<Defect> Defects { get; set; }
    }
}
