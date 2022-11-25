using System;

namespace Abg.Properties
{
    public class SelfProperty<TContainer> : IProperty<TContainer>
    {
        public Type ContainerType => typeof(TContainer);

        public Type ValueType => typeof(TContainer);

        public PropertyPath Path { get; }

        public bool CanGet => true;

        public bool CanSet => false;

        public SelfProperty()
        {
            Path = "self";
        }
        
        public void Handle(IPropertyHandler handler)
        {
            handler.Handle(this);
        }

        public void GetValue(object container, out TContainer value)
        {
            value = (TContainer)container;
        }

        public void SetValue(object container, in TContainer value)
        {
            throw new NotImplementedException();
        }
    }
}