using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_ExpressArea: BaseEntity
    {
        [NoDisplay]
        public int ExpressId { get; set; }
        public string ExpressName { get; set; }

        [NoDisplay]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        [NoDisplay]
        public int? ExpressGoodsTypeId { get; set; }

        public string ExpressGoodsTypeName { get; set; }

        public string AreaName { get; set; }
        public string ProvinceName { get; set; }
        public new string Remarks { get; set; }
    }
}
