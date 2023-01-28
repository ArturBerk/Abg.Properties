using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace Abg.Properties
{
    public static class PropertyBags
    {
        internal static readonly HashSet<Type> registeredBags = new HashSet<Type>();
        private static readonly ConcurrentDictionary<Type, Func<IPropertyBag>> propertyBags =
            new ConcurrentDictionary<Type, Func<IPropertyBag>>();

        public static ISet<Type> RegisteredTypes => registeredBags;

        public static IPropertyBag InstanceForContainer(Type containerType)
        {
            return GetProvider(containerType)();
        }

        internal static Func<IPropertyBag> GetProvider(Type containerType)
        {
            if (propertyBags.TryGetValue(containerType, out var bagProvider)) return bagProvider;

            var getProviderMethod = typeof(PropertyBags<>).MakeGenericType(containerType).GetMethod("GetProvider",
                BindingFlags.Static | BindingFlags.NonPublic);
            bagProvider = (Func<IPropertyBag>)getProviderMethod.Invoke(null, Array.Empty<object>());
            propertyBags[containerType] = bagProvider;

            return bagProvider;
        }
    }

    public sealed class PropertyBags<TContainer> where TContainer : class
    {
        private static IPropertyBag instance;

        public static IPropertyBag Instance
        {
            get
            {
                if (instance == null)
                {
                    PropertyBags.registeredBags.Add(typeof(TContainer));
                    instance = new PropertyBag(typeof(TContainer), typeof(TContainer).GetFallbackToParent());
                }

                return instance;
            }
            // set
            // {
            //     instance = value;
            //     if (instance != null)
            //     {
            //         PropertyBags.registeredBags.Add(typeof(TContainer));
            //         // Guard IL2CPP
            //         GetProvider();
            //     }
            // }
        }

        internal static Func<IPropertyBag> GetProvider() => GetInstance;

        public static IPropertyBag GetInstance()
        {
            return Instance;
        }
    }
}