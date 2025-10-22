using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace BridgeRace
{
    public class Brick : InteractObject
    {
        #region - Fields -

        [SerializeField] private InteractObject replacementPrefab;
        [SerializeField, Min(0f)] private float respawnDelay = 2f;

        [HideInInspector] public Vector3 spawnPos;
        [HideInInspector] public Quaternion spawnRot;
        [HideInInspector] public MapGenerator spawner;

        #endregion

        #region - Methods -

        private void Awake()
        {
            base.Initialize();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Consumed) return;

            var stackSystem = other.GetComponentInParent<BrickStackSystem>();
            if (!stackSystem) return;

            var character = other.GetComponentInParent<Character>();
            if (!character) return;

            EColor myColor = base.ObjectColor;

            if (character.CharacterColor != myColor) return;

            stackSystem.SetBrickComponent(this);
            stackSystem.BrickPosition = gameObject.transform;
            stackSystem.AddBrick(myColor);

            Consumed = true;
            if (col) col.enabled = false;

            spawner?.MarkFree(spawnPos);

            spawner?.RespawnAt(spawnPos, spawnRot, myColor, respawnDelay);
        }

        #endregion
    }
}