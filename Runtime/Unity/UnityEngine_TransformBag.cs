using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    internal static class UnityEngine_TransformBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Transform>.Instance.AddProperties(
                new SelfProperty<UnityEngine.Transform>(),
                new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("position",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.position,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.position = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("position.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.position.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("position.magnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.position.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("position.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.position.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("position.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.position.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.position;
                        v0.x = value;
                        container.position = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("position.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.position.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.position;
                        v0.y = value;
                        container.position = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("position.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.position.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.position;
                        v0.z = value;
                        container.position = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localPosition",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.localPosition,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.localPosition = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localPosition.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.localPosition.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localPosition.magnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localPosition.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localPosition.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localPosition.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localPosition.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localPosition.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localPosition;
                        v0.x = value;
                        container.localPosition = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localPosition.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localPosition.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localPosition;
                        v0.y = value;
                        container.localPosition = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localPosition.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localPosition.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localPosition;
                        v0.z = value;
                        container.localPosition = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("eulerAngles",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.eulerAngles,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.eulerAngles = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("eulerAngles.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.eulerAngles.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("eulerAngles.magnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.eulerAngles.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("eulerAngles.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.eulerAngles.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("eulerAngles.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.eulerAngles.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.eulerAngles;
                        v0.x = value;
                        container.eulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("eulerAngles.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.eulerAngles.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.eulerAngles;
                        v0.y = value;
                        container.eulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("eulerAngles.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.eulerAngles.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.eulerAngles;
                        v0.z = value;
                        container.eulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localEulerAngles",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.localEulerAngles,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) =>
                        container.localEulerAngles = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localEulerAngles.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.localEulerAngles.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localEulerAngles.magnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localEulerAngles.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localEulerAngles.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localEulerAngles.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localEulerAngles.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localEulerAngles.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localEulerAngles;
                        v0.x = value;
                        container.localEulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localEulerAngles.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localEulerAngles.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localEulerAngles;
                        v0.y = value;
                        container.localEulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localEulerAngles.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localEulerAngles.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localEulerAngles;
                        v0.z = value;
                        container.localEulerAngles = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("right",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.right,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.right = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("right.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.right.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("right.magnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.right.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("right.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.right.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("right.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.right.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.right;
                        v0.x = value;
                        container.right = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("right.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.right.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.right;
                        v0.y = value;
                        container.right = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("right.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.right.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.right;
                        v0.z = value;
                        container.right = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("up",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.up,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.up = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("up.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.up.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("up.magnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.up.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("up.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.up.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("up.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.up.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.up;
                        v0.x = value;
                        container.up = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("up.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.up.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.up;
                        v0.y = value;
                        container.up = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("up.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.up.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.up;
                        v0.z = value;
                        container.up = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("forward",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.forward,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.forward = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("forward.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.forward.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("forward.magnitude",
                    (UnityEngine.Transform container, out System.Single value) => value = container.forward.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("forward.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.forward.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("forward.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.forward.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.forward;
                        v0.x = value;
                        container.forward = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("forward.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.forward.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.forward;
                        v0.y = value;
                        container.forward = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("forward.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.forward.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.forward;
                        v0.z = value;
                        container.forward = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Quaternion>("rotation",
                    (UnityEngine.Transform container, out UnityEngine.Quaternion value) => value = container.rotation,
                    (UnityEngine.Transform container, in UnityEngine.Quaternion value) => container.rotation = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Quaternion>("localRotation",
                    (UnityEngine.Transform container, out UnityEngine.Quaternion value) =>
                        value = container.localRotation,
                    (UnityEngine.Transform container, in UnityEngine.Quaternion value) =>
                        container.localRotation = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localScale",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.localScale,
                    (UnityEngine.Transform container, in UnityEngine.Vector3 value) => container.localScale = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("localScale.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.localScale.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localScale.magnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localScale.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localScale.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.localScale.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localScale.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localScale.x,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localScale;
                        v0.x = value;
                        container.localScale = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localScale.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localScale.y,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localScale;
                        v0.y = value;
                        container.localScale = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("localScale.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.localScale.z,
                    (UnityEngine.Transform container, in System.Single value) =>

                    {
                        var v0 = container.localScale;
                        v0.z = value;
                        container.localScale = v0;
                    }
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Transform>("parent",
                    (UnityEngine.Transform container, out UnityEngine.Transform value) => value = container.parent,
                    (UnityEngine.Transform container, in UnityEngine.Transform value) => container.parent = value
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Matrix4x4>("worldToLocalMatrix",
                    (UnityEngine.Transform container, out UnityEngine.Matrix4x4 value) =>
                        value = container.worldToLocalMatrix,
                    null
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Matrix4x4>("localToWorldMatrix",
                    (UnityEngine.Transform container, out UnityEngine.Matrix4x4 value) =>
                        value = container.localToWorldMatrix,
                    null
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Transform>("root",
                    (UnityEngine.Transform container, out UnityEngine.Transform value) => value = container.root,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Int32>("childCount",
                    (UnityEngine.Transform container, out System.Int32 value) => value = container.childCount,
                    null
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("lossyScale",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) => value = container.lossyScale,
                    null
                ), new DelegateProperty<UnityEngine.Transform, UnityEngine.Vector3>("lossyScale.normalized",
                    (UnityEngine.Transform container, out UnityEngine.Vector3 value) =>
                        value = container.lossyScale.normalized,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("lossyScale.magnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.lossyScale.magnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("lossyScale.sqrMagnitude",
                    (UnityEngine.Transform container, out System.Single value) =>
                        value = container.lossyScale.sqrMagnitude,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("lossyScale.x",
                    (UnityEngine.Transform container, out System.Single value) => value = container.lossyScale.x,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("lossyScale.y",
                    (UnityEngine.Transform container, out System.Single value) => value = container.lossyScale.y,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Single>("lossyScale.z",
                    (UnityEngine.Transform container, out System.Single value) => value = container.lossyScale.z,
                    null
                ), new DelegateProperty<UnityEngine.Transform, System.Boolean>("hasChanged",
                    (UnityEngine.Transform container, out System.Boolean value) => value = container.hasChanged,
                    (UnityEngine.Transform container, in System.Boolean value) => container.hasChanged = value
                ), new DelegateProperty<UnityEngine.Transform, System.Int32>("hierarchyCapacity",
                    (UnityEngine.Transform container, out System.Int32 value) => value = container.hierarchyCapacity,
                    (UnityEngine.Transform container, in System.Int32 value) => container.hierarchyCapacity = value
                ), new DelegateProperty<UnityEngine.Transform, System.Int32>("hierarchyCount",
                    (UnityEngine.Transform container, out System.Int32 value) => value = container.hierarchyCount,
                    null
                )
            );
        }
    }
}