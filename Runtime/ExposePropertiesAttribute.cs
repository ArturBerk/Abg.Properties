using System;

namespace Abg.Properties
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class ExposePropertiesFromTypeAttribute : Attribute
    {
        public readonly Type Type;

        public ExposePropertiesFromTypeAttribute(Type type)
        {
            Type = type;
        }
    }
    
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class ExposePropertyFromTypeAttribute : Attribute
    {
        public readonly Type Type;
        public readonly string MemberName;
        public readonly string NameOverride;
    
        public ExposePropertyFromTypeAttribute(Type type, string memberName, string nameOverride = null)
        {
            Type = type;
            MemberName = memberName;
            NameOverride = nameOverride;
        }
    }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public sealed class ExposePropertiesAttribute : Attribute
    {
        public readonly bool ExposeAllProperties;

        public ExposePropertiesAttribute(bool exposeAllProperties = false)
        {
            ExposeAllProperties = exposeAllProperties;
        }
    }
    
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class ExposePropertyAttribute : Attribute
    {
        public readonly string NameOverride;

        public ExposePropertyAttribute(string nameOverride = null)
        {
            NameOverride = nameOverride;
        }
    }
}