using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_WeightGrade:BaseEntity
    {
        public string Name { get; set; }
        public double StartWeight { get; set; }
        public double EndWeight { get; set; }
        [NoDisplay]
        public bool SpecialGrade { get; set; }
        [NoDisplay]
        public int ExpressId { get; set; }
        public string ExpressName { get; set; }
        public new string Remarks { get; set; }
    }
}
