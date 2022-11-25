using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_BaseField_string_Bag
    {
        
        public static void ExposeStandardProperties()
        {
            PropertyBags<BaseField<string>>.Instance.AddProperties(
                new DelegateProperty<UnityEngine.UIElements.BaseField<string>, string>("value",
                    (UnityEngine.UIElements.BaseField<string> container, out string value) => value = container.value,
                    (UnityEngine.UIElements.BaseField<string> container, in string value) => container.value = value
                ),
                new DelegateProperty<UnityEngine.UIElements.BaseField<string>, string>("label",
                    (UnityEngine.UIElements.BaseField<string> container, out string value) => value = container.label,
                    (UnityEngine.UIElements.BaseField<string> container, in string value) => container.label = value
                )
            );
        }
    }
}