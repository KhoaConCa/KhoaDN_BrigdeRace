using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace BridgeRace
{
    public class BrickStackSystem : MonoBehaviour
    {
        #region - Fields -

        [Header("References")]
        [SerializeField] private Character character;
        [SerializeField] private Transform stackPlace;
        [SerializeField] private TextMeshPro brickCounterPlayer;

        [Header("Brick number setting")]
        [SerializeField] private int maximumBrickCollected = 100;
        [SerializeField] private int currentBrickCollected;

        [Header("Config Stack Brick")]
        [SerializeField] private float yStep;

        private InteractObject _brick;
        private readonly List<InteractObject> _stack = new();

        public event Action<Character> OnBrickCollected;
        public event Action<Character> OnBrickPlaced;

        #endregion

        #region - Properties -

        public Transform BrickPosition { get; set; }

        public int CurrentBrick => currentBrickCollected;

        public int CurrentCount => _stack.Count;

        #endregion

        #region - Methods -

        public void AddBrick(EColor color, int quantity = 1)
        {
            if (color != character.CharacterColor) return;

            GameManager.Instance.brickOfPlayer += quantity;
            if (maximumBrickCollected <= GameManager.Instance.brickOfPlayer) return;

            _stack.Add(_brick);

            Vector3 destinationPosition = new Vector3(0f, yStep * _stack.Count, 0f);

            Vector3 startLocal = stackPlace.InverseTransformPoint( BrickPosition.position );

            var brickGo = _brick.gameObject;
            brickGo.transform.SetParent(stackPlace);
            brickGo.transform.localPosition = startLocal; //new Vector3(BrickPosition.position.x, BrickPosition.position.y, BrickPosition.position.z);
            brickGo.transform.localRotation = Quaternion.identity;

            brickGo.transform.DOLocalMove(destinationPosition, 0.3f).SetEase(Ease.OutQuint);

            RefreshUI();
            GameManager.Instance.SetScore();

            OnBrickCollected?.Invoke(character);

            _brick = null;
        }

        public void RemoveBrick()
        {
            if (_stack.Count == 0) return;

            int lastIndex = _stack.Count - 1;

            InteractObject brickToRemove = _stack[lastIndex];

            _stack.RemoveAt(lastIndex);

            GameManager.Instance.brickOfPlayer = Mathf.Max(0, GameManager.Instance.brickOfPlayer - 1);

            RefreshUI();
            GameManager.Instance.SetScore();

            /*if (brickToRemove == null)
            {
                Debug.LogWarning("[BrickStackSystem] brickToRemove was null.");
                return;
            }*/

            PoolManager.Instance.Despawn(brickToRemove.gameObject);

            OnBrickPlaced?.Invoke(character);
        }

        private void RefreshUI()
        {
            if (brickCounterPlayer) brickCounterPlayer.text = GameManager.Instance.brickOfPlayer.ToString();
        }

        public void SetBrickComponent(InteractObject brickPrefab)
        {
            _brick = brickPrefab;
        }

        public void ClearAllBricks()
        {
            while (GameManager.Instance.brickOfPlayer > 0)
                RemoveBrick();
        }

        #endregion
    }
}