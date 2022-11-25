using Abg.Properties;
using TMPro;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class TMPro_TMP_InputFieldBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<TMP_InputField>.Instance.AddProperties(
                new SelfProperty<TMPro.TMP_InputField>(), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>(
                    "shouldHideMobileInput",
                    (TMPro.TMP_InputField container, out System.Boolean value) =>
                        value = container.shouldHideMobileInput,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.shouldHideMobileInput = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("shouldHideSoftKeyboard",
                    (TMPro.TMP_InputField container, out System.Boolean value) =>
                        value = container.shouldHideSoftKeyboard,
                    (TMPro.TMP_InputField container, in System.Boolean value) =>
                        container.shouldHideSoftKeyboard = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.String>("text",
                    (TMPro.TMP_InputField container, out System.String value) => value = container.text,
                    (TMPro.TMP_InputField container, in System.String value) => container.text = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("isFocused",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.isFocused,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("caretBlinkRate",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.caretBlinkRate,
                    (TMPro.TMP_InputField container, in System.Single value) => container.caretBlinkRate = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("caretWidth",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.caretWidth,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.caretWidth = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.RectTransform>("textViewport",
                    (TMPro.TMP_InputField container, out UnityEngine.RectTransform value) =>
                        value = container.textViewport,
                    (TMPro.TMP_InputField container, in UnityEngine.RectTransform value) =>
                        container.textViewport = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_Text>("textComponent",
                    (TMPro.TMP_InputField container, out TMPro.TMP_Text value) => value = container.textComponent,
                    (TMPro.TMP_InputField container, in TMPro.TMP_Text value) => container.textComponent = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.UI.Graphic>("placeholder",
                    (TMPro.TMP_InputField container, out UnityEngine.UI.Graphic value) => value = container.placeholder,
                    (TMPro.TMP_InputField container, in UnityEngine.UI.Graphic value) => container.placeholder = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.UI.Scrollbar>("verticalScrollbar",
                    (TMPro.TMP_InputField container, out UnityEngine.UI.Scrollbar value) =>
                        value = container.verticalScrollbar,
                    (TMPro.TMP_InputField container, in UnityEngine.UI.Scrollbar value) =>
                        container.verticalScrollbar = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("scrollSensitivity",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.scrollSensitivity,
                    (TMPro.TMP_InputField container, in System.Single value) => container.scrollSensitivity = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.Color>("caretColor",
                    (TMPro.TMP_InputField container, out UnityEngine.Color value) => value = container.caretColor,
                    (TMPro.TMP_InputField container, in UnityEngine.Color value) => container.caretColor = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("customCaretColor",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.customCaretColor,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.customCaretColor = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.Color>("selectionColor",
                    (TMPro.TMP_InputField container, out UnityEngine.Color value) => value = container.selectionColor,
                    (TMPro.TMP_InputField container, in UnityEngine.Color value) => container.selectionColor = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.SubmitEvent>("onEndEdit",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.SubmitEvent value) =>
                        value = container.onEndEdit,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.SubmitEvent value) =>
                        container.onEndEdit = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.SubmitEvent>("onSubmit",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.SubmitEvent value) =>
                        value = container.onSubmit,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.SubmitEvent value) =>
                        container.onSubmit = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.SelectionEvent>("onSelect",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.SelectionEvent value) =>
                        value = container.onSelect,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.SelectionEvent value) =>
                        container.onSelect = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.SelectionEvent>("onDeselect",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.SelectionEvent value) =>
                        value = container.onDeselect,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.SelectionEvent value) =>
                        container.onDeselect = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.TextSelectionEvent>(
                    "onTextSelection",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.TextSelectionEvent value) =>
                        value = container.onTextSelection,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.TextSelectionEvent value) =>
                        container.onTextSelection = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.TextSelectionEvent>(
                    "onEndTextSelection",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.TextSelectionEvent value) =>
                        value = container.onEndTextSelection,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.TextSelectionEvent value) =>
                        container.onEndTextSelection = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.OnChangeEvent>("onValueChanged",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.OnChangeEvent value) =>
                        value = container.onValueChanged,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.OnChangeEvent value) =>
                        container.onValueChanged = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.TouchScreenKeyboardEvent>(
                    "onTouchScreenKeyboardStatusChanged",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.TouchScreenKeyboardEvent value) =>
                        value = container.onTouchScreenKeyboardStatusChanged,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.TouchScreenKeyboardEvent value) =>
                        container.onTouchScreenKeyboardStatusChanged = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.OnValidateInput>("onValidateInput",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.OnValidateInput value) =>
                        value = container.onValidateInput,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.OnValidateInput value) =>
                        container.onValidateInput = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("characterLimit",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.characterLimit,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.characterLimit = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("pointSize",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.pointSize,
                    (TMPro.TMP_InputField container, in System.Single value) => container.pointSize = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_FontAsset>("fontAsset",
                    (TMPro.TMP_InputField container, out TMPro.TMP_FontAsset value) => value = container.fontAsset,
                    (TMPro.TMP_InputField container, in TMPro.TMP_FontAsset value) => container.fontAsset = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("onFocusSelectAll",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.onFocusSelectAll,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.onFocusSelectAll = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("resetOnDeActivation",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.resetOnDeActivation,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.resetOnDeActivation = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("restoreOriginalTextOnEscape",
                    (TMPro.TMP_InputField container, out System.Boolean value) =>
                        value = container.restoreOriginalTextOnEscape,
                    (TMPro.TMP_InputField container, in System.Boolean value) =>
                        container.restoreOriginalTextOnEscape = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("isRichTextEditingAllowed",
                    (TMPro.TMP_InputField container, out System.Boolean value) =>
                        value = container.isRichTextEditingAllowed,
                    (TMPro.TMP_InputField container, in System.Boolean value) =>
                        container.isRichTextEditingAllowed = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.ContentType>("contentType",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.ContentType value) =>
                        value = container.contentType,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.ContentType value) =>
                        container.contentType = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.LineType>("lineType",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.LineType value) =>
                        value = container.lineType,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.LineType value) =>
                        container.lineType = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("lineLimit",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.lineLimit,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.lineLimit = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.InputType>("inputType",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.InputType value) =>
                        value = container.inputType,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.InputType value) =>
                        container.inputType = value
                ), new DelegateProperty<TMPro.TMP_InputField, UnityEngine.TouchScreenKeyboardType>("keyboardType",
                    (TMPro.TMP_InputField container, out UnityEngine.TouchScreenKeyboardType value) =>
                        value = container.keyboardType,
                    (TMPro.TMP_InputField container, in UnityEngine.TouchScreenKeyboardType value) =>
                        container.keyboardType = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputField.CharacterValidation>(
                    "characterValidation",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputField.CharacterValidation value) =>
                        value = container.characterValidation,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputField.CharacterValidation value) =>
                        container.characterValidation = value
                ), new DelegateProperty<TMPro.TMP_InputField, TMPro.TMP_InputValidator>("inputValidator",
                    (TMPro.TMP_InputField container, out TMPro.TMP_InputValidator value) =>
                        value = container.inputValidator,
                    (TMPro.TMP_InputField container, in TMPro.TMP_InputValidator value) =>
                        container.inputValidator = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("readOnly",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.readOnly,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.readOnly = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("richText",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.richText,
                    (TMPro.TMP_InputField container, in System.Boolean value) => container.richText = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("multiLine",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.multiLine,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Char>("asteriskChar",
                    (TMPro.TMP_InputField container, out System.Char value) => value = container.asteriskChar,
                    (TMPro.TMP_InputField container, in System.Char value) => container.asteriskChar = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Boolean>("wasCanceled",
                    (TMPro.TMP_InputField container, out System.Boolean value) => value = container.wasCanceled,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("caretPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.caretPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.caretPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("selectionAnchorPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) =>
                        value = container.selectionAnchorPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.selectionAnchorPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("selectionFocusPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) =>
                        value = container.selectionFocusPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.selectionFocusPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("stringPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.stringPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) => container.stringPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("selectionStringAnchorPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) =>
                        value = container.selectionStringAnchorPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) =>
                        container.selectionStringAnchorPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("selectionStringFocusPosition",
                    (TMPro.TMP_InputField container, out System.Int32 value) =>
                        value = container.selectionStringFocusPosition,
                    (TMPro.TMP_InputField container, in System.Int32 value) =>
                        container.selectionStringFocusPosition = value
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("minWidth",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.minWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("preferredWidth",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.preferredWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("flexibleWidth",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.flexibleWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("minHeight",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.minHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("preferredHeight",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.preferredHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Single>("flexibleHeight",
                    (TMPro.TMP_InputField container, out System.Single value) => value = container.flexibleHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_InputField, System.Int32>("layoutPriority",
                    (TMPro.TMP_InputField container, out System.Int32 value) => value = container.layoutPriority,
                    null
                )
            );
        }
    }
}