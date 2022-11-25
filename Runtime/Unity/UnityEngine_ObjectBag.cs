using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_ObjectBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Object>.Instance.AddProperties(
                new SelfProperty<UnityEngine.Object>(), new DelegateProperty<UnityEngine.Object, System.String>("name",
                    (UnityEngine.Object container, out System.String value) => value = container.name,
                    (UnityEngine.Object container, in System.String value) => container.name = value),
                new DelegateProperty<UnityEngine.Object, UnityEngine.HideFlags>("hideFlags",
                    (UnityEngine.Object container, out UnityEngine.HideFlags value) => value = container.hideFlags,
                    (UnityEngine.Object container, in UnityEngine.HideFlags value) => container.hideFlags = value)
            );
        }
    }
}