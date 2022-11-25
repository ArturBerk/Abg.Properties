namespace Abg.Properties
{
    public interface ISubPropertyHandler
    {
        void Handle<TContainer, TValue>(SubProperty<TContainer, TValue> subProperty);
    }
}