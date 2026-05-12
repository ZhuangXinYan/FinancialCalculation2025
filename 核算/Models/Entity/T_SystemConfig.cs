using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_SystemConfig:BaseEntity
    {
        /// <summary>
        /// 是否统计利润
        /// </summary>
        public bool IsProfitStatistics { get; set; }
    }
}
