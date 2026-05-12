 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_Price:BaseEntity
    {
        [NoDisplay]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        [NoDisplay]
        public int ExpressId { get; set; }

        public string ExpressName { get; set; }

        [NoDisplay]
        public int ExpressAreaId { get; set; }

        public string ExpressAreaName { get; set; }

        [NoDisplay]
        public int WeightGradeId { get; set; }

        public string WeightGradeName { get; set; }
        
        public double Price { get; set; }
        public new string Remarks { get; set; }
    }
}
