using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class
        UnityEngine_UIElements_TextElementBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<TextElement>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.TextElement>(),
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.TextElement, System.String>("text",
                    (UnityEngine.UIElements.TextElement container, out System.String value) => value = container.text,
                    (UnityEngine.UIElements.TextElement container, in System.String value) => container.text = value
                )
            );
        }
    }
}