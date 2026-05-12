using System;

namespace 核算.Helper
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class TableAttribute : Attribute
    {
        public string TableName { get; set; }
        
        public TableAttribute(string tableName)
        {
            TableName = tableName;
        }
    }
}