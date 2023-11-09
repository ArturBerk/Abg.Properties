using Abg.Properties;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UIElements;

[assembly: AlwaysLinkAssembly]
[assembly:PropertiesExposedForType(typeof(Label))]
[assembly:PropertiesExposedForType(typeof(Button))]
[assembly:PropertiesExposedForType(typeof(TextElement))]
[assembly:PropertiesExposedForType(typeof(VisualElement))]
[assembly:PropertiesExposedForType(typeof(BaseField<bool>))]
[assembly:PropertiesExposedForType(typeof(BaseField<string>))]
[assembly:PropertiesExposedForType(typeof(TextInputBaseField<string>))]
[assembly:PropertiesExposedForType(typeof(TextField))]
[assembly:PropertiesExposedForType(typeof(Toggle))]
#if UNITY_2021_2_OR_NEWER
[assembly:PropertiesExposedForType(typeof(BaseBoolField))]
#endif
#if UNITY_2021_1_OR_NEWER
[assembly:PropertiesExposedForType(typeof(AbstractProgressBar))]
[assembly:PropertiesExposedForType(typeof(ProgressBar))]
#endif

namespace Abg.Properties
{
    [Preserve]
    public static class UnityUIToolkitInitializer
    {
        [Preserve]
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            UnityEngine_UIElements_LabelBag.ExposeStandardProperties();
            UnityEngine_UIElements_ButtonBag.ExposeStandardProperties();
            UnityEngine_UIElements_TextElementBag.ExposeStandardProperties();
            UnityEngine_UIElements_VisualElementBag.ExposeStandardProperties();
            UnityEngine_UIElements_BaseField_bool_Bag.ExposeStandardProperties();
            UnityEngine_UIElements_ToggleBag.ExposeStandardProperties();
            UnityEngine_UIElements_BaseField_string_Bag.ExposeStandardProperties();
            UnityEngine_UIElements_TextFieldBag.ExposeStandardProperties();
            
#if UNITY_2021_2_OR_NEWER
            UnityEngine_UIElements_BaseBoolFieldBag.ExposeStandardProperties();
#endif
#if UNITY_2021_1_OR_NEWER
            UnityEngine_UIElements_AbstractProgressBarBag.ExposeStandardProperties();
            UnityEngine_UIElements_ProgressBarBag.ExposeStandardProperties();
#endif
        }
    }
}