using System;

namespace Abg.Properties
{
    public interface ISubProperty
    {
        void Handle(ISubPropertyHandler subPropertyHandler);
    }

    public class SubProperty<TContainer, TValue> : IProperty<TValue>, ISubProperty
    {
        private readonly IProperty<TContainer> parentProperty;
        private readonly IProperty<TValue> childProperty;

        public IProperty<TContainer> ParentProperty => parentProperty;
        public IProperty<TValue> ChildProperty => childProperty;

        public SubProperty(IProperty<TContainer> parentProperty, IProperty<TValue> childProperty)
        {
            this.parentProperty = parentProperty;
            this.childProperty = childProperty;
            Path = parentProperty.Path.Combine(childProperty.Path);
        }

        public Type ContainerType => parentProperty.ContainerType;

        public Type ValueType => childProperty.ValueType;

        public PropertyPath Path { get; }

        public bool CanGet => parentProperty.CanGet && childProperty.CanGet;

        public bool CanSet => parentProperty.CanSet && childProperty.CanSet;

        public void GetValue(object container, out TValue value)
        {
            parentProperty.GetValue(container, out var subContainer);
            childProperty.GetValue(subContainer, out value);
        }

        public void SetValue(object container, in TValue value)
        {
            parentProperty.GetValue(container, out var subContainer);
            childProperty.SetValue(subContainer, value);
        }

        public void Handle(IPropertyHandler handler)
        {
            handler.Handle(this);
        }

        public void Handle(ISubPropertyHandler subPropertyHandler)
        {
            subPropertyHandler.Handle(this);
        }
    }
}