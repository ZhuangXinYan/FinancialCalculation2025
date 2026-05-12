using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    [Table("T_Customer")]
    public class T_Customer: BaseEntity
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public decimal FloatingWeight { get; set; }
        [NoDisplay]
        public int ExpressId { get; set; }
        public string ExpressName { get; set; }
        public bool IsReturnCosts { get; set; }
        public bool IsDifferentiateType { get; set; }
    }
}
