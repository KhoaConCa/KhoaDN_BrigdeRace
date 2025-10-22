using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class ColorHelper : MonoBehaviour, IColorable
    {
        #region - Fields -

        [Header("Renderers")]
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private bool autoFindRenderers = true;

        [Header("Shader property names")]
        [SerializeField] private string baseColorProp = "_BaseColor";
        [SerializeField] private string legacyColorProp = "_Color";
        [SerializeField] private string emissionColorProp = "_EmissionColor";
        [SerializeField] private bool applyEmission;

        private MaterialPropertyBlock _mpb;
        private Color _lastColor;
        private bool _hasLastColor;
        private readonly Dictionary<Renderer, PropMask> _propCache = new();
        private readonly Dictionary<EColor, Color> _colorPalette = new();

        #endregion

        #region - Structs -

        private struct PropMask
        {
            public bool HasBase, HasLegacy, HasEmission;
        }

        #endregion

        #region - IColorable -

        public void Ensure()
        {
            _mpb ??= new MaterialPropertyBlock();

            if (renderers == null || renderers.Length == 0)
                renderers = GetComponentsInChildren<Renderer>(true);

            SetColorPalette();

            BuildCache();
        }

        public void BuildCache()
        {
            _propCache.Clear();
            if (renderers == null) return;

            for (int i = 0; i < renderers.Length; i++)
            {
                var rdr = renderers[i];
                if (!rdr) continue;

                var mats = rdr.sharedMaterials;
                bool hasBase = false, hasLegacy = false, hasEmiss = false;

                for (int m = 0; m < mats.Length; m++)
                {
                    var mat = mats[m];
                    if (!mat) continue;
                    if (!hasBase && mat.HasProperty(baseColorProp))      hasBase   = true;
                    if (!hasLegacy && mat.HasProperty(legacyColorProp))  hasLegacy = true;
                    if (!hasEmiss && mat.HasProperty(emissionColorProp)) hasEmiss  = true;

                    if (hasBase && hasLegacy && hasEmiss) break;
                }

                _propCache[rdr] = new PropMask { HasBase = hasBase, HasLegacy = hasLegacy, HasEmission = hasEmiss };
            }
        }

        public void InvalidateCache()
        {
            _propCache.Clear();
        }

        public void ColorTeamSet(Color color)
        {
            if (_hasLastColor && ColorEquals(color, _lastColor)) return;
            _lastColor = color;
            _hasLastColor = true;

            _mpb ??= new();
            if ((renderers == null || renderers.Length == 0) && autoFindRenderers)
                renderers = GetComponentsInChildren<Renderer>(true);
            if (renderers == null || renderers.Length == 0) return;

            int nonNullRenderers = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) nonNullRenderers++;
            }
            if (_propCache.Count == 0 || _propCache.Count < nonNullRenderers)
                BuildCache();

            for (int i = 0; i < renderers.Length; i++)
            {
                var rdr = renderers[i];
                if (!rdr) continue;

                if (!_propCache.TryGetValue(rdr, out var mask))
                {
                    var mats = rdr.sharedMaterials;
                    bool hasBase = false, hasLegacy = false, hasEmiss = false;
                    for (int m = 0; m < mats.Length; m++)
                    {
                        var mat = mats[m];
                        if (!mat) continue;
                        if (!hasBase && mat.HasProperty(baseColorProp))      hasBase   = true;
                        if (!hasLegacy && mat.HasProperty(legacyColorProp))  hasLegacy = true;
                        if (!hasEmiss && mat.HasProperty(emissionColorProp)) hasEmiss  = true;
                    }
                    mask = new PropMask { HasBase = hasBase, HasLegacy = hasLegacy, HasEmission = hasEmiss };
                    _propCache[rdr] = mask;
                }

                rdr.GetPropertyBlock(_mpb);

                if (mask.HasBase)
                    _mpb.SetColor(baseColorProp, color);
                else if (mask.HasLegacy)
                    _mpb.SetColor(legacyColorProp, color);

                if (applyEmission && mask.HasEmission)
                    _mpb.SetColor(emissionColorProp, color);

                rdr.SetPropertyBlock(_mpb);
            }
        }

        public bool TryGetPaletteColor(EColor key, out Color color)
        {
            return _colorPalette.TryGetValue(key, out color);
        }

        #endregion

        #region - Methods -

        /// <summary>
        /// Set color palette for input color
        /// </summary>
        private void SetColorPalette()
        {
            _colorPalette.Clear();
            _colorPalette[EColor.Blue] = Color.blue;
            _colorPalette[EColor.Red] = Color.red;
            _colorPalette[EColor.Purple] = Color.magenta;
            _colorPalette[EColor.Yellow] = Color.yellow;
        }

        /// <summary>
        /// Fuzzy compare for colors to avoid exact float equality.
        /// </summary>
        /// <param name="a">Color of a</param>
        /// <param name="b">Color of b</param>
        /// <param name="eps">Error</param>
        private bool ColorEquals(Color a, Color b, float eps = 1e-3f)
        {
            // compare as Vector4 (r,g,b,a)
            Vector4 diff = (Vector4)a - (Vector4)b;
            return diff.sqrMagnitude < eps * eps;
        }

        #endregion
    }
}