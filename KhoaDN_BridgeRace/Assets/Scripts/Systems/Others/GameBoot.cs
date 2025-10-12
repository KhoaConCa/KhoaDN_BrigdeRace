using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    /// <summary>
    /// Setup FPS
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameBoot : MonoBehaviour
    {
        [SerializeField] private int targetFPS = 60;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFPS;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus) Application.targetFrameRate = targetFPS;
        }
    }
}
