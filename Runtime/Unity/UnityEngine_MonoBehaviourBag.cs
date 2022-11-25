using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_MonoBehaviourBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<MonoBehaviour>.Instance.AddProperties(
                new SelfProperty<UnityEngine.MonoBehaviour>(),
                new DelegateProperty<UnityEngine.MonoBehaviour, System.Boolean>("useGUILayout",
                    (UnityEngine.MonoBehaviour container, out System.Boolean value) => value = container.useGUILayout,
                    (UnityEngine.MonoBehaviour container, in System.Boolean value) => container.useGUILayout = value)
            );
        }
    }
}