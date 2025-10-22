using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class ColorSpawnTrigger : MonoBehaviour
    {
        [SerializeField] private MapGenerator targetMap;
        [SerializeField] private int amount = 20;      // ví dụ
        [SerializeField] private float delayBetween = 0f;

        private readonly HashSet<int> _entered = new();

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            // Ưu tiên lấy Character thông qua Rigidbody để tránh dính child collider
            var character = other.attachedRigidbody
                ? other.attachedRigidbody.GetComponent<Character>()
                : other.GetComponentInParent<Character>();

            if (!character || !targetMap) return;

            int id = character.GetInstanceID();
            if (_entered.Contains(id)) return;
            _entered.Add(id);

            targetMap.SpawnRandom(character.CharacterColor, amount, delayBetween);

            // chỉ chạy 1 lần cho stage fill; sau đó dùng respawn của Brick
            GetComponent<Collider>().enabled = false;
            enabled = false;
        }
    }
}