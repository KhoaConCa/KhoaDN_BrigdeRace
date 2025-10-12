using UnityEngine;

namespace BridgeRace
{
    public class TeamColorBinder : MonoBehaviour
    {
        [SerializeField] private EColor team;
        [SerializeField] private ColorPalette palette;
        [SerializeField] private Color fallback = Color.white;
        [SerializeField] private ColorApplier applier;

        public EColor Team
        {
            get => team;
            set { team = value; Apply(); }
        }

        public ColorPalette Palette
        {
            get => palette;
            set { palette = value; Apply(); }
        }

        private void Reset()
        {
            if (!applier) applier = GetComponentInChildren<ColorApplier>(true);
        }

        private void Awake()
        {
            if (!applier) applier = GetComponentInChildren<ColorApplier>(true);
        }

        private void Start()
        {
            Apply();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                if (!applier) applier = GetComponentInChildren<ColorApplier>(true);
                if (!applier) return;
                Apply();
            }
        }
#endif

        private void Apply()
        {
            if (!applier) return;
            var col = palette ? palette.Get(team) : fallback;
            applier.ApplyColor(col);
        }
    }
}