using System.Runtime.CompilerServices;
using Abg.Properties;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Scripting;
using Object = UnityEngine.Object;

[assembly:InternalsVisibleTo("Abg.Bindings.Editor")]
[assembly:ExposePropertiesType(typeof(Vector2))]
[assembly:ExposePropertiesType(typeof(Vector3))]
[assembly:ExposePropertiesType(typeof(Vector4))]
[assembly:ExposePropertiesType(typeof(Vector2Int))]
[assembly:ExposePropertiesType(typeof(Vector3Int))]

[assembly:StandardPropertiesExposed(typeof(Object))]
[assembly:StandardPropertiesExposed(typeof(MonoBehaviour))]
[assembly:StandardPropertiesExposed(typeof(Component))]
[assembly:StandardPropertiesExposed(typeof(Behaviour))]
[assembly:StandardPropertiesExposed(typeof(Transform))]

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
            UnityEngine_MonoBehaviourBag.ExposeStandardProperties();
            UnityEngine_ComponentBag.ExposeStandardProperties();
            UnityEngine_BehaviourBag.ExposeStandardProperties();
            UnityEngine_TransformBag.ExposeStandardProperties();
        }
    }
}