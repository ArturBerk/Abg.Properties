using System;

namespace Abg.Properties
{
    public delegate void PropertyGetter<in TContainer, TValue>(TContainer container, out TValue value);

    public delegate void PropertySetter<in TContainer, TValue>(TContainer container, in TValue value);

    public class DelegateProperty<TContainer, TValue> : IProperty<TValue>
    {
        private readonly PropertyGetter<TContainer, TValue> getter;
        private readonly PropertySetter<TContainer, TValue> setter;
        public Type ContainerType { get; }
        public Type ValueType { get; }
        public PropertyPath Path { get; }
        public bool CanGet => getter != null;
        public bool CanSet => setter != null;

        public DelegateProperty(PropertyPath path, PropertyGetter<TContainer, TValue> getter,
            PropertySetter<TContainer, TValue> setter)
        {
            Path = path;
            this.getter = getter;
            this.setter = setter;
            ContainerType = typeof(TContainer);
            ValueType = typeof(TValue);
        }

        public void GetValue(object container, out TValue value)
        {
            getter((TContainer)container, out value);
        }

        public void SetValue(object container, in TValue value)
        {
            setter((TContainer)container, in value);
        }

        public IProperty Forward(IProperty parentProperty)
        {
            if (!(parentProperty is IProperty<TContainer> typedParentProperty))
                throw new Exception(
                    $"Can't forward property {Path} of type {typeof(TContainer)}, given property must implement {typeof(IProperty<TContainer>)}");
            return new SubProperty<TContainer, TValue>(typedParentProperty, this);
        }

        public void Handle(IPropertyHandler handler)
        {
            handler.Handle(this);
        }
    }
}