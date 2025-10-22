using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public interface IMovable
    {
        public void Movement(Vector3 direction, float speed);
        public void Stop();
    }
}
