using Abg.Properties;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_ButtonBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Button>.Instance.AddProperties(
                new SelfProperty<UnityEngine.UI.Button>(),
                new DelegateProperty<UnityEngine.UI.Button, UnityEngine.UI.Button.ButtonClickedEvent>("onClick",
                    (UnityEngine.UI.Button container, out UnityEngine.UI.Button.ButtonClickedEvent value) =>
                        value = container.onClick,
                    (UnityEngine.UI.Button container, in UnityEngine.UI.Button.ButtonClickedEvent value) =>
                        container.onClick = value
                )
            );
        }
    }
}