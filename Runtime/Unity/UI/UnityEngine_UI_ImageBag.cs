using Abg.Properties;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_ImageBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Image>.Instance.AddProperties(
                new SelfProperty<UnityEngine.UI.Image>(),
                new DelegateProperty<UnityEngine.UI.Image, UnityEngine.Sprite>("sprite",
                    (UnityEngine.UI.Image container, out UnityEngine.Sprite value) => value = container.sprite,
                    (UnityEngine.UI.Image container, in UnityEngine.Sprite value) => container.sprite = value
                ), new DelegateProperty<UnityEngine.UI.Image, UnityEngine.Sprite>("overrideSprite",
                    (UnityEngine.UI.Image container, out UnityEngine.Sprite value) => value = container.overrideSprite,
                    (UnityEngine.UI.Image container, in UnityEngine.Sprite value) => container.overrideSprite = value
                ), new DelegateProperty<UnityEngine.UI.Image, UnityEngine.UI.Image.Type>("type",
                    (UnityEngine.UI.Image container, out UnityEngine.UI.Image.Type value) => value = container.type,
                    (UnityEngine.UI.Image container, in UnityEngine.UI.Image.Type value) => container.type = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Boolean>("preserveAspect",
                    (UnityEngine.UI.Image container, out System.Boolean value) => value = container.preserveAspect,
                    (UnityEngine.UI.Image container, in System.Boolean value) => container.preserveAspect = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Boolean>("fillCenter",
                    (UnityEngine.UI.Image container, out System.Boolean value) => value = container.fillCenter,
                    (UnityEngine.UI.Image container, in System.Boolean value) => container.fillCenter = value
                ), new DelegateProperty<UnityEngine.UI.Image, UnityEngine.UI.Image.FillMethod>("fillMethod",
                    (UnityEngine.UI.Image container, out UnityEngine.UI.Image.FillMethod value) =>
                        value = container.fillMethod,
                    (UnityEngine.UI.Image container, in UnityEngine.UI.Image.FillMethod value) =>
                        container.fillMethod = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("fillAmount",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.fillAmount,
                    (UnityEngine.UI.Image container, in System.Single value) => container.fillAmount = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Boolean>("fillClockwise",
                    (UnityEngine.UI.Image container, out System.Boolean value) => value = container.fillClockwise,
                    (UnityEngine.UI.Image container, in System.Boolean value) => container.fillClockwise = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Int32>("fillOrigin",
                    (UnityEngine.UI.Image container, out System.Int32 value) => value = container.fillOrigin,
                    (UnityEngine.UI.Image container, in System.Int32 value) => container.fillOrigin = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("eventAlphaThreshold",
                    (UnityEngine.UI.Image container, out System.Single value) =>
                        value = container.alphaHitTestMinimumThreshold,
                    (UnityEngine.UI.Image container, in System.Single value) =>
                        container.alphaHitTestMinimumThreshold = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("alphaHitTestMinimumThreshold",
                    (UnityEngine.UI.Image container, out System.Single value) =>
                        value = container.alphaHitTestMinimumThreshold,
                    (UnityEngine.UI.Image container, in System.Single value) =>
                        container.alphaHitTestMinimumThreshold = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Boolean>("useSpriteMesh",
                    (UnityEngine.UI.Image container, out System.Boolean value) => value = container.useSpriteMesh,
                    (UnityEngine.UI.Image container, in System.Boolean value) => container.useSpriteMesh = value
                ), new DelegateProperty<UnityEngine.UI.Image, UnityEngine.Texture>("mainTexture",
                    (UnityEngine.UI.Image container, out UnityEngine.Texture value) => value = container.mainTexture,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Boolean>("hasBorder",
                    (UnityEngine.UI.Image container, out System.Boolean value) => value = container.hasBorder,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("pixelsPerUnitMultiplier",
                    (UnityEngine.UI.Image container, out System.Single value) =>
                        value = container.pixelsPerUnitMultiplier,
                    (UnityEngine.UI.Image container, in System.Single value) =>
                        container.pixelsPerUnitMultiplier = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("pixelsPerUnit",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.pixelsPerUnit,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, UnityEngine.Material>("material",
                    (UnityEngine.UI.Image container, out UnityEngine.Material value) => value = container.material,
                    (UnityEngine.UI.Image container, in UnityEngine.Material value) => container.material = value
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("minWidth",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.minWidth,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("preferredWidth",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.preferredWidth,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("flexibleWidth",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.flexibleWidth,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("minHeight",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.minHeight,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("preferredHeight",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.preferredHeight,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Single>("flexibleHeight",
                    (UnityEngine.UI.Image container, out System.Single value) => value = container.flexibleHeight,
                    null
                ), new DelegateProperty<UnityEngine.UI.Image, System.Int32>("layoutPriority",
                    (UnityEngine.UI.Image container, out System.Int32 value) => value = container.layoutPriority,
                    null
                )
            );
        }
    }
}