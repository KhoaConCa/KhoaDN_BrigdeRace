using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [RequireComponent(typeof(Collider))]
    public class BrickPickup : MonoBehaviour, IPoolable
    {
        [SerializeField] private int amount = 1;

        private Collider _col;
        private bool _consumed;

        private void Awake()
        {
            _col = GetComponent<Collider>();
            if (_col)
                _col.isTrigger = true;
        }

        public void OnSpawned()
        {
            _consumed = false;
            if (_col)
            {
                _col.enabled = true;
                _col.isTrigger = true;
            }
        }

        public void OnDespawned() { }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed) return;

            var stack = other.GetComponentInParent<IStackable>();
            if (stack == null) return;

            var characterColor = other.GetComponentInParent<TeamColorBinder>();
            if (!characterColor) return;

            EColor myColor;
            if (TryGetComponent<TeamColorBinder>(out var selfBinder))
                myColor = selfBinder.Team;
            else
                myColor = characterColor.Team;

            if (characterColor.Team != myColor) return;

            stack.AddBlock(myColor, amount);

            _consumed = true;
            if (_col) _col.enabled = false;
            PoolManager.Instance.Despawn(gameObject);
        }
    }
}
