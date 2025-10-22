using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BridgeRace
{
    public class MainMenu : UICanvas
    {
        public TMP_Text score;

        public void PauseButton()
        {
            Time.timeScale = 0;
            Close(0);
            UIManager.Ins.OpenUI<Setting>();
        }
    }
}
