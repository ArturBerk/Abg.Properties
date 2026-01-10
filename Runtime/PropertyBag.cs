using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Abg.Properties
{
    public class PropertyBag : IPropertyBag
    {
        protected Dictionary<string, IProperty> Properties;
        protected readonly Func<IPropertyBag> FallbackProvider;
        private readonly Type containerType;
        private IPropertyBag fallback;
        private bool fallbackInitialized;

        protected PropertyBag(Type containerType, Func<IPropertyBag> fallbackProvider)
        {
            FallbackProvider = fallbackProvider;
            this.containerType = containerType;
        }

        public IProperty GetProperty(string name)
        {
            if (TryGetProperty(name, out var property)) return property;
            if (TryGetFallbackProperty(name, out property)) return property;

            throw new Exception($"Property {name} not found in type {containerType}");
        }

        public bool TryGetProperty(string name, out IProperty property)
        {
            if (Properties != null && Properties.TryGetValue(name, out property)) return true;
            return TryGetFallbackProperty(name, out property);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool TryGetFallbackProperty(string name, out IProperty property)
        {
            if (!fallbackInitialized)
                fallback = FallbackProvider?.Invoke();
            if (fallback == null)
            {
                property = null;
                return false;
            }

            return fallback.TryGetProperty(name, out property);
        }

        public IEnumerable<IProperty> AllProperties
        {
            get
            {
                if (FallbackProvider != null)
                {
                    var p = FallbackProvider();
                    if (p != null)
                    {
                        foreach (IProperty property in p.AllProperties)
                        {
                            yield return property;
                        }
                    }
                }

                if (Properties == null) yield break;
                foreach (IProperty property in Properties.Values)
                {
                    yield return property;
                }
            }
        }

        public IEnumerable<IProperty> OwnProperties
        {
            get
            {
                if (Properties == null) yield break;
                foreach (IProperty property in Properties.Values)
                {
                    yield return property;
                }
            }
        }

        public void AddProperties(params IProperty[] properties)
        {
            if (properties == null || properties.Length == 0) return;
            var newProperties = Properties != null
                ? new Dictionary<string, IProperty>(Properties)
                : new Dictionary<string, IProperty>();
            foreach (IProperty property in properties)
            {
                newProperties[property.Path.ToString()] = property;
            }

            Properties = newProperties;
        }
    }

    public class PropertyBag<TContainer> : PropertyBag
    {
        public PropertyBag(Func<IPropertyBag> fallbackProvider = null) : base(typeof(TContainer), fallbackProvider)
        {
        }
    }
}