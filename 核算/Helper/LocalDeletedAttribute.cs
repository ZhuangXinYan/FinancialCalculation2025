using System;

namespace 核算.Helper
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public class LocalDeletedAttribute:Attribute
    {
        
    }
}