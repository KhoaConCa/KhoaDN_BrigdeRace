using UnityEngine;

namespace BridgeRace
{
    public class Bridge : InteractObject
    {
        [SerializeField] private Collider boundary;

        private void OnTriggerEnter(Collider other)
        {
            var stackSystem = other.GetComponentInParent<BrickStackSystem>();
            if (!stackSystem) return;

            var character = other.GetComponentInParent<Character>();
            if (!character) return;

            if (GameManager.Instance.brickOfPlayer == 0) return;

            base.ObjectColor = character.CharacterColor;
            stackSystem.RemoveBrick();

            SetColorAndApply(character.CharacterColor);

            boundary.enabled = false;
            col.enabled = false;
        }
    }
}