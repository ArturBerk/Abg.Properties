using TMPro;

namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class TMPro_TextMeshProUGUIBag
    {
        [UnityEngine.Scripting.PreserveAttribute]
        public static void ExposeStandardProperties()
        {
            PropertyBags<TextMeshProUGUI>.Instance.AddProperties(
                new SelfProperty<TMPro.TextMeshProUGUI>(),
                new DelegateProperty<TMPro.TextMeshProUGUI, UnityEngine.Material>("materialForRendering",
                    (TMPro.TextMeshProUGUI container, out UnityEngine.Material value) =>
                        value = container.materialForRendering,
                    null
                ), new DelegateProperty<TMPro.TextMeshProUGUI, System.Boolean>("autoSizeTextContainer",
                    (TMPro.TextMeshProUGUI container, out System.Boolean value) =>
                        value = container.autoSizeTextContainer,
                    (TMPro.TextMeshProUGUI container, in System.Boolean value) =>
                        container.autoSizeTextContainer = value
                ), new DelegateProperty<TMPro.TextMeshProUGUI, UnityEngine.Mesh>("mesh",
                    (TMPro.TextMeshProUGUI container, out UnityEngine.Mesh value) => value = container.mesh,
                    null
                ), new DelegateProperty<TMPro.TextMeshProUGUI, UnityEngine.CanvasRenderer>("canvasRenderer",
                    (TMPro.TextMeshProUGUI container, out UnityEngine.CanvasRenderer value) =>
                        value = container.canvasRenderer,
                    null
                ), new DelegateProperty<TMPro.TextMeshProUGUI, UnityEngine.Vector4>("maskOffset",
                    (TMPro.TextMeshProUGUI container, out UnityEngine.Vector4 value) => value = container.maskOffset,
                    (TMPro.TextMeshProUGUI container, in UnityEngine.Vector4 value) => container.maskOffset = value
                )
            );
        }
    }
}