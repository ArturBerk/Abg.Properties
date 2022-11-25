using Abg.Properties;
using TMPro;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class TMPro_TMP_TextBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<TMP_Text>.Instance.AddProperties(
                new SelfProperty<TMPro.TMP_Text>(),
                new DelegateProperty<TMPro.TMP_Text, System.String>("text",
                    (TMPro.TMP_Text container, out System.String value) => value = container.text,
                    (TMPro.TMP_Text container, in System.String value) => container.text = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.ITextPreprocessor>("textPreprocessor",
                    (TMPro.TMP_Text container, out TMPro.ITextPreprocessor value) => value = container.textPreprocessor,
                    (TMPro.TMP_Text container, in TMPro.ITextPreprocessor value) => container.textPreprocessor = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isRightToLeftText",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isRightToLeftText,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.isRightToLeftText = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_FontAsset>("font",
                    (TMPro.TMP_Text container, out TMPro.TMP_FontAsset value) => value = container.font,
                    (TMPro.TMP_Text container, in TMPro.TMP_FontAsset value) => container.font = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Material>("fontSharedMaterial",
                    (TMPro.TMP_Text container, out UnityEngine.Material value) => value = container.fontSharedMaterial,
                    (TMPro.TMP_Text container, in UnityEngine.Material value) => container.fontSharedMaterial = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Material[]>("fontSharedMaterials",
                    (TMPro.TMP_Text container, out UnityEngine.Material[] value) =>
                        value = container.fontSharedMaterials,
                    (TMPro.TMP_Text container, in UnityEngine.Material[] value) => container.fontSharedMaterials = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Material>("fontMaterial",
                    (TMPro.TMP_Text container, out UnityEngine.Material value) => value = container.fontMaterial,
                    (TMPro.TMP_Text container, in UnityEngine.Material value) => container.fontMaterial = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Material[]>("fontMaterials",
                    (TMPro.TMP_Text container, out UnityEngine.Material[] value) => value = container.fontMaterials,
                    (TMPro.TMP_Text container, in UnityEngine.Material[] value) => container.fontMaterials = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Color>("color",
                    (TMPro.TMP_Text container, out UnityEngine.Color value) => value = container.color,
                    (TMPro.TMP_Text container, in UnityEngine.Color value) => container.color = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("alpha",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.alpha,
                    (TMPro.TMP_Text container, in System.Single value) => container.alpha = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("enableVertexGradient",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.enableVertexGradient,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.enableVertexGradient = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.VertexGradient>("colorGradient",
                    (TMPro.TMP_Text container, out TMPro.VertexGradient value) => value = container.colorGradient,
                    (TMPro.TMP_Text container, in TMPro.VertexGradient value) => container.colorGradient = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_ColorGradient>("colorGradientPreset",
                    (TMPro.TMP_Text container, out TMPro.TMP_ColorGradient value) =>
                        value = container.colorGradientPreset,
                    (TMPro.TMP_Text container, in TMPro.TMP_ColorGradient value) =>
                        container.colorGradientPreset = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_SpriteAsset>("spriteAsset",
                    (TMPro.TMP_Text container, out TMPro.TMP_SpriteAsset value) => value = container.spriteAsset,
                    (TMPro.TMP_Text container, in TMPro.TMP_SpriteAsset value) => container.spriteAsset = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("tintAllSprites",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.tintAllSprites,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.tintAllSprites = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_StyleSheet>("styleSheet",
                    (TMPro.TMP_Text container, out TMPro.TMP_StyleSheet value) => value = container.styleSheet,
                    (TMPro.TMP_Text container, in TMPro.TMP_StyleSheet value) => container.styleSheet = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_Style>("textStyle",
                    (TMPro.TMP_Text container, out TMPro.TMP_Style value) => value = container.textStyle,
                    (TMPro.TMP_Text container, in TMPro.TMP_Style value) => container.textStyle = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("overrideColorTags",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.overrideColorTags,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.overrideColorTags = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Color32>("faceColor",
                    (TMPro.TMP_Text container, out UnityEngine.Color32 value) => value = container.faceColor,
                    (TMPro.TMP_Text container, in UnityEngine.Color32 value) => container.faceColor = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Color32>("outlineColor",
                    (TMPro.TMP_Text container, out UnityEngine.Color32 value) => value = container.outlineColor,
                    (TMPro.TMP_Text container, in UnityEngine.Color32 value) => container.outlineColor = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("outlineWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.outlineWidth,
                    (TMPro.TMP_Text container, in System.Single value) => container.outlineWidth = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("fontSize",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.fontSize,
                    (TMPro.TMP_Text container, in System.Single value) => container.fontSize = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.FontWeight>("fontWeight",
                    (TMPro.TMP_Text container, out TMPro.FontWeight value) => value = container.fontWeight,
                    (TMPro.TMP_Text container, in TMPro.FontWeight value) => container.fontWeight = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("pixelsPerUnit",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.pixelsPerUnit,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("enableAutoSizing",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.enableAutoSizing,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.enableAutoSizing = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("fontSizeMin",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.fontSizeMin,
                    (TMPro.TMP_Text container, in System.Single value) => container.fontSizeMin = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("fontSizeMax",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.fontSizeMax,
                    (TMPro.TMP_Text container, in System.Single value) => container.fontSizeMax = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.FontStyles>("fontStyle",
                    (TMPro.TMP_Text container, out TMPro.FontStyles value) => value = container.fontStyle,
                    (TMPro.TMP_Text container, in TMPro.FontStyles value) => container.fontStyle = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isUsingBold",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isUsingBold,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.HorizontalAlignmentOptions>("horizontalAlignment",
                    (TMPro.TMP_Text container, out TMPro.HorizontalAlignmentOptions value) =>
                        value = container.horizontalAlignment,
                    (TMPro.TMP_Text container, in TMPro.HorizontalAlignmentOptions value) =>
                        container.horizontalAlignment = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.VerticalAlignmentOptions>("verticalAlignment",
                    (TMPro.TMP_Text container, out TMPro.VerticalAlignmentOptions value) =>
                        value = container.verticalAlignment,
                    (TMPro.TMP_Text container, in TMPro.VerticalAlignmentOptions value) =>
                        container.verticalAlignment = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TextAlignmentOptions>("alignment",
                    (TMPro.TMP_Text container, out TMPro.TextAlignmentOptions value) => value = container.alignment,
                    (TMPro.TMP_Text container, in TMPro.TextAlignmentOptions value) => container.alignment = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("characterSpacing",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.characterSpacing,
                    (TMPro.TMP_Text container, in System.Single value) => container.characterSpacing = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("wordSpacing",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.wordSpacing,
                    (TMPro.TMP_Text container, in System.Single value) => container.wordSpacing = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("lineSpacing",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.lineSpacing,
                    (TMPro.TMP_Text container, in System.Single value) => container.lineSpacing = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("lineSpacingAdjustment",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.lineSpacingAdjustment,
                    (TMPro.TMP_Text container, in System.Single value) => container.lineSpacingAdjustment = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("paragraphSpacing",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.paragraphSpacing,
                    (TMPro.TMP_Text container, in System.Single value) => container.paragraphSpacing = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("characterWidthAdjustment",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.characterWidthAdjustment,
                    (TMPro.TMP_Text container, in System.Single value) => container.characterWidthAdjustment = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("enableWordWrapping",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.enableWordWrapping,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.enableWordWrapping = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("wordWrappingRatios",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.wordWrappingRatios,
                    (TMPro.TMP_Text container, in System.Single value) => container.wordWrappingRatios = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TextOverflowModes>("overflowMode",
                    (TMPro.TMP_Text container, out TMPro.TextOverflowModes value) => value = container.overflowMode,
                    (TMPro.TMP_Text container, in TMPro.TextOverflowModes value) => container.overflowMode = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isTextOverflowing",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isTextOverflowing,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("firstOverflowCharacterIndex",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.firstOverflowCharacterIndex,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_Text>("linkedTextComponent",
                    (TMPro.TMP_Text container, out TMPro.TMP_Text value) => value = container.linkedTextComponent,
                    (TMPro.TMP_Text container, in TMPro.TMP_Text value) => container.linkedTextComponent = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isTextTruncated",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isTextTruncated,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("enableKerning",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.enableKerning,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.enableKerning = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("extraPadding",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.extraPadding,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.extraPadding = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("richText",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.richText,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.richText = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("parseCtrlCharacters",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.parseCtrlCharacters,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.parseCtrlCharacters = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isOverlay",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isOverlay,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.isOverlay = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isOrthographic",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isOrthographic,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.isOrthographic = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("enableCulling",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.enableCulling,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.enableCulling = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("ignoreVisibility",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.ignoreVisibility,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.ignoreVisibility = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TextureMappingOptions>("horizontalMapping",
                    (TMPro.TMP_Text container, out TMPro.TextureMappingOptions value) =>
                        value = container.horizontalMapping,
                    (TMPro.TMP_Text container, in TMPro.TextureMappingOptions value) =>
                        container.horizontalMapping = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TextureMappingOptions>("verticalMapping",
                    (TMPro.TMP_Text container, out TMPro.TextureMappingOptions value) =>
                        value = container.verticalMapping,
                    (TMPro.TMP_Text container, in TMPro.TextureMappingOptions value) =>
                        container.verticalMapping = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("mappingUvLineOffset",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.mappingUvLineOffset,
                    (TMPro.TMP_Text container, in System.Single value) => container.mappingUvLineOffset = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TextRenderFlags>("renderMode",
                    (TMPro.TMP_Text container, out TMPro.TextRenderFlags value) => value = container.renderMode,
                    (TMPro.TMP_Text container, in TMPro.TextRenderFlags value) => container.renderMode = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.VertexSortingOrder>("geometrySortingOrder",
                    (TMPro.TMP_Text container, out TMPro.VertexSortingOrder value) =>
                        value = container.geometrySortingOrder,
                    (TMPro.TMP_Text container, in TMPro.VertexSortingOrder value) =>
                        container.geometrySortingOrder = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isTextObjectScaleStatic",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isTextObjectScaleStatic,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.isTextObjectScaleStatic = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("vertexBufferAutoSizeReduction",
                    (TMPro.TMP_Text container, out System.Boolean value) =>
                        value = container.vertexBufferAutoSizeReduction,
                    (TMPro.TMP_Text container, in System.Boolean value) =>
                        container.vertexBufferAutoSizeReduction = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("firstVisibleCharacter",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.firstVisibleCharacter,
                    (TMPro.TMP_Text container, in System.Int32 value) => container.firstVisibleCharacter = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("maxVisibleCharacters",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.maxVisibleCharacters,
                    (TMPro.TMP_Text container, in System.Int32 value) => container.maxVisibleCharacters = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("maxVisibleWords",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.maxVisibleWords,
                    (TMPro.TMP_Text container, in System.Int32 value) => container.maxVisibleWords = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("maxVisibleLines",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.maxVisibleLines,
                    (TMPro.TMP_Text container, in System.Int32 value) => container.maxVisibleLines = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("useMaxVisibleDescender",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.useMaxVisibleDescender,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.useMaxVisibleDescender = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("pageToDisplay",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.pageToDisplay,
                    (TMPro.TMP_Text container, in System.Int32 value) => container.pageToDisplay = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Vector4>("margin",
                    (TMPro.TMP_Text container, out UnityEngine.Vector4 value) => value = container.margin,
                    (TMPro.TMP_Text container, in UnityEngine.Vector4 value) => container.margin = value
                ), new DelegateProperty<TMPro.TMP_Text, TMPro.TMP_TextInfo>("textInfo",
                    (TMPro.TMP_Text container, out TMPro.TMP_TextInfo value) => value = container.textInfo,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("havePropertiesChanged",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.havePropertiesChanged,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.havePropertiesChanged = value
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isUsingLegacyAnimationComponent",
                    (TMPro.TMP_Text container, out System.Boolean value) =>
                        value = container.isUsingLegacyAnimationComponent,
                    (TMPro.TMP_Text container, in System.Boolean value) =>
                        container.isUsingLegacyAnimationComponent = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Transform>("transform",
                    (TMPro.TMP_Text container, out UnityEngine.Transform value) => value = container.transform,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.RectTransform>("rectTransform",
                    (TMPro.TMP_Text container, out UnityEngine.RectTransform value) => value = container.rectTransform,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("autoSizeTextContainer",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.autoSizeTextContainer,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.autoSizeTextContainer = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Mesh>("mesh",
                    (TMPro.TMP_Text container, out UnityEngine.Mesh value) => value = container.mesh,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Boolean>("isVolumetricText",
                    (TMPro.TMP_Text container, out System.Boolean value) => value = container.isVolumetricText,
                    (TMPro.TMP_Text container, in System.Boolean value) => container.isVolumetricText = value
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Bounds>("bounds",
                    (TMPro.TMP_Text container, out UnityEngine.Bounds value) => value = container.bounds,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, UnityEngine.Bounds>("textBounds",
                    (TMPro.TMP_Text container, out UnityEngine.Bounds value) => value = container.textBounds,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("flexibleHeight",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.flexibleHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("flexibleWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.flexibleWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("minWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.minWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("minHeight",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.minHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("maxWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.maxWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("maxHeight",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.maxHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("preferredWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.preferredWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("preferredHeight",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.preferredHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("renderedWidth",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.renderedWidth,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Single>("renderedHeight",
                    (TMPro.TMP_Text container, out System.Single value) => value = container.renderedHeight,
                    null
                ), new DelegateProperty<TMPro.TMP_Text, System.Int32>("layoutPriority",
                    (TMPro.TMP_Text container, out System.Int32 value) => value = container.layoutPriority,
                    null
                )
            );
        }
    }
}