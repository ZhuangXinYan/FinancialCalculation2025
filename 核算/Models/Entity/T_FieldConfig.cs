using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Models.Entity.Base;

namespace 核算.Models.Entity
{
    public class T_FieldConfig:BaseEntity
    {
        public string FieldCode { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
    }

}
