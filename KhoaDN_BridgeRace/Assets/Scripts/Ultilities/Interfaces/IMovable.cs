using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public interface IMovable
    {
        public void Move(Vector2 input, Camera camera, float dt);

        public void StopXZ(bool instant);

        public void RotateXZ(Vector3 velocity);
    }
}
