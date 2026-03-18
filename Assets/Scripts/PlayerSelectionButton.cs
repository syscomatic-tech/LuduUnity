using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSelectionButton : MonoBehaviour
{
    private int choice = 4;
    public void HandleSelectColourButton(int colourCHoice)
    {
        choice = colourCHoice;
        switch (choice)
        {
            //blue
            case 1:
                GameManager.Instance._PlayerType = PlayerType.blue;
                GameManager.Instance.playerColors = new int[6] { 1, 2, 3, 4, 5, 6 };
                GameManager.Instance.boardFormat = string.Format("Board_blue");
                break;
            //red
            case 2:
                GameManager.Instance._PlayerType = PlayerType.red;
                GameManager.Instance.playerColors = new int[6] { 2, 3, 4, 1, 5, 6};
                GameManager.Instance.boardFormat = string.Format("Board 1");
                break;
            //green
            case 3:
                GameManager.Instance._PlayerType = PlayerType.green;
                GameManager.Instance.playerColors = new int[6] { 3, 4, 1, 2, 5, 6 };
                GameManager.Instance.boardFormat = string.Format("Board_green");
                break;
            //yellow
            case 4:
                GameManager.Instance._PlayerType = PlayerType.yellow;
                GameManager.Instance.playerColors = new int[6] { 4, 1, 2, 3, 5, 6 };
                GameManager.Instance.boardFormat = string.Format("Board_yellow");
                break;
        }
    }
}
