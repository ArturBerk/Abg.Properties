namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_CanvasGroupProperties
    {
        public static void ExposeStandardProperties()
        {
            var propertyBag = Abg.Properties.PropertyBags<UnityEngine.CanvasGroup>.Instance;
            propertyBag.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.CanvasGroup>(),
                new Abg.Properties.DelegateProperty<UnityEngine.CanvasGroup,float>("alpha",
                    (UnityEngine.CanvasGroup container, out float value) => value = container.alpha,
                    (UnityEngine.CanvasGroup container, in float value) => container.alpha = value),
                new Abg.Properties.DelegateProperty<UnityEngine.CanvasGroup,bool>("interactable",
                    (UnityEngine.CanvasGroup container, out bool value) => value = container.interactable,
                    (UnityEngine.CanvasGroup container, in bool value) => container.interactable = value),
                new Abg.Properties.DelegateProperty<UnityEngine.CanvasGroup,bool>("blocksRaycasts",
                    (UnityEngine.CanvasGroup container, out bool value) => value = container.blocksRaycasts,
                    (UnityEngine.CanvasGroup container, in bool value) => container.blocksRaycasts = value),
                new Abg.Properties.DelegateProperty<UnityEngine.CanvasGroup,bool>("ignoreParentGroups",
                    (UnityEngine.CanvasGroup container, out bool value) => value = container.ignoreParentGroups,
                    (UnityEngine.CanvasGroup container, in bool value) => container.ignoreParentGroups = value)
            );
        }
    }
}