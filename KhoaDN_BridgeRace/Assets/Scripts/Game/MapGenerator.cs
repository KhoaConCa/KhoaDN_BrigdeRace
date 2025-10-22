using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BridgeRace
{
    public class MapGenerator : MonoBehaviour
    {
        #region - Fields -

        [Header("Auto collect positions")]
        [SerializeField] private Transform brickRoot;
        [SerializeField] private Transform[] brickPositions;

        [Header("Prefab & parent")]
        [SerializeField] private InteractObject brickPrefab;
        [SerializeField] private Transform brickParent;

        [Header("Options")]
        [SerializeField] private bool sortColumnsByName = true;
        [SerializeField] private bool sortPositionsByName;

        private PoolManager _poolManager;
        private static readonly EColor[] Colors = (EColor[])Enum.GetValues(typeof(EColor));

        private readonly HashSet<Vector3> _freePositions = new();
        private bool _spawning;

        #endregion

        #region - Methods -

        private void Awake()
        {
            Caching();
        }

        /*private void Start()
        {
            var positions = CollectPositions();
            FreePositions.Clear();
            foreach (var t in positions) if (t) FreePositions.Add(t.position);

            SpawnAtPositions(positions);
        }*/

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (brickRoot != null && (brickPositions == null || brickPositions.Length == 0))
            {
                brickPositions = brickRoot
                    .GetComponentsInChildren<Transform>(true)
                    .Where(t => t != brickRoot)
                    .ToArray();
            }
        }
#endif

        private void Caching()
        {
            _poolManager = PoolManager.Instance;
        }

        public void InitFreePositions()
        {
            var positions = CollectPositions();
            _freePositions.Clear();
            foreach (var t in positions) if (t) _freePositions.Add(t.position);
        }

        public void InitAndSpawnAll()
        {
            var positions = CollectPositions();
            _freePositions.Clear();
            foreach (var t in positions) if (t) _freePositions.Add(t.position);
            SpawnAtPositions(positions);
        }

        private Transform[] CollectPositions()
        {
            if (brickPositions is { Length: > 0 })
                return brickPositions;

            if (brickRoot == null)
            {
                Debug.LogWarning("[MapGenerator] No brickPositions assigned and brickRoot is null.");
                return Array.Empty<Transform>();
            }

            var columns = new List<Transform>();
            for (int i = 0; i < brickRoot.childCount; i++)
                columns.Add(brickRoot.GetChild(i));

            if (sortColumnsByName)
                columns.Sort((a, b) => NaturalCompare(a.name, b.name));

            var allPositions = new List<Transform>();

            foreach (var col in columns)
            {
                var children = new List<Transform>();
                for (int i = 0; i < col.childCount; i++)
                    children.Add(col.GetChild(i));

                if (sortPositionsByName)
                    children.Sort((a, b) => NaturalCompare(a.name, b.name));

                allPositions.AddRange(children);
            }

            return allPositions.ToArray();
        }

        private void SpawnAtPositions(Transform[] positions)
        {
            if (positions == null || positions.Length == 0)
            {
                Debug.LogWarning("[MapGenerator] No positions to spawn.");
                return;
            }

            if (brickPrefab == null)
            {
                Debug.LogWarning("[MapGenerator] brickPrefab not assigned.");
                return;
            }

            for (int i = 0; i < positions.Length; i++)
            {
                var posT = positions[i];
                if (!posT) continue;

                var color = GetRandomColor();
                var go = SpawnBrickAt(posT.position, posT.rotation);
                if (go != null)
                    SetupBrick(go, posT.position, posT.rotation, color);
            }
        }

        private GameObject SpawnBrickAt(Vector3 pos, Quaternion rot)
        {
            object spawned = _poolManager?.Spawn(brickPrefab, pos, rot, brickParent);

            if (spawned == null)
                spawned = Instantiate(brickPrefab.gameObject, pos, rot, brickParent);

            return spawned switch
            {
                GameObject go => go,
                Component comp => comp.gameObject,
                _ => null
            };
        }

        private void SetupBrick(GameObject go, Vector3 pos, Quaternion rot, EColor color)
        {
            if (!go) return;

            go.SetActive(true);
            go.transform.SetPositionAndRotation(pos, rot);
            go.transform.SetParent(brickParent, true);

            if (go.TryGetComponent(out InteractObject io))
            {
                io.ObjectColor = color;
                io.Initialize();
            }

            if (go.TryGetComponent(out Brick brick))
            {
                brick.spawnPos = pos;
                brick.spawnRot = rot;
                brick.spawner = this;
            }

            if (go.TryGetComponent(out Collider col))
            {
                col.enabled = true;
                col.isTrigger = true;
            }

            //_freePositions.Remove(pos);
        }

        private static EColor GetRandomColor()
        {
            int index = UnityEngine.Random.Range(0, Colors.Length);
            return Colors[index];
        }

        private static int NaturalCompare(string a, string b)
        {
            int na = ExtractTrailingNumber(a, out bool hasA);
            int nb = ExtractTrailingNumber(b, out bool hasB);

            if (hasA && hasB) return na.CompareTo(nb);
            if (hasA) return -1;
            if (hasB) return 1;
            return string.Compare(a, b, StringComparison.Ordinal);
        }

        private static int ExtractTrailingNumber(string s, out bool found)
        {
            found = false;
            if (string.IsNullOrEmpty(s)) return 0;

            int i = s.Length - 1;
            while (i >= 0 && char.IsDigit(s[i])) i--;
            int start = i + 1;
            if (start >= s.Length) return 0;

            string numStr = s.Substring(start);
            if (int.TryParse(numStr, out int value))
            {
                found = true;
                return value;
            }

            return 0;
        }

        public void RespawnAt(Vector3 pos, Quaternion rot, EColor color, float delay)
        {
            StartCoroutine(RespawnRoutine(pos, rot, color, delay));
        }

        private IEnumerator RespawnRoutine(Vector3 pos, Quaternion rot, EColor color, float delay)
        {
            yield return new WaitForSeconds(delay);

            var go = SpawnBrickAt(pos, rot);
            if (go != null)
                SetupBrick(go, pos, rot, color);
        }

        private bool SpawnRandomWithColor(EColor color)
        {
            int idx = UnityEngine.Random.Range(0, _freePositions.Count);
            var pos = _freePositions.ElementAt(idx);
            _freePositions.Remove(pos);

            var rot = Quaternion.identity;

            var go = SpawnBrickAt(pos, rot);
            if (!go)
            {
                // roll back
                _freePositions.Add(pos);
                return false;
            }

            SetupBrick(go, pos, rot, color);
            return true;
        }

        public void SpawnRandom(EColor color, int amount, float delayBetween = 0f)
        {
            if (_spawning) return;
            StartCoroutine(SpawnRandomRoutine(color, amount, delayBetween));
        }

        private IEnumerator SpawnRandomRoutine(EColor color, int amount, float delayBetween)
        {
            _spawning = true;
            for (int i = 0; i < amount; i++)
            {
                SpawnRandomWithColor(color);
                if (delayBetween > 0f)
                    yield return new WaitForSeconds(delayBetween);
                else
                    yield return null;
            }
            _spawning = false;
        }

        public void MarkFree(Vector3 pos)
        {
            _freePositions.Add(pos);
        }

        public void ResetStage(bool spawnInitial)
        {
            if (brickParent != null)
            {
                for (int i = brickParent.childCount - 1; i >= 0; i--)
                {
                    var child = brickParent.GetChild(i).gameObject;
                    PoolManager.Instance?.Despawn(child);
                    //Destroy(child);
                }
            }

            var positions = CollectPositions();
            _freePositions.Clear();
            foreach (var t in positions) if (t) _freePositions.Add(t.position);

            if (spawnInitial) SpawnAtPositions(positions);
        }

        #endregion
    }
}
