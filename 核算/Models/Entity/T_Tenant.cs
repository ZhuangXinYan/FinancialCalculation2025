using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    /// <summary>
    /// 租户
    /// </summary>
    public class T_Tenant:BaseEntity
    {
        public int Code { get; set; }
        public string Name { get; set; }
    }
}
