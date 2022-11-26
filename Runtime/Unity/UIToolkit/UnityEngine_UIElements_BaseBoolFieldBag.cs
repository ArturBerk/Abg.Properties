#if UNITY_2021_2_OR_NEWER
using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_BaseBoolFieldBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<BaseBoolField>.Instance.AddProperties(
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.BaseBoolField, string>("text",
                    (UnityEngine.UIElements.BaseBoolField container, out string value) => value = container.text,
                    (UnityEngine.UIElements.BaseBoolField container, in string value) => container.text = value
                )
            );
        }
    }
}
#endif