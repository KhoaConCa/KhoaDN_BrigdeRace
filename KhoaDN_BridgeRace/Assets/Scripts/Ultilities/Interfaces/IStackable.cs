using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public interface IStackable
    {
        public int Count { get; }

        public void AddBlock(EColor color, int amount = 1);

        public bool RemoveBlock();

        public void RefreshUI();
    }
}
