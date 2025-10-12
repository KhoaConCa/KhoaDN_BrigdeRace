using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [RequireComponent(typeof(Rigidbody))]
    public class CharacterMovement : MonoBehaviour, IMovable
    {
        [SerializeField] private MovementConfig config;
        [SerializeField] private Transform visualRoot;

        private Rigidbody _rb;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void Move(Vector2 input, Camera camera, float dt)
        {
            if (camera == null) return;

            Vector3 right   = Vector3.ProjectOnPlane(camera.transform.right, Vector3.up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized;

            Vector3 direction = right * input.x + forward * input.y;
            if (direction.sqrMagnitude > 1e-4f) direction.Normalize();

            Vector3 currentVelocity = _rb.velocity;
            Vector3 xz              = new Vector3(currentVelocity.x, 0, currentVelocity.z);
            Vector3 target          = direction * config.moveSpeed;

            xz = Vector3.MoveTowards(xz, target, config.accel * dt);
            _rb.velocity = new Vector3(xz.x, currentVelocity.y, xz.z);

            RotateXZ(xz);
        }

        public void StopXZ(bool instant)
        {
            if (instant)
            {
                _rb.velocity = new Vector3(0f, _rb.velocity.y, 0f);
            }
            else
            {
                var cur = _rb.velocity;
                var xz         = new Vector3(cur.x, 0f, cur.z);
                xz = Vector3.MoveTowards(xz, Vector3.zero, config.accel * Time.fixedDeltaTime);
                _rb.velocity = new Vector3(xz.x, cur.y, xz.z);
            }
        }

        public void RotateXZ(Vector3 velocity)
        {
            if (!visualRoot) return;
            if (velocity.sqrMagnitude < config.minFaceSpeedSqr) return;

            var look = Quaternion.LookRotation(velocity.normalized, Vector3.up);
            visualRoot.rotation = Quaternion.Lerp(visualRoot.rotation, look, config.rotateLerp);
        }
    }
}
