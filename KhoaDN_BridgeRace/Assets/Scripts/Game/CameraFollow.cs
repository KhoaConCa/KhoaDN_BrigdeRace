using UnityEngine;

namespace BridgeRace
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Offset")]
        public Vector3 offset = new Vector3(0f, 12f, -15f);

        [Header("Rotation (tilt)")]
        [Range(-89f, 89f)]
        public float pitch = 30f;

        public bool followYaw = true;
        public float yawOffset = 0f;

        [Header("Smoothing")]
        [Tooltip("Position smoothing time (seconds). Small value -> snappier.")]
        public float positionSmoothTime = 0.12f;

        [Tooltip("Rotation smoothing speed (bigger -> faster).")]
        public float rotationSmoothSpeed = 8f;

        private Vector3 _velocity = Vector3.zero;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = ComputeDesiredPosition();
            Vector3 newPos = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, Mathf.Max(0.0001f, positionSmoothTime));
            transform.position = newPos;

            float desiredYaw = followYaw ? (target.eulerAngles.y + yawOffset) : yawOffset;
            Quaternion desiredRot = Quaternion.Euler(pitch, desiredYaw, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Mathf.Clamp01(Time.deltaTime * rotationSmoothSpeed));
        }

        private Vector3 ComputeDesiredPosition()
        {
            if (followYaw && target != null)
            {
                Quaternion yRot = Quaternion.Euler(0f, target.eulerAngles.y + yawOffset, 0f);
                return target.position + (yRot * offset);
            }

            return target.position + offset;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (target == null) return;
            Gizmos.color = Color.cyan;
            Vector3 desired = (followYaw && target != null) ? Quaternion.Euler(0f, target.eulerAngles.y + yawOffset, 0f) * offset + target.position
                                                           : target.position + offset;
            Gizmos.DrawLine(target.position, desired);
            Gizmos.DrawWireSphere(desired, 0.15f);

            float desiredYaw = followYaw && target != null ? (target.eulerAngles.y + yawOffset) : yawOffset;
            Quaternion desiredRot = Quaternion.Euler(pitch, desiredYaw, 0f);
            Vector3 fwd = desiredRot * Vector3.forward;
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(desired, fwd * 1.0f);
        }
#endif
    }
}