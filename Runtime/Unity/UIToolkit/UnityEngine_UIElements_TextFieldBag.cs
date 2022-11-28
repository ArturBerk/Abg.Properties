using UnityEngine.UIElements;

namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_TextFieldBag
    {
        
        public static void ExposeStandardProperties()
        {
            PropertyBags<TextField>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.TextField>()
            );
        }
    }
}