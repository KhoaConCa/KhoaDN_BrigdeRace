using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [DisallowMultipleComponent]
    public class PooledObject : CachedMonoBehaviour
    {
        [HideInInspector] public int prefabId;
        [HideInInspector] public bool isPooled;

        private IPoolable _poolable;

        public IPoolable Poolable
        {
            get
            {
                if (_poolable != null) return _poolable;

                TryGetComponent(out _poolable);

                return _poolable;
            }
        }
    }
}
