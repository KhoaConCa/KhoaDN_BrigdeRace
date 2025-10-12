using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        private IMoveInput _input;
        private IMovable _motor;

        private Vector2 _velocity;

        private void Awake()
        {
            _input = GetComponent<IMoveInput>() ?? GetComponentInChildren<IMoveInput>();
            _motor = GetComponent<IMovable>() ?? GetComponentInChildren<IMovable>();

            if (cam == null) cam = Camera.main;
        }

        private void FixedUpdate()
        {
            if (_input == null || _motor == null) return;

            if (!_input.IsActive())
            {
                _motor.StopXZ(true);
            }

            _velocity = _input.Read();

            _motor.Move(_velocity, cam, Time.fixedDeltaTime);
        }
    }
}
