using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JackpotManager : MonoBehaviour
{
    private MenuManager menuManager;
    private RoomManager roomManager;
    public string jackpotID;
    public string entry;
    public string currentRound;
    public string totalRound;
    public string winnings;

    void Start()
    {
        menuManager = GameObject.Find("Camera").GetComponent<MenuManager>();
        roomManager = GameObject.Find("RoomManager").GetComponent<RoomManager>();
    }

    public void JoinJackpot()
    {
        GameManager.Instance.CurrentRounds = int.Parse(currentRound);
        GameManager.Instance.TotalRounds = int.Parse(totalRound);
        GameManager.Instance.JackpotEntry = int.Parse(entry);
        GameManager.Instance.JackpotID = int.Parse(jackpotID);
        roomManager.Join_Jackpots();
    }

    public void PlayJackpot()
    {
        if(int.Parse(currentRound) >= int.Parse(totalRound))
        {
            menuManager.On_MessagePanel("You already Played Jackpot- " + jackpotID + " \r\n " + totalRound + " times.");
            return;
        }

        GameManager.Instance.CurrentRounds = int.Parse(currentRound);
        GameManager.Instance.JackpotID = int.Parse(jackpotID);
        GameManager.Instance._Wifi = WIFI.jackpot;
        GameManager.Instance._GameMode = GameMode.classic;
        GameManager.Instance._GamePlayType = GamePlayType.two;
        GameManager.Instance.RoomStakeMoney = 0;
        GameManager.Instance.RoomWinMoney = 0;

        roomManager.Check_Match_Way();
    }
}
