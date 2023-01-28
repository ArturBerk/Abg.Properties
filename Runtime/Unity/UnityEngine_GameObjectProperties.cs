namespace Abg.Properties
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_GameObjectProperties
    {
        public static void ExposeStandardProperties()
        {
            var propertyBag = Abg.Properties.PropertyBags<UnityEngine.GameObject>.Instance;
            propertyBag.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.GameObject>(),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,UnityEngine.Transform>("transform",
                    (UnityEngine.GameObject container, out UnityEngine.Transform value) => value = container.transform,
                    null),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,int>("layer",
                    (UnityEngine.GameObject container, out int value) => value = container.layer,
                    (UnityEngine.GameObject container, in int value) => container.layer = value),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,bool>("active",
                    (UnityEngine.GameObject container, out bool value) => value = container.activeSelf,
                    (UnityEngine.GameObject container, in bool value) => container.SetActive(value)),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,bool>("activeInHierarchy",
                    (UnityEngine.GameObject container, out bool value) => value = container.activeInHierarchy,
                    null),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,bool>("isStatic",
                    (UnityEngine.GameObject container, out bool value) => value = container.isStatic,
                    (UnityEngine.GameObject container, in bool value) => container.isStatic = value),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,string>("tag",
                    (UnityEngine.GameObject container, out string value) => value = container.tag,
                    (UnityEngine.GameObject container, in string value) => container.tag = value),
                new Abg.Properties.DelegateProperty<UnityEngine.GameObject,UnityEngine.SceneManagement.Scene>("scene",
                    (UnityEngine.GameObject container, out UnityEngine.SceneManagement.Scene value) => value = container.scene,
                    null)
            );
        }
    }
}