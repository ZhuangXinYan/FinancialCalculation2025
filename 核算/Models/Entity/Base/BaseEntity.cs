using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 核算.Helper;

namespace 核算.Models.Entity.Base
{
    public class BaseEntity
    {
        public int Id { get; set; }
        
        [NoDisplay]
        public int CreateBy { get; set; }
        
        [NoDisplay]
        public int UpdateBy { get; set; }
        
        [NoDisplay]
        public string CreateByName { get; set; }
        
        [NoDisplay]
        public string UpdateByName { get; set; }
        
        [NoDisplay]
        public DateTime CreateTime { get; set; }
        
        [NoDisplay]
        public DateTime UpdateTime { get; set; }
        
        [LocalDeleted]
        [NoDisplay]
        public bool IsDelete { get; set; }
        
        public string Remarks { get; set; }
    }
}
