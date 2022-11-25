using System.Runtime.CompilerServices;
using Abg.Bindings;
using Abg.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:StandardPropertiesExposed(typeof(TextMeshProUGUI))]
[assembly:StandardPropertiesExposed(typeof(Button))]
[assembly:StandardPropertiesExposed(typeof(InputField))]
[assembly:StandardPropertiesExposed(typeof(TMP_Text))]
[assembly:StandardPropertiesExposed(typeof(Graphic))]
[assembly:StandardPropertiesExposed(typeof(MaskableGraphic))]
[assembly:StandardPropertiesExposed(typeof(Selectable))]
[assembly:StandardPropertiesExposed(typeof(TMP_InputField))]
[assembly:StandardPropertiesExposed(typeof(Image))]

namespace Abg.Bindings
{
    internal static class UnityUIInitializer
    {
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            TMPro_TextMeshProUGUIBag.ExposeStandardProperties();
            UnityEngine_UI_ButtonBag.ExposeStandardProperties();
            TMPro_TMP_InputFieldBag.ExposeStandardProperties();
            TMPro_TMP_TextBag.ExposeStandardProperties();
            UnityEngine_UI_GraphicBag.ExposeStandardProperties();
            UnityEngine_UI_MaskableGraphicBag.ExposeStandardProperties();
            UnityEngine_UI_SelectableBag.ExposeStandardProperties();
            TMPro_TMP_InputFieldBag.ExposeStandardProperties();
            TMPro_TextMeshProUGUIBag.ExposeStandardProperties();
            UnityEngine_UI_ImageBag.ExposeStandardProperties();
        }
    }
}