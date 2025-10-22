using UnityEngine;

namespace BridgeRace
{
    public interface IColorable
    {
        public void Ensure();
        public void BuildCache();
        public void InvalidateCache();
        public void ColorTeamSet(Color color);
        public bool TryGetPaletteColor(EColor key, out Color color);
    }
}