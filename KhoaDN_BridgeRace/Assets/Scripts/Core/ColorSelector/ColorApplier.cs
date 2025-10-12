using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class ColorApplier : MonoBehaviour
    {
        [Header("Renderers")]
        [SerializeField] private Renderer[] renderers;

        [Header("Shader property names")]
        [SerializeField] private string baseColorProp = "_BaseColor"; // URP/HDRP
        [SerializeField] private string legacyColorProp = "_Color";   // Built-in
        [SerializeField] private string emissionColorProp = "_EmissionColor";
        [SerializeField] private bool applyEmission = false;

        MaterialPropertyBlock _mpb;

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
        }

        public void ApplyColor(Color c)
        {
            if (_mpb == null)
                _mpb = new MaterialPropertyBlock();

            if (renderers == null || renderers.Length == 0)
                renderers = GetComponentsInChildren<Renderer>(true);

            if (renderers == null || renderers.Length == 0) return;

            foreach (var r in renderers)
            {
                if (!r) continue;

                r.GetPropertyBlock(_mpb);

                if (HasProperty(r, baseColorProp))
                {
                    _mpb.SetColor(baseColorProp, c);
                }
                else if (HasProperty(r, legacyColorProp))
                {
                    _mpb.SetColor(legacyColorProp, c);
                }

                if (applyEmission && HasProperty(r, emissionColorProp))
                    _mpb.SetColor(emissionColorProp, c);

                r.SetPropertyBlock(_mpb);
            }
        }

        private bool HasProperty(Renderer r, string prop)
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                var m = mats[i];
                if (m && m.HasProperty(prop)) return true;
            }
            return false;
        }
    }
}
