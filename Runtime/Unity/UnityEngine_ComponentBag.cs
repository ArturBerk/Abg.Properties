using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    internal static class UnityEngine_ComponentBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Component>.Instance.AddProperties(
                new SelfProperty<UnityEngine.Component>(),
                new DelegateProperty<UnityEngine.Component, UnityEngine.Transform>("transform",
                    (UnityEngine.Component container, out UnityEngine.Transform value) => value = container.transform,
                    null
                ), new DelegateProperty<UnityEngine.Component, UnityEngine.GameObject>("gameObject",
                    (UnityEngine.Component container, out UnityEngine.GameObject value) => value = container.gameObject,
                    null
                ), new DelegateProperty<UnityEngine.Component, System.String>("tag",
                    (UnityEngine.Component container, out System.String value) => value = container.tag,
                    (UnityEngine.Component container, in System.String value) => container.tag = value
                )
            );
        }
    }
}