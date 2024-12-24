using UnityEngine.UIElements;

namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class
        UnityEngine_UIElements_VisualElementBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<VisualElement>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.VisualElement>(),
                new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Object>("userData",
                    (UnityEngine.UIElements.VisualElement container, out System.Object value) =>
                        value = container.userData,
                    (UnityEngine.UIElements.VisualElement container, in System.Object value) =>
                        container.userData = value
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.UIElements.ITransform>(
                    "transform",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.UIElements.ITransform value) =>
                        value = container.transform,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.Rect>("layout",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.Rect value) =>
                        value = container.layout,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.Rect>("contentRect",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.Rect value) =>
                        value = container.contentRect,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.Rect>("worldBound",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.Rect value) =>
                        value = container.worldBound,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.Rect>("localBound",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.Rect value) =>
                        value = container.localBound,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.Matrix4x4>("worldTransform",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.Matrix4x4 value) =>
                        value = container.worldTransform,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.String>("name",
                    (UnityEngine.UIElements.VisualElement container, out System.String value) => value = container.name,
                    (UnityEngine.UIElements.VisualElement container, in System.String value) => container.name = value
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Boolean>("enabledInHierarchy",
                    (UnityEngine.UIElements.VisualElement container, out System.Boolean value) =>
                        value = container.enabledInHierarchy,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Boolean>("enabledSelf",
                    (UnityEngine.UIElements.VisualElement container, out System.Boolean value) =>
                        value = container.enabledSelf,
                    (UnityEngine.UIElements.VisualElement container, in System.Boolean value) =>
                        container.SetEnabled(value)
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Boolean>("display",
                    (UnityEngine.UIElements.VisualElement container, out System.Boolean value) => value =
                        ((UnityEngine.UIElements.IResolvedStyle)container).display == DisplayStyle.Flex,
                    (UnityEngine.UIElements.VisualElement container, in System.Boolean value) =>
                        container.style.display = value ? DisplayStyle.Flex : DisplayStyle.None
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Boolean>("visible",
                    (UnityEngine.UIElements.VisualElement container, out System.Boolean value) =>
                        value = container.visible,
                    (UnityEngine.UIElements.VisualElement container, in System.Boolean value) =>
                        container.visible = value
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.UIElements.VisualElement>(
                    "parent",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.UIElements.VisualElement value) =>
                        value = container.parent,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.UIElements.IPanel>("panel",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.UIElements.IPanel value) =>
                        value = container.panel,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.UIElements.IStyle>("style",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.UIElements.IStyle value) =>
                        value = container.style,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, UnityEngine.UIElements.ICustomStyle>(
                    "customStyle",
                    (UnityEngine.UIElements.VisualElement container, out UnityEngine.UIElements.ICustomStyle value) =>
                        value = container.customStyle,
                    null
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.String>("tooltip",
                    (UnityEngine.UIElements.VisualElement container, out System.String value) =>
                        value = container.tooltip,
                    (UnityEngine.UIElements.VisualElement container, in System.String value) =>
                        container.tooltip = value
                ), new DelegateProperty<UnityEngine.UIElements.VisualElement, System.Boolean>("display",
                    (UnityEngine.UIElements.VisualElement container, out System.Boolean value) =>
                        value = container.style.display == DisplayStyle.Flex,
                    (UnityEngine.UIElements.VisualElement container, in System.Boolean value) =>
                        container.style.display = value ? DisplayStyle.Flex : DisplayStyle.None
                )
            );
        }
    }
}