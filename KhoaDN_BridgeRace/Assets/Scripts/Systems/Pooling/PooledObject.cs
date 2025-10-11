using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [DisallowMultipleComponent]
    public class PooledObject : CachedMonoBehaviour
    {
        [HideInInspector] public int PrefabId;
        [HideInInspector] public bool IsPooled;

        /// <summary>
        /// Tiện ích: thử lấy IPoolable gắn kèm trên object (cache 1 lần).
        /// </summary>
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

        /// <summary>
        /// Reset nhẹ một vài thứ nếu cần khi lần đầu Awake (không bắt buộc).
        /// </summary>
        protected virtual void Awake()
        {
            // CachedMonoBehaviour đã cache Transform an toàn ở CTransform.
            // Không cần làm gì thêm trừ khi bạn muốn trạng thái mặc định.
        }
    }
}
