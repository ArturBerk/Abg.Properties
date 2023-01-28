using System;

namespace Abg.Properties
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public class PropertiesExposedForTypeAttribute : Attribute
    {
        public readonly Type ContainerType;

        public PropertiesExposedForTypeAttribute(Type containerType)
        {
            ContainerType = containerType;
        }
    }
}