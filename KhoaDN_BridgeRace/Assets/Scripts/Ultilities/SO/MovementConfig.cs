using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [CreateAssetMenu(menuName = "BridgeRace/Movement Config", fileName = "MovementConfig")]
    public class MovementConfig : ScriptableObject
    {
        [Header("Motor")]
        public float moveSpeed = 5f;
        public float accel = 20f;

        [Header("Input shaping (drag)")]
        public float pixelsPerFullSpeed = 180f;
        public float deadZonePixels = 6f;
        public float smooth = 0.25f;

        [Header("Facing")]
        public float rotateLerp = 0.2f;
        public float minFaceSpeedSqr = 0.05f;
    }
}
