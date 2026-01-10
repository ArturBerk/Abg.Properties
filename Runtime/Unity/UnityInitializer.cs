using System.Runtime.CompilerServices;
using Abg.Properties;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Scripting;
using Object = UnityEngine.Object;

[assembly: AlwaysLinkAssembly]
[assembly:InternalsVisibleTo("Abg.Bindings.Editor")]
[assembly:ExposePropertiesFromType(typeof(Vector2))]
[assembly:ExposePropertiesFromType(typeof(Vector3))]
[assembly:ExposePropertiesFromType(typeof(Vector4))]
[assembly:ExposePropertiesFromType(typeof(Vector2Int))]
[assembly:ExposePropertiesFromType(typeof(Vector3Int))]

[assembly:PropertiesExposedForType(typeof(Object))]
[assembly:PropertiesExposedForType(typeof(GameObject))]
[assembly:PropertiesExposedForType(typeof(MonoBehaviour))]
[assembly:PropertiesExposedForType(typeof(Component))]
[assembly:PropertiesExposedForType(typeof(Behaviour))]
[assembly:PropertiesExposedForType(typeof(Transform))]

namespace Abg.Properties
{
    [Preserve]
    public static class UnityInitializer
    {
        [Preserve]
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            UnityEngine_ObjectBag.ExposeStandardProperties();
            UnityEngine_GameObjectProperties.ExposeStandardProperties();
            UnityEngine_MonoBehaviourBag.ExposeStandardProperties();
            UnityEngine_ComponentBag.ExposeStandardProperties();
            UnityEngine_BehaviourBag.ExposeStandardProperties();
            // UnityEngine_TransformBag.ExposeStandardProperties();
        }
    }
}