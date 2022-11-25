using Abg.Properties;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_GraphicBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Graphic>.Instance.AddProperties(
                new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Color>("color",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Color value) => value = container.color,
                    (UnityEngine.UI.Graphic container, in UnityEngine.Color value) => container.color = value
                ), new DelegateProperty<UnityEngine.UI.Graphic, System.Boolean>("raycastTarget",
                    (UnityEngine.UI.Graphic container, out System.Boolean value) => value = container.raycastTarget,
                    (UnityEngine.UI.Graphic container, in System.Boolean value) => container.raycastTarget = value
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Vector4>("raycastPadding",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Vector4 value) =>
                        value = container.raycastPadding,
                    (UnityEngine.UI.Graphic container, in UnityEngine.Vector4 value) => container.raycastPadding = value
                ), new DelegateProperty<UnityEngine.UI.Graphic, System.Int32>("depth",
                    (UnityEngine.UI.Graphic container, out System.Int32 value) => value = container.depth,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.RectTransform>("rectTransform",
                    (UnityEngine.UI.Graphic container, out UnityEngine.RectTransform value) =>
                        value = container.rectTransform,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Canvas>("canvas",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Canvas value) => value = container.canvas,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.CanvasRenderer>("canvasRenderer",
                    (UnityEngine.UI.Graphic container, out UnityEngine.CanvasRenderer value) =>
                        value = container.canvasRenderer,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Material>("defaultMaterial",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Material value) =>
                        value = container.defaultMaterial,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Material>("material",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Material value) => value = container.material,
                    (UnityEngine.UI.Graphic container, in UnityEngine.Material value) => container.material = value
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Material>("materialForRendering",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Material value) =>
                        value = container.materialForRendering,
                    null
                ), new DelegateProperty<UnityEngine.UI.Graphic, UnityEngine.Texture>("mainTexture",
                    (UnityEngine.UI.Graphic container, out UnityEngine.Texture value) => value = container.mainTexture,
                    null
                )
            );
        }
    }
}