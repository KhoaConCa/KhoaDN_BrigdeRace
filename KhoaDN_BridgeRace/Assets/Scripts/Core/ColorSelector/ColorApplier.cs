using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class ColorApplier : MonoBehaviour
    {
        [Header("Renderers")]
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private bool autoFindRenderers = true;

        [Header("Shader property names")]
        [SerializeField] private string baseColorProp = "_BaseColor"; // URP/HDRP
        [SerializeField] private string legacyColorProp = "_Color";   // Built-in
        [SerializeField] private string emissionColorProp = "_EmissionColor";
        [SerializeField] private bool applyEmission = false;

        private MaterialPropertyBlock _mpb;
        private Color _lastColor;
        private bool _hasLastColor;
        private readonly Dictionary<Renderer, PropMask> _propCache = new();

        private struct PropMask
        {
            public bool HasBase, HasLegacy, HasEmission;
        }

        private void Awake()
        {
            Ensure();
        }

        private void OnEnable()
        {
            Ensure();
        }

        private void Ensure()
        {
            if (_mpb == null)
                _mpb = new MaterialPropertyBlock();

            if (renderers == null || renderers.Length == 0)
                renderers = GetComponentsInChildren<Renderer>(true);

            BuildPropCache();
        }

        private void BuildPropCache()
        {
            _propCache.Clear();
            if (renderers == null) return;

            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (!r) continue;

                var mats = r.sharedMaterials;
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

                _propCache[r] = new PropMask { HasBase = hasBase, HasLegacy = hasLegacy, HasEmission = hasEmiss };
            }
        }

        public void ApplyColor(Color c)
        {
            if (_hasLastColor && c.Equals(_lastColor)) return;
            _lastColor = c;
            _hasLastColor = true;

            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            if ((renderers == null || renderers.Length == 0) && autoFindRenderers)
                renderers = GetComponentsInChildren<Renderer>(true);
            if (renderers == null || renderers.Length == 0) return;

            if (_propCache.Count == 0 || _propCache.Count < renderers.Length)
                BuildPropCache();

            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (!r) continue;

                if (!_propCache.TryGetValue(r, out var mask))
                {
                    var mats = r.sharedMaterials;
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
                    _propCache[r] = mask;
                }

                r.GetPropertyBlock(_mpb);

                if (mask.HasBase)
                    _mpb.SetColor(baseColorProp, c);
                else if (mask.HasLegacy)
                    _mpb.SetColor(legacyColorProp, c);

                if (applyEmission && mask.HasEmission)
                    _mpb.SetColor(emissionColorProp, c);

                r.SetPropertyBlock(_mpb);
            }
        }
    }
}
