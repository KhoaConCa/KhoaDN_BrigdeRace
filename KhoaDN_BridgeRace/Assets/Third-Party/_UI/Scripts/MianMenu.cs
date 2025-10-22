using System.Collections;
using System.Collections.Generic;
using BridgeRace;
using UnityEngine;

public class MianMenu : UICanvas
{
    public void PlayButton()
    {
        //UIManager.Ins.OpenUI<GamePlay>();
        UIManager.Ins.OpenUI<MainMenu>().score.text = "0";
        Time.timeScale = 1f;
        //BridgeRace.GameManager.Instance.Init();
        Close(0);
    }

    public void PauseButton()
    {
        Time.timeScale = 0;
        Close(0);
        UIManager.Ins.OpenUI<Setting>();
    }
}
