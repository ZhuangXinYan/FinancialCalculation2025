using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_Province:BaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
    }
}
