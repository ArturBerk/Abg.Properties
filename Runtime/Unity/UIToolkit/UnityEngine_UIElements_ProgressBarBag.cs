#if UNITY_2021_1_OR_NEWER
using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_ProgressBarBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<ProgressBar>.Instance.AddProperties(
                new SelfProperty<UnityEngine.UIElements.ProgressBar>()
            );
        }
    }
}
#endif