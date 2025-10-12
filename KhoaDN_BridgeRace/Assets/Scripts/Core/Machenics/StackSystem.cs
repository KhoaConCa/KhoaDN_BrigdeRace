using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BridgeRace
{
    public class StackSystem : MonoBehaviour, IStackable
    {
        [Header("UI")]
        [SerializeField] private TMP_Text blocksCounter;

        [Header("Stack visuals")]
        [SerializeField] private Transform stackRoot;
        [SerializeField] private GameObject brickPrefab;
        [SerializeField] private float yStep = 0.16f;

        [Header("Stack anchor")]
        [SerializeField] private Transform model;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, -0.3f, -0.75f);

        [Header("Color")]
        [SerializeField] private EColor currentColor;

        private readonly List<GameObject> _stack = new();

        public int Count => _stack.Count;

        private void Reset()
        {
            if (!stackRoot) stackRoot = transform;
        }

        private void Start()
        {
            var binder = GetComponentInParent<TeamColorBinder>();
            if (binder) currentColor = binder.Team;

            RefreshUI();
        }

        private void LateUpdate()
        {
            if (!model || !stackRoot) return;
            UpdateAnchor();
        }

        private void UpdateAnchor()
        {
            stackRoot.position = model.TransformPoint(localOffset);

            Vector3 flatFwd = Vector3.ProjectOnPlane(model.forward, Vector3.up).normalized;
            if (flatFwd.sqrMagnitude > 1e-4f)
                stackRoot.rotation = Quaternion.LookRotation(flatFwd, Vector3.up);
        }

        public void AddBlock(EColor color,int amount = 1)
        {
            if (color != currentColor || amount <= 0) return;

            for (int i = 0; i < amount; i++)
            {
                var go = PoolManager.Instance.Spawn(brickPrefab, stackRoot.position, Quaternion.identity, stackRoot);

                go.transform.localPosition  = new Vector3(0f, yStep * _stack.Count, 0f);
                go.transform.localRotation  = Quaternion.identity;

                if (go.TryGetComponent<Collider>(out var col)) col.enabled = false;

                _stack.Add(go);
            }

            RefreshUI();
        }

        public bool RemoveBlock()
        {
            if (_stack.Count == 0) return false;

            int lastStack = _stack.Count - 1;
            var brick = _stack[lastStack];
            _stack.RemoveAt(lastStack);
            PoolManager.Instance.Despawn(brick);

            RefreshUI();

            return true;
        }

        public void RefreshUI()
        {
            if (blocksCounter) blocksCounter.text = _stack.Count.ToString();
        }
    }
}
