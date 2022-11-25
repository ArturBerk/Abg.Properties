using UnityEngine;

namespace Abg.Properties
{
    internal static class UnityEngine_BehaviourBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Behaviour>.Instance.AddProperties(
                new SelfProperty<UnityEngine.Behaviour>(),
                new DelegateProperty<UnityEngine.Behaviour, System.Boolean>("enabled",
                    (UnityEngine.Behaviour container, out System.Boolean value) => value = container.enabled,
                    (UnityEngine.Behaviour container, in System.Boolean value) => container.enabled = value),
                new DelegateProperty<UnityEngine.Behaviour, System.Boolean>("isActiveAndEnabled",
                    (UnityEngine.Behaviour container, out System.Boolean value) => value = container.isActiveAndEnabled,
                    null)
            );
        }
    }
}