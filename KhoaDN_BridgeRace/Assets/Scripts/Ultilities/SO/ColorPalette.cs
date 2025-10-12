using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [CreateAssetMenu(menuName = "BridgeRace/Color Palette", fileName = "ColorPalette")]
    public class ColorPalette : ScriptableObject
    {
        [Header("EColor")]
        public Color blue   = new Color(0.21f, 0.56f, 1f);
        public Color red    = new Color(1f, 0.27f, 0.27f);
        public Color purple = new Color(0.6f, 0.35f, 1f);
        public Color yellow = new Color(1f, 0.85f, 0.25f);

        public Color Get(EColor id)
        {
            switch (id)
            {
                case EColor.Blue:   return blue;
                case EColor.Red:    return red;
                case EColor.Purple: return purple;
                case EColor.Yellow: return yellow;
                default:            return Color.white;
            }
        }
    }
}
