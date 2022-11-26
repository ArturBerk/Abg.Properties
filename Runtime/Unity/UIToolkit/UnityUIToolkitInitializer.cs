using Abg.Properties;

using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:StandardPropertiesExposed(typeof(Label))]
[assembly:StandardPropertiesExposed(typeof(Button))]
[assembly:StandardPropertiesExposed(typeof(TextElement))]
[assembly:StandardPropertiesExposed(typeof(VisualElement))]
[assembly:StandardPropertiesExposed(typeof(BaseField<bool>))]
[assembly:StandardPropertiesExposed(typeof(BaseField<string>))]
[assembly:StandardPropertiesExposed(typeof(TextInputBaseField<string>))]
[assembly:StandardPropertiesExposed(typeof(TextField))]
[assembly:StandardPropertiesExposed(typeof(Toggle))]
#if UNITY_2021_2_OR_NEWER
[assembly:StandardPropertiesExposed(typeof(BaseBoolField))]
#endif
#if UNITY_2021_1_OR_NEWER
[assembly:StandardPropertiesExposed(typeof(AbstractProgressBar))]
[assembly:StandardPropertiesExposed(typeof(ProgressBar))]
#endif

namespace Abg.Bindings
{
    internal static class UnityUIToolkitInitializer
    {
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