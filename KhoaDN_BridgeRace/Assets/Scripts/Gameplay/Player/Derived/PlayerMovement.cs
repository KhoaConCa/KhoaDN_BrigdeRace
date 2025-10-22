using UnityEngine;

namespace BridgeRace
{
    public class PlayerMovement : CharacterMotor
    {
        [SerializeField] private CapsuleCollider playerCollider;
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float castDistance;
        [SerializeField] private float startOffset;

        private Vector3 _direction;
        private RaycastHit _groundHit;
        private bool _grounded;
        private bool _isMoving;

        private static readonly RaycastHit[] Hits = new RaycastHit[1];

        private void Update()
        {
            _direction = new Vector3(fixedJoystick.Horizontal, 0, fixedJoystick.Vertical);

            _isMoving = _direction.sqrMagnitude > 1e-4f;
        }

        private void FixedUpdate()
        {
            _grounded = CheckGround();

            if (!_isMoving || !_grounded)
            {
                base.Stop();
                return;
            }

            base.Movement(_direction, config.speed);
        }

        private bool CheckGround()
        {
            if (!playerCollider) return false;

            Vector3 center = transform.TransformPoint(playerCollider.center);
            float radius = playerCollider.radius;
            float half = Mathf.Max(0, playerCollider.height * 0.5f - radius);

            Vector3 p1 = center + Vector3.up * (half + startOffset);
            Vector3 p2 = center - Vector3.up * (half - startOffset);

            int count = Physics.CapsuleCastNonAlloc(
                p1,
                p2,
                radius,
                Vector3.down,
                Hits,
                castDistance,
                groundMask,
                QueryTriggerInteraction.Ignore
            );

            if (count > 0)
            {
                _groundHit = Hits[0];
                return true;
            }

            return false;
        }

        /*private void OnDrawGizmosSelected()
        {
            if (!playerCollider) return;

            Gizmos.color = Color.green;

            Vector3 centerWS = transform.TransformPoint(playerCollider.center);
            float half = Mathf.Max(0, playerCollider.height * 0.5f - playerCollider.radius);
            float r = playerCollider.radius;

            Vector3 p1Start = centerWS + Vector3.up * (half + 0.1f);
            Vector3 p2Start = centerWS - Vector3.up * (half - 0.1f);
            Vector3 offset  = Vector3.down * castDistance;
            Vector3 p1End   = p1Start + offset;
            Vector3 p2End   = p2Start + offset;

            DrawCapsuleApprox(p1Start, p2Start, r, Color.green);
            DrawCapsuleApprox(p1End,   p2End,   r, new Color(1f, 0f, 0f, 0.6f));

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(p1Start, p1End);
            Gizmos.DrawLine(p2Start, p2End);

            if (_grounded)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(_groundHit.point, 0.05f);
                Gizmos.DrawRay(_groundHit.point, _groundHit.normal * 0.3f);
            }
        }

        private void DrawCapsuleApprox(Vector3 p1, Vector3 p2, float radius, Color color)
        {
            Gizmos.color = color;
            Gizmos.DrawWireSphere(p1, radius);
            Gizmos.DrawWireSphere(p2, radius);

            Vector3 up = (p1 - p2).normalized;
            Vector3 right = Vector3.Cross(up, Vector3.forward);
            if (right.sqrMagnitude < 0.001f) right = Vector3.Cross(up, Vector3.right);
            right.Normalize();
            Vector3 forward = Vector3.Cross(right, up);

            Gizmos.DrawLine(p1 + right * radius,  p2 + right * radius);
            Gizmos.DrawLine(p1 - right * radius,  p2 - right * radius);
            Gizmos.DrawLine(p1 + forward * radius,p2 + forward * radius);
            Gizmos.DrawLine(p1 - forward * radius,p2 - forward * radius);
        }*/
    }
}