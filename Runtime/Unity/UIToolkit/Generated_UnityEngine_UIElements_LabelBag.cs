using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UIElements_LabelBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Label>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.Label>()
            );
        }
    }
}