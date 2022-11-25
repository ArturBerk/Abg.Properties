namespace Abg.Properties
{
    public interface IPropertyHandler
    {
        void Handle<TValue>(IProperty<TValue> handler);
    }
}