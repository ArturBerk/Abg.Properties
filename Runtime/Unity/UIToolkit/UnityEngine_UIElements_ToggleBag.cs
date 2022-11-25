using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_ToggleBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Toggle>.Instance.AddProperties(
                new SelfProperty<UnityEngine.UIElements.Toggle>()
            );
        }
    }
}