using UnityEngine;

namespace BridgeRace
{
    public abstract class CharacterMotor : MonoBehaviour, IMovable
    {
        #region - Fields -

        [SerializeField] protected Rigidbody rb;
        [SerializeField] protected FixedJoystick fixedJoystick;
        [SerializeField] protected GameSystemConfig config;

        #endregion

        #region - IMovable -

        public virtual void Movement(Vector3 direction, float speed)
        {
            direction = Vector3.forward * fixedJoystick.Vertical + Vector3.right * fixedJoystick.Horizontal;

            Vector3 inputDir = Vector3.ClampMagnitude(direction, 1f);

            Vector3 velocity = rb.velocity;
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

            Vector3 desiredVelocity = inputDir * speed;

            Vector3 deltaV = desiredVelocity - horizontalVelocity;

            float maxAccelPerFrame = config.acceleration * Time.fixedDeltaTime;
            if (deltaV.magnitude > maxAccelPerFrame)
                deltaV = deltaV.normalized * maxAccelPerFrame;

            rb.AddForce(deltaV, ForceMode.VelocityChange);

            if (direction.sqrMagnitude > 1e-4f)
            {
                Quaternion target = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, config.turnSpeed * Time.fixedDeltaTime));
            }
        }

        public virtual void Stop()
        {
            Vector3 v = rb.velocity;
            Vector3 horiz = new Vector3(v.x, 0f, v.z);
            if (horiz.sqrMagnitude > 1e-4f)
                rb.AddForce(-horiz, ForceMode.VelocityChange);

            rb.angularVelocity = Vector3.zero;
        }

        #endregion
    }
}