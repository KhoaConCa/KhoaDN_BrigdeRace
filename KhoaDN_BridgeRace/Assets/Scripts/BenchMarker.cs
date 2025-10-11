using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace BridgeRace.Benchmark
{
    public class BenchMarker : MonoBehaviour
    {
        [Range(0f, 1f), SerializeField] private float iterations;

        private BenchMarkTest _benchMarkTest;

        private void Awake()
        {
            _benchMarkTest = GetComponent<BenchMarkTest>();
        }

        public void RunTest()
        {
            var sw = new Stopwatch();
            sw.Start();

            for (var i = 0; i < iterations; i++)
            {
                _benchMarkTest.PerformBenchMarkTest();
            }
            
            sw.Stop();
            
            UnityEngine.Debug.Log(sw.Elapsed + " ms");
        }
    }
}
