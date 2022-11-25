using System;

namespace Abg.Properties
{
    public static class PropertyBagExtensions
    {
        public static IProperty GetProperty(this IPropertyBag propertyBag, PropertyPath propertyPath)
        {
            if (propertyPath.Length == 0) throw new Exception("Property path is empty");
            IProperty currentProperty = null;
            for (int i = 0; i < propertyPath.Length; i++)
            {
                PropertyPath.Element element = propertyPath[i];
                if (element.Type != PropertyPath.ElementType.Property) throw new Exception("Indexer not supported");
                var property = propertyBag.GetProperty(element.Name);
                var isNotLastPathElement = i < propertyPath.Length - 1;
                if (isNotLastPathElement && property.ValueType.IsValueType)
                {
                    var valuePropertyPath = propertyPath.SubPath(i, 2);
                    property = propertyBag.GetProperty(valuePropertyPath.ToString());
                    ++i;
                    isNotLastPathElement = i < propertyPath.Length - 1;
                    while (isNotLastPathElement && property.ValueType.IsValueType)
                    {
                        valuePropertyPath = propertyPath.SubPath(i, valuePropertyPath.Length + 1);
                        property = propertyBag.GetProperty(valuePropertyPath.ToString());
                    }
                }

                if (currentProperty != null)
                {
                    property = PropertyForwarder.Forward(currentProperty, property);
                }

                currentProperty = property;
                if (isNotLastPathElement)
                {
                    propertyBag = PropertyBags.InstanceForContainer(currentProperty.ValueType);
                }
            }

            return currentProperty;
        }

        internal static Func<IPropertyBag> GetFallbackToParent(this Type containerType)
        {
            var baseType = containerType.BaseType;
            if (baseType == null || baseType == typeof(object)) return null;
            return PropertyBags.GetProvider(baseType);
        }
    }
}