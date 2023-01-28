using System;

namespace Abg.Properties
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public class ExposePropertiesForTypeAttribute : Attribute
    {
        public readonly Type Type;

        public ExposePropertiesForTypeAttribute(Type type)
        {
            Type = type;
        }
    }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public class ExposePropertiesAttribute : Attribute
    {
    }
}