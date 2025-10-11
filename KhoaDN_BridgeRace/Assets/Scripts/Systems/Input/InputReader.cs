using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
#if UNITY_EDITOR
    [DefaultExecutionOrder(-50)]
#endif
    public class InputReader : MonoBehaviour
    {
        private Controls _controls;

        public Vector2 pointerDelta;

    }
}
