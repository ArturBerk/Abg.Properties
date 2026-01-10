using System;
using Abg.Properties;
using System.Runtime.CompilerServices;

namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_Toggle_PropertyBag
    {
		public static void ExposeStandardProperties()
        {
            PropertyBags<UnityEngine.UI.Toggle>.Instance.AddProperties(
                new DelegateProperty<UnityEngine.UI.Toggle, UnityEngine.UI.Toggle.ToggleTransition>("toggleTransition",
                    (UnityEngine.UI.Toggle container, out UnityEngine.UI.Toggle.ToggleTransition value) => value = container.toggleTransition,
                    (UnityEngine.UI.Toggle container, in UnityEngine.UI.Toggle.ToggleTransition value) => container.toggleTransition = value),
                new DelegateProperty<UnityEngine.UI.Toggle, UnityEngine.UI.Graphic>("graphic",
                    (UnityEngine.UI.Toggle container, out UnityEngine.UI.Graphic value) => value = container.graphic,
                    (UnityEngine.UI.Toggle container, in UnityEngine.UI.Graphic value) => container.graphic = value),
                new DelegateProperty<UnityEngine.UI.Toggle, UnityEngine.UI.Toggle.ToggleEvent>("onValueChanged",
                    (UnityEngine.UI.Toggle container, out UnityEngine.UI.Toggle.ToggleEvent value) => value = container.onValueChanged,
                    (UnityEngine.UI.Toggle container, in UnityEngine.UI.Toggle.ToggleEvent value) => container.onValueChanged = value),
                new DelegateProperty<UnityEngine.UI.Toggle, UnityEngine.UI.ToggleGroup>("group",
                    (UnityEngine.UI.Toggle container, out UnityEngine.UI.ToggleGroup value) => value = container.group,
                    (UnityEngine.UI.Toggle container, in UnityEngine.UI.ToggleGroup value) => container.group = value),
                new DelegateProperty<UnityEngine.UI.Toggle, bool>("isOn",
                    (UnityEngine.UI.Toggle container, out bool value) => value = container.isOn,
                    (UnityEngine.UI.Toggle container, in bool value) => container.isOn = value)
            );
        }
    }
}