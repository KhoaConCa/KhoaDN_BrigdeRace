using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BridgeRace
{
    public abstract class InteractObject : MonoBehaviour, IInitializable, IPoolable
    {
        #region - Fields -

        [Header("References")]
        [SerializeField] private MonoBehaviour colorHelper;

        [FormerlySerializedAs("brickColor")]
        [Header("Team Color")]
        [SerializeField] protected EColor objectColor;

        [Header("Interact")]
        [SerializeField] protected Collider col;

        protected bool Consumed;
        private IColorable _colorHelper;

        #endregion

        #region - Properties -

        public EColor ObjectColor
        {
            get => objectColor;
            set => objectColor = value;
        }

        #endregion

        #region - IInitializable -

        public virtual void Initialize()
        {
            Ensure();

            CheckAndSetColor();
        }

        #endregion

        #region - IPoolable -

        public virtual void OnSpawned()
        {
            Consumed = false;

            if (!col) return;

            col.enabled = true;
            col.isTrigger = true;
        }

        public virtual void OnDespawned()
        {

        }

        #endregion

        #region - Methods -

        private void CheckAndSetColor()
        {
            if (_colorHelper != null && _colorHelper.TryGetPaletteColor(ObjectColor, out Color color))
            {
                _colorHelper.ColorTeamSet(color);
            }
        }

        private void Ensure()
        {
            if (_colorHelper == null)
            {
                if (colorHelper is IColorable ic) _colorHelper = ic;
                else _colorHelper = GetComponentInChildren<IColorable>(true);
            }

            _colorHelper?.Ensure();

            /*else
            {
                Debug.LogWarning($"Object ({name}) has no IColorable assigned or found in children.");
            }*/
        }

        protected void SetColorAndApply(EColor color)
        {
            ObjectColor = color;
            Ensure();
            CheckAndSetColor();
        }

        #endregion
    }
}