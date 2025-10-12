using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public interface IMoveInput
    {
        public Vector2 Read();

        public bool IsActive();
    }
}
