using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_BaseField_bool_Bag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<BaseField<bool>>.Instance.AddProperties(
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, bool>("value",
                    (UnityEngine.UIElements.BaseField<bool> container, out bool value) => value = container.value,
                    (UnityEngine.UIElements.BaseField<bool> container, in bool value) => container.value = value
                ),
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, string>("label",
                    (UnityEngine.UIElements.BaseField<bool> container, out string value) => value = container.label,
                    (UnityEngine.UIElements.BaseField<bool> container, in string value) => container.label = value
                )
            );
        }
    }
}