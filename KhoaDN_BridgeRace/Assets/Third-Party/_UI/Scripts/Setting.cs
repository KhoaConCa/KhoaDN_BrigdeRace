using System.Collections;
using System.Collections.Generic;
using BridgeRace;
using UnityEngine;

public class Setting : UICanvas
{
    public void ContinueButton()
    {
        Time.timeScale = 1f;
        Close(0);
        UIManager.Ins.OpenUI<MainMenu>();
    }
}
