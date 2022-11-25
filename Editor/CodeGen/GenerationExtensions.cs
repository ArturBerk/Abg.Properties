using System;

namespace Abg.Properties
{
    internal static class GenerationExtensions
    {
        public static SourceBuilder TypeFullname(this SourceBuilder sb, Type type)
        {
            if (type.IsGenericType)
            {
                sb.T(type.Namespace).T(".").T(type.Name.Substring(0, type.Name.IndexOf('`'))).T("<");
                var typeGenericTypeArguments = type.GenericTypeArguments;
                for (var index = 0; index < typeGenericTypeArguments.Length; index++)
                {
                    if (index > 0) sb.T(", ");
                    sb.TypeFullname(typeGenericTypeArguments[index]);
                }

                sb.T(">");
            }
            else
            {
                sb.T(type.FullName.Replace('+', '.'));
            }

            return sb;
        }

        public static SourceBuilder GenericType(this SourceBuilder sb, string genericType, Type type1)
        {
            sb.T(genericType).T("<").TypeFullname(type1).T(">");
            return sb;
        }

        public static SourceBuilder GenericType(this SourceBuilder sb, string genericType, Type type1, Type type2)
        {
            sb.T(genericType).T("<").TypeFullname(type1).T(",").TypeFullname(type2).T(">");
            return sb;
        }

        public static SourceBuilder GenericType(this SourceBuilder sb, Type genericType, Type type1)
        {
            sb.T(genericType.Namespace).T(".").T(genericType.Name.Substring(0, genericType.Name.IndexOf('`'))).T("<").TypeFullname(type1).T(">");
            return sb;
        }

        public static SourceBuilder GenericType(this SourceBuilder sb, Type genericType, Type type1, Type type2)
        {
            sb.T(genericType.Namespace).T(".").T(genericType.Name.Substring(0, genericType.Name.IndexOf('`'))).T("<").TypeFullname(type1).T(",").TypeFullname(type2).T(">");
            return sb;
        }
        
        // public static SourceBuilder DelegateProperty(this SourceBuilder sb, Type containerType, Type valueType)
        // {
        //     sb.T("Abg.Bindings.DelegateProperty<").TypeFullname(containerType).T(",").TypeFullname(valueType).T(">");
        //     return sb;
        // }
    }
}