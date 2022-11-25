using System.Threading;

namespace Abg.Properties
{
    public class PropertyForwarder : IPropertyHandler
    {
        private static readonly ThreadLocal<PropertyForwarder> forwarder =
            new ThreadLocal<PropertyForwarder>(() => new PropertyForwarder());

        public static IProperty Forward(IProperty parent, IProperty child)
        {
            PropertyForwarder propertyForwarder = forwarder.Value;
            parent.Handle(propertyForwarder);
            child.Handle(propertyForwarder.helperHandler);
            return propertyForwarder.helperHandler.ForwardedProperty;
        }

        private IHelperHandler helperHandler;

        public void Handle<TValue>(IProperty<TValue> handler)
        {
            helperHandler = new HelperHandler<TValue>
            {
                ParentProperty = handler
            };
        }

        private interface IHelperHandler : IPropertyHandler
        {
            public IProperty ForwardedProperty { get; }
        }

        private class HelperHandler<TContainer> : IHelperHandler
        {
            public IProperty<TContainer> ParentProperty;

            public IProperty ForwardedProperty { get; set; }

            public void Handle<TValue>(IProperty<TValue> child)
            {
                // if (!(ParentProperty is IProperty<TContainer> typedParentProperty))
                //     throw new Exception(
                //         $"Can't forward property {Name} of type {typeof(TContainer)}, given property must implement {typeof(IProperty<TContainer>)}");
                ForwardedProperty = new SubProperty<TContainer, TValue>(ParentProperty, child);
            }
        }
    }
}