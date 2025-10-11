using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    /// <summary>
    /// Defines a prewarm entry for a prefab: how many instances to create
    /// and an optional custom container to hold those instances.
    /// </summary>
    [System.Serializable]
    public class PoolPrewarmEntry
    {
        public GameObject prefab;
        [Min(0)] public int count = 0;
        [Tooltip("Blank: PoolManager auto create child container base on prefab")]
        public Transform customContainer;
    }

    /// <summary>
    /// Object pooling manager keyed by prefab.
    /// Creates and reuses instances to minimize Instantiate/Destroy overhead.
    /// </summary>
    public class PoolManager : Singleton<PoolManager>
    {
        [Header("Prewarm")]
        [SerializeField] private List<PoolPrewarmEntry> prewarmEntries = new();

        private readonly Dictionary<int, Stack<GameObject>> _pools = new();
        private readonly Dictionary<int, GameObject> _prefabLookup = new();
        private readonly Dictionary<int, Transform> _containers = new();

        private Transform _rootContainer;

        protected override void Awake()
        {
            // Handles duplicate singletons and DontDestroyOnLoad in base.
            base.Awake();

            EnsureRootContainer();

            for (int i = 0; i < prewarmEntries.Count; i++)
            {
                var e = prewarmEntries[i];

                if (e.prefab == null || e.count <= 0) continue;

                Prewarm(e.prefab, e.count, e.customContainer);
            }
        }

        /// <summary>
        /// Pre-creates a number of inactive pooled instances for the given prefab.
        /// </summary>
        /// <param name="prefab">The prefab to prewarm.</param>
        /// <param name="count">The number of instances to create.</param>
        /// <param name="customContainer">
        /// Optional parent container for the pooled instances; if null, a container under the pool root will be created.
        /// </param>
        public void Prewarm(GameObject prefab, int count, Transform customContainer = null)
        {
            if (prefab == null || count <= 0) return;

            int id = prefab.GetInstanceID();
            RegisterPrefabIfNeeded(prefab, customContainer);

            var stack = _pools[id];

            for (int i = 0; i < count; i++)
            {
                var go = CreateNewInstance(prefab, id, _containers[id]);
                go.SetActive(false);

                var po = go.GetComponent<PooledObject>();
                po.IsPooled = true;
                stack.Push(go);
            }
        }

        /// <summary>
        /// Spawns (retrieves or creates) an instance of the given prefab.
        /// </summary>
        /// <param name="prefab">The prefab to spawn.</param>
        /// <param name="position">The world position to place the instance at.</param>
        /// <param name="rotation">The world rotation to assign to the instance.</param>
        /// <param name="parent">
        /// Optional parent transform. If null, the prefab's pool container is used.
        /// </param>
        /// <returns>
        /// The spawned <see cref="GameObject"/> instance, or <c>null</c> if <paramref name="prefab"/> is null.
        /// </returns>
        /// <remarks>
        /// If the pool contains an inactive instance, it will be reused; otherwise a new instance is instantiated.
        /// </remarks>
        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null) return null;

            int id = prefab.GetInstanceID();
            RegisterPrefabIfNeeded(prefab, parent);

            GameObject go;
            var stack = _pools[id];

            if (stack.Count > 0)
            {
                go = stack.Pop();
            }
            else
            {
                go = CreateNewInstance(prefab, id, _containers[id]);
            }

            var po = go.GetComponent<PooledObject>();
            po.IsPooled = false;

            var targetParent = parent != null ? parent : _containers[id];
            po.CTransform.SetParent(targetParent, worldPositionStays: false);
            po.CTransform.SetPositionAndRotation(position, rotation);

            go.SetActive(true);

            po.Poolable?.OnSpawned();

            return go;
        }

        /// <summary>
        /// Spawns (retrieves or creates) an instance of a component prefab and returns the requested component.
        /// </summary>
        /// <typeparam name="T">The component type attached to the prefab root.</typeparam>
        /// <param name="prefab">The component whose <see cref="Component.gameObject"/> acts as the prefab.</param>
        /// <param name="position">World position for the spawned instance.</param>
        /// <param name="rotation">World rotation for the spawned instance.</param>
        /// <param name="parent">Optional parent transform; if null, uses the pool container.</param>
        /// <returns>
        /// The spawned component of type <typeparamref name="T"/>, or <c>null</c> if spawn failed.
        /// </returns>
        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            var go = Spawn(prefab.gameObject, position, rotation, parent);
            return go ? go.GetComponent<T>() : null;
        }

        /// <summary>
        /// Returns an instance back to its pool (optionally after a delay).
        /// </summary>
        /// <param name="instance">The instance to return.</param>
        /// <param name="delay">
        /// Delay in seconds before despawning. If &gt; 0, a coroutine is started; otherwise the despawn happens immediately.
        /// </param>
        /// <remarks>
        /// On despawn, the instance is deactivated, reparented to its pool container, marked as pooled,
        /// and <see cref="IPoolable.OnDespawned"/> is invoked if present.
        /// </remarks>
        public void Despawn(GameObject instance, float delay = 0f)
        {
            if (instance == null) return;

            if (delay > 0f)
            {
                StartCoroutine(DespawnDelayRoutine(instance, delay));
            }
            else
            {
                InternalDespawn(instance);
            }
        }

        /// <summary>
        /// Destroys all inactive pooled instances associated with a prefab, freeing memory.
        /// </summary>
        /// <param name="prefab">The prefab whose pool to clear.</param>
        /// <remarks>
        /// Active (spawned) instances are not affected. In the Unity Editor, when not in Play Mode,
        /// <c>DestroyImmediate</c> is used to remove objects instantly.
        /// </remarks>
        public void ClearPool(GameObject prefab)
        {
            if (prefab == null) return;

            int id = prefab.GetInstanceID();

            if (_pools.TryGetValue(id, out var stack))
            {
                while (stack.Count > 0)
                {
                    var go = stack.Pop();
#if UNITY_EDITOR
                    if (!Application.isPlaying) GameObject.DestroyImmediate(go);
                    else GameObject.Destroy(go);
#else
                    GameObject.Destroy(go);
#endif
                }
            }
        }

        /// <summary>
        /// Gets the current number of inactive (available) instances for the given prefab.
        /// </summary>
        /// <param name="prefab">The prefab whose available count to query.</param>
        /// <returns>The number of inactive pooled instances; returns 0 if the prefab is null or unregistered.</returns>
        public int GetAvailableCount(GameObject prefab)
        {
            if (prefab == null) return 0;

            int id = prefab.GetInstanceID();
            return _pools.TryGetValue(id, out var stack) ? stack.Count : 0;
        }

        /// <summary>
        /// Ensures the pool of a prefab has at least the specified number of inactive instances.
        /// </summary>
        /// <param name="prefab">The prefab to ensure capacity for.</param>
        /// <param name="min">The minimum number of inactive instances desired.</param>
        /// <remarks>
        /// If the current available count is lower than <paramref name="min"/>,
        /// additional instances are prewarmed to reach the target.
        /// </remarks>
        public void EnsureMinAvailable(GameObject prefab, int min)
        {
            if (prefab == null || min <= 0) return;

            int id = prefab.GetInstanceID();
            RegisterPrefabIfNeeded(prefab, null);
            int now = GetAvailableCount(prefab);

            if (now < min) Prewarm(prefab, min - now, _containers[id]);
        }

        // --- Internal ---

        /// <summary>
        /// Creates the hidden root container for all pools and marks it as <see cref="Object.DontDestroyOnLoad(Object)"/>.
        /// </summary>
        private void EnsureRootContainer()
        {
            if (_rootContainer != null) return;

            var rootGo = GameObject.Find("__POOL__ROOT__");

            if (rootGo == null)
            {
                rootGo = new GameObject("__POOL__ROOT__");
            }

            _rootContainer = rootGo.transform;
            DontDestroyOnLoad(rootGo);
        }

        /// <summary>
        /// Registers a prefab in the pool dictionaries if it hasn't been seen before,
        /// creating its pool stack, prefab lookup, and container transform as needed.
        /// </summary>
        /// <param name="prefab">The prefab to register.</param>
        /// <param name="customContainer">Optional container to use for this prefab's pool.</param>
        private void RegisterPrefabIfNeeded(GameObject prefab, Transform customContainer)
        {
            int id = prefab.GetInstanceID();

            if (!_pools.ContainsKey(id))
                _pools.Add(id, new Stack<GameObject>(16));

            if (!_prefabLookup.ContainsKey(id))
                _prefabLookup.Add(id, prefab);

            if (!_containers.ContainsKey(id))
            {
                Transform container;

                if (customContainer != null)
                {
                    container = customContainer;
                }
                else
                {
                    var go = new GameObject($"__POOL__{prefab.name}");
                    go.transform.SetParent(_rootContainer, false);
                    container = go.transform;
                }

                _containers.Add(id, container);
            }
        }

        /// <summary>
        /// Instantiates a new instance of the prefab under the given parent and attaches a <see cref="PooledObject"/> if missing.
        /// </summary>
        /// <param name="prefab">The prefab to instantiate.</param>
        /// <param name="prefabId">The cached <see cref="Object.GetInstanceID"/> of the prefab.</param>
        /// <param name="parent">The parent transform for the new instance.</param>
        /// <returns>The newly created instance.</returns>
        private GameObject CreateNewInstance(GameObject prefab, int prefabId, Transform parent)
        {
            var go = Instantiate(prefab, parent);
            go.name = $"{prefab.name}_Pooled";

            var po = go.GetComponent<BridgeRace.PooledObject>();
            if (po == null) po = go.AddComponent<BridgeRace.PooledObject>();

            po.PrefabId = prefabId;
            po.IsPooled = false;

            return go;
        }

        /// <summary>
        /// Coroutine that delays despawn of an instance by a number of seconds.
        /// </summary>
        /// <param name="instance">The instance to despawn.</param>
        /// <param name="delay">Delay in seconds.</param>
        private IEnumerator DespawnDelayRoutine(GameObject instance, float delay)
        {
            yield return new WaitForSeconds(delay);
            InternalDespawn(instance);
        }

        /// <summary>
        /// Internal implementation of returning an instance to the pool.
        /// </summary>
        /// <param name="instance">The instance to return.</param>
        private void InternalDespawn(GameObject instance)
        {
            var po = instance.GetComponent<PooledObject>();

            if (po == null)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying) GameObject.DestroyImmediate(instance);
                else GameObject.Destroy(instance);
#else
                GameObject.Destroy(instance);
#endif
                return;
            }

            int id = po.PrefabId;

            po.Poolable?.OnDespawned();

            instance.SetActive(false);
            po.IsPooled = true;

            if (_containers.TryGetValue(id, out var container))
                po.CTransform.SetParent(container, worldPositionStays: false);

            if (_pools.TryGetValue(id, out var stack))
                stack.Push(instance);
            else
            {
                _pools[id] = new Stack<GameObject>();
                _pools[id].Push(instance);
            }
        }
    }
}