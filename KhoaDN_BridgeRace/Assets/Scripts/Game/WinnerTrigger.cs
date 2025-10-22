using System;
using UnityEngine;

namespace BridgeRace
{
    public class WinnerTrigger : MonoBehaviour
    {
        private void Reset()
        {
            var c = GetComponent<Collider>();
            c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var character = other.GetComponentInParent<Character>();
            if (character == null) return;

            if (character is Player)
            {
                Time.timeScale = 0;
                UIManager.Ins.OpenUI<Win>().score.text = GameManager.Instance.brickOfPlayer.ToString();
            }
            else
            {
                Time.timeScale = 0;
                UIManager.Ins.OpenUI<Lose>().score.text = GameManager.Instance.brickOfPlayer.ToString();
            }
        }
    }
}