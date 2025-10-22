using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public abstract class Character : MonoBehaviour, IInitializable, IResettable, IPausable
    {
        #region - Fields -

        [Header("References")]
        [SerializeField] private MonoBehaviour colorHelper;
        private IColorable _colorHelper;

        [Header("Team Color")]
        [SerializeField] public EColor teamColor;

        private bool _isPaused;

        #endregion

        #region - Properties -

        public EColor CharacterColor
        {
            get => teamColor;
            set => teamColor = value;
        }

        #endregion

        #region - IInitializable -

        public virtual void Initialize()
        {
            Ensure();

            CheckAndSetColor();
        }

        #endregion

        #region - IResettable -

        public virtual void ResetToDefault()
        {
            Ensure();

            if (_isPaused) SetPause(false);

            CheckAndSetColor();
        }

        #endregion

        #region - IPausable -

        public virtual void SetPause(bool isPause)
        {
            Ensure();

            if (_isPaused == isPause) return;
            _isPaused = isPause;
        }

        #endregion

        #region - Methods -

        private void CheckAndSetColor()
        {
            if (_colorHelper != null && _colorHelper.TryGetPaletteColor(CharacterColor, out Color color))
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

            if (_colorHelper != null)
            {
                _colorHelper.Ensure();
            }
            else
            {
                Debug.LogWarning($"Character ({name}) has no IColorable assigned or found in children.");
            }
        }

        #endregion
    }
}