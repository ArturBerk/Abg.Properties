using UnityEngine.UIElements;

namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_ButtonBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Button>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.Button>()
            );
        }
    }
}