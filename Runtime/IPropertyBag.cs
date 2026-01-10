using System.Collections.Generic;

namespace Abg.Properties
{
    public interface IPropertyBag
    {
        IProperty GetProperty(string name);
        bool TryGetProperty(string name, out IProperty property);
        IEnumerable<IProperty> AllProperties { get; }
        IEnumerable<IProperty> OwnProperties { get; }
        void AddProperties(params IProperty[] properties);
    }
}