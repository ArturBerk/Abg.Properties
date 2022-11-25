using System;

namespace Abg.Properties
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public class StandardPropertiesExposedAttribute : Attribute
    {
        public readonly Type ContainerType;

        public StandardPropertiesExposedAttribute(Type containerType)
        {
            ContainerType = containerType;
        }
    }
}