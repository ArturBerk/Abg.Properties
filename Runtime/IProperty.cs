using System;

namespace Abg.Properties
{
    public interface IProperty
    {
        Type ContainerType { get; }
        Type ValueType { get; }
        PropertyPath Path { get; }
        bool CanGet { get; }
        bool CanSet { get; }
        void Handle(IPropertyHandler handler);
    }

    public interface IProperty<TValue> : IProperty
    {
        void GetValue(object container, out TValue value);
        void SetValue(object container, in TValue value);
    }
}