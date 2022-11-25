using System;

namespace Abg.Properties
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public class ExposePropertiesTypeAttribute : Attribute
    {
        public readonly Type Type;

        public ExposePropertiesTypeAttribute(Type type)
        {
            Type = type;
        }
    }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public class ExposePropertiesAttribute : Attribute
    {
    }
}