using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace.Benchmark
{
    public class BenchMarkTest : MonoBehaviour
    {
        private CachedMonoBehaviour _cached;
        
        private void Awake()
        {
            _cached = GetComponent<CachedMonoBehaviour>();
        }

        public void PerformBenchMarkTest()
        {
            var t1 = transform.position;
            transform.position = t1 + Vector3.one * 0.001f;
            
            var t2 = _cached.CWorldPosition;
            _cached.CWorldPosition = t2 + Vector3.one * 0.001f;
        }
    }
}
