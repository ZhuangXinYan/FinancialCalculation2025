using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_ExpressGoodsType:BaseEntity
    {
        [NoDisplay]
        public int ExpressId { get; set; }
        public string ExpressName { get; set; }
        public string GoodsTypeName { get; set; }

    }
}
