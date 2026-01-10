using Abg.Properties;
using TMPro;
using UnityEngine.Scripting;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly: AlwaysLinkAssembly]
[assembly:PropertiesExposedForType(typeof(TextMeshProUGUI))]
[assembly:PropertiesExposedForType(typeof(Button))]
[assembly:PropertiesExposedForType(typeof(InputField))]
[assembly:PropertiesExposedForType(typeof(TMP_Text))]
[assembly:PropertiesExposedForType(typeof(Graphic))] 
[assembly:PropertiesExposedForType(typeof(MaskableGraphic))]
[assembly:PropertiesExposedForType(typeof(Selectable))]
[assembly:PropertiesExposedForType(typeof(TMP_InputField))]
[assembly:PropertiesExposedForType(typeof(Image))]
[assembly:PropertiesExposedForType(typeof(Toggle))]

namespace Abg.Properties
{
    [Preserve]
    public static class UnityUIInitializer
    {
        [Preserve]
// #if UNITY_EDITOR
//         [InitializeOnLoadMethod]
//         private static void InitializeEditor()
// #else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] 
        public static void Initialize()
//#endif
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
            UnityEngine_CanvasProperties.ExposeStandardProperties();
            UnityEngine_CanvasGroupProperties.ExposeStandardProperties();
            UnityEngine_UI_Toggle_PropertyBag.ExposeStandardProperties();
        }
    }
}