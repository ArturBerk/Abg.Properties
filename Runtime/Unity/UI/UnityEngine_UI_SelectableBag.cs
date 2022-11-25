using Abg.Properties;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_SelectableBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Selectable>.Instance.AddProperties(
                new SelfProperty<UnityEngine.UI.Selectable>(),
                new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.Navigation>("navigation",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Navigation value) =>
                        value = container.navigation,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Navigation value) =>
                        container.navigation = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.Selectable.Transition>("transition",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Selectable.Transition value) =>
                        value = container.transition,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Selectable.Transition value) =>
                        container.transition = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.ColorBlock>("colors",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.ColorBlock value) =>
                        value = container.colors,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.ColorBlock value) =>
                        container.colors = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.SpriteState>("spriteState",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.SpriteState value) =>
                        value = container.spriteState,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.SpriteState value) =>
                        container.spriteState = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.AnimationTriggers>(
                    "animationTriggers",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.AnimationTriggers value) =>
                        value = container.animationTriggers,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.AnimationTriggers value) =>
                        container.animationTriggers = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.Graphic>("targetGraphic",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Graphic value) =>
                        value = container.targetGraphic,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Graphic value) =>
                        container.targetGraphic = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, System.Boolean>("interactable",
                    (UnityEngine.UI.Selectable container, out System.Boolean value) => value = container.interactable,
                    (UnityEngine.UI.Selectable container, in System.Boolean value) => container.interactable = value
                ), new DelegateProperty<UnityEngine.UI.Selectable, UnityEngine.UI.Image>("image",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Image value) => value = container.image,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Image value) => container.image = value
                )
            );
        }
    }
}