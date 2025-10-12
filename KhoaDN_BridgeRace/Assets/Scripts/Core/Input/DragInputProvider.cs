using UnityEngine;

namespace BridgeRace
{
    public class DragInputProvider : MonoBehaviour, IMoveInput
    {
        [SerializeField] private MovementConfig config;

        private Controls _controls;
        private bool _pressing;
        private Vector2 _start, _current, _smoothed;

        private void Awake()
        {
            _controls = new Controls();

            _controls.Game.Press.started  += _ =>
            {
                _pressing = true;
                _start = _controls.Game.Position.ReadValue<Vector2>();
                _current = _start;
            };

            _controls.Game.Press.canceled += _ =>
            {
                _pressing = false;
                _smoothed = Vector2.zero;
            };

            _controls.Game.Position.performed += ctx => _current = ctx.ReadValue<Vector2>();
        }

        private void OnEnable()
        {
            _controls.Enable();
            _controls.Game.Enable();
        }

        private void OnDisable()
        {
            _controls.Game.Disable();
            _controls.Disable();
        }

        public Vector2 Read()
        {
            if (!_pressing) return Vector2.zero;

            var raw = _current - _start;
            if (raw.magnitude < config.deadZonePixels) raw = Vector2.zero;

            _smoothed = Vector2.Lerp(_smoothed, raw, config.smooth);

            var v = _smoothed / Mathf.Max(1f, config.pixelsPerFullSpeed);
            return Vector2.ClampMagnitude(v, 1f);
        }

        public bool IsActive() => _pressing;
    }
}