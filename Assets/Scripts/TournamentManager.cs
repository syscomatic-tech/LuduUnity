using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using Random = UnityEngine.Random;

public class TournamentManager : MonoBehaviour
{    
    private MenuManager _menuManager;
    public string tournamentID;
    public string refreshTime;
    public string refreshInterval;    
    public string players;
    public string winners;
    public string entry;
    public string win;
    [HideInInspector]
    public string win_2, win_4_1, win_4_2, win_4_3;
    public UILabel timerText;
    public UILabel playersJoinedText;
    public SocketIOComponent socket;
    public UITexture bg;
    public UILabel entryAmt, winAmt;

    public int playerCount;

    private float _actualWin;

    private void Start()
    {
        tournamentID = (tournamentID + 100 * playerCount) + transform.GetSiblingIndex();
        _menuManager = GameObject.Find("Camera").GetComponent<MenuManager>();

        entryAmt.text = $"Entry: {entry}";
        
        
        SetData();
        //StartCoroutine(SetAlpha());
        socket.On("ROOMPLAYER_LENGTH", OnGetRoomPlayerLength);
    }

    private void OnEnable()
    {
        StartCoroutine(SetPlayers());
        _randomIndex = Random.Range(2, 10);
    }

    private void SetData()
    {
        float commission = GameManager.Instance.Commission;
        float prizePool = (int.Parse(entry) * int.Parse(players));
        float finalCommission = (prizePool * commission) / 100f;
        float actualWin = prizePool - finalCommission;

        _actualWin = actualWin;
        winAmt.text = actualWin.ToString();
    }

    private IEnumerator SetPlayers()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        var data = new Dictionary<string, string>();
        data.Add("stake_money",entry);
        var jdata = new JSONObject(data);
        socket.Emit("REQ_ROOMPLAYER_LENGTH", jdata);
        yield return new WaitForSeconds(5f);
        StartCoroutine(SetPlayers());
    }

    private int _randomIndex;
    
    private void OnGetRoomPlayerLength(SocketIOEvent evt)
    {
        var stakeMoney = evt.data.GetField("stakeMoney").ToString().Replace("\"", "");
        print($"Stake Money is {stakeMoney}");
        if (stakeMoney == entry)
        {
            var realPlayers = int.Parse(evt.data.GetField("playerLength").ToString());
            // print($"printing Player length {realPlayers}.");
            var randomNumber = transform.GetSiblingIndex() < 3 && GameManager.Instance.EnableBot == 1 && players != "4" && GameManager.Instance.isQuickLudoMode == false ? _randomIndex : 0;
            var finalNumber = realPlayers + randomNumber;
            playersJoinedText.text = "Players : " + finalNumber;
        }
    }

    public void startimer(int remainingTime, int inerval)
    {
        //StartCoroutine(StartTimer(remainingTime, inerval));
    }
    public void JoinTournament()
    {
        var logCounter = 0;
        if (GameManager.Instance.JoinTM)
        {
            // RoomManager.Instance.previousToggle.isOn = true;
            _menuManager.On_MessagePanel("You already joined in Tournament.");
            return;
        }

        if (GameManager.Instance.isQuickLudoMode)
        {
            GameManager.Instance.QuickLudoMultiplayer.played++;
        }
        
        // RoomManager.Instance.previousToggle = GetComponent<Toggle>();
        var val = GameManager.Instance.Points + GameManager.Instance.Ant;
        {
            int entryValue = int.Parse(entry);

            if(val < entryValue )
            {
                //_menuManager = GameObject.Find("Camera").GetComponent<MenuManager>();
                Debug.Log("MessagePanel active");
                FindObjectOfType<MenuManager>().On_MessagePanel("Not enough coins");
                //StartCoroutine(SetAlpha());
                StopAllCoroutines();
                return;
            }
            RoomManager.Instance.BeginTimer();
            
            //roomManager.joinSprite = transform.Find("Joined").gameObject;
            //  roomManager.gotoHomeBtn.gameObject.SetActive(false);
        }
        
        // int prizePool = (int.Parse(entry) * int.Parse(players));
        // int commission = GameManager.Instance.Commission * int.Parse(players);
        // int actualWin = prizePool - ((prizePool * commission) / 100);
        GameManager.Instance.TournamentID = tournamentID;
        GameManager.Instance.refreshTime = refreshTime;
        GameManager.Instance.refreshInterval = refreshInterval;
        GameManager.Instance._Wifi = WIFI.online;
        GameManager.Instance._GameMode = GameMode.classic;
        GameManager.Instance.RoomStakeMoney = int.Parse(entry);
        
        GameManager.Instance.WinAmt_2 = _actualWin;
        GameManager.Instance.WinAmt_4_1 = int.Parse(win_4_1);
        GameManager.Instance.WinAmt_4_2 = int.Parse(win_4_2);
        GameManager.Instance.WinAmt_4_3 = int.Parse(win_4_3);
        GameManager.Instance.RoomWinMoney = _actualWin;
        // GameManager.Instance.RoomWinMoney = GameManager.Instance.WinAmt_2;
        GameManager.Instance._GamePlayType = players switch
        { "2" => GamePlayType.two,
            "4" => GamePlayType.four,
            _ => GameManager.Instance._GamePlayType
        };

        RoomManager.Instance.Check_Match_Way();
        RoomManager.Instance.GetClickedTournamentMembers(GameManager.Instance.TournamentID);
        if (transform.GetSiblingIndex() < 3 && GameManager.Instance.EnableBot == 1 && players != "4" && GameManager.Instance.isQuickLudoMode == false)
        {
            print("Joining Bot.");
            GameManager.Instance.isJoiningBotMode = true;
        }
        else
        {
            print("Not Joining Bot.");
            GameManager.Instance.isJoiningBotMode = false;
        }
    }

    private IEnumerator FakeJoined()
    {
        var count = UnityEngine.Random.Range(2, 40);
        while (true)
        {
            count++;
            transform.Find("title").Find("joinmemebers").GetComponent<UILabel>().text = (count) + " joined";
            var c = UnityEngine.Random.Range(0, 2);
            if(c == 0) yield return new WaitForSeconds(0.5f);
            else yield return new WaitForSeconds(1.5f);
        }
        yield return null;
    }

    public void OnPricePool()
    {
        GameObject.Find("PrizePoolPanel").transform.GetChild(0).gameObject.SetActive(true);

        switch (players)
        {
            case "2":
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("1st").Find("entry").GetComponent<UILabel>().text = "₹ " + entry;
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("1st").Find("wins").GetComponent<UILabel>().text = "₹ " + win_2;
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("2nd").Find("entry").GetComponent<UILabel>().text = "₹ " + "0";
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("2nd").Find("wins").GetComponent<UILabel>().text = "₹ " + "0";
                break;
            case "4":
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("1st").Find("entry").GetComponent<UILabel>().text = "₹ " + entry;
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("1st").Find("wins").GetComponent<UILabel>().text = "₹ " + win_4_1;
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("2nd").Find("entry").GetComponent<UILabel>().text = "₹ " + entry;
                GameObject.Find("PrizePoolPanel").transform.Find("prizes").Find("2nd").Find("wins").GetComponent<UILabel>().text = "₹ " + win_4_2;
                break;
        }
    }

    //private IEnumerator StartTimer(int remainingTime, int inerval)
    //{
    //    while (true)
    //    {
    //        remainingTime--;
    //        int minutes = remainingTime / 60;
    //        int seconds = remainingTime % 60;
    //        string minuteText = "";
    //        string secondText = "";
    //        if (minutes < 10)
    //            minuteText = "0" + minutes.ToString();
    //        else
    //            minuteText = minutes.ToString();

    //        if (seconds < 10)
    //            secondText = "0" + seconds.ToString();
    //        else
    //            secondText = seconds.ToString();

    //        timerText.text = minuteText + "m " + secondText + "s";

    //        if (minutes == 0 && seconds < 11)
    //        {
    //            if (GameManager.Instance.JoinTM == true && GameManager.Instance.EnableStartGame && GameManager.Instance._Wifi != WIFI.jackpot
    //                && timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf/*timerText.transform.parent.parent.Find("Entry").Find("value").GetComponent<UILabel>().text == "joined"*/)
    //            {
    //                waitTimerPanel.SetActive(true);
    //                waitTimerPanel.transform.Find("timeValue").GetComponent<UILabel>().text = secondText;
    //            }
    //            else if (GameManager.Instance.JoinTM == true)
    //            {
    //                print("OH MY GOD");
    //                //    LeaveRoom();
    //                //    waitTimerPanel.SetActive(true);
    //                //    waitTimerPanel.transform.Find("timeValue").GetComponent<UILabel>().text = secondText;
    //                //    GameManager.Instance._Wifi = WIFI.vsComputer;
    //                //    GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
    //                //    GameManager.Instance.Online_Bot_Mode = true;
    //                //    //SceneManager.LoadScene("GameScene");
    //            }
    //            timerText.color = new Color32(255, 0, 0, 255);

    //        }
    //        else
    //            timerText.color = new Color32(255, 255, 255, 255);

    //        if (remainingTime == 0)
    //        {
    //            remainingTime = inerval;

    //            if (GameManager.Instance.JoinTM == true && GameManager.Instance.EnableStartGame && GameManager.Instance._Wifi != WIFI.jackpot
    //               && timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf/*timerText.transform.parent.parent.Find("Entry").Find("value").GetComponent<UILabel>().text == "joined"*/)
    //            {
    //                MMS.OnStartGame();
    //            }

    //            Debug.Log("hello ======123555" + GameManager.Instance.EnableStartGame);
    //            if (GameManager.Instance.EnableStartGame == false && GameManager.Instance.JoinTM == true && timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf)
    //            {
    //                GameManager.Instance.JoinTM = false;
    //                //joinText.text = "joined";
    //                joinSprite.SetActive(false);
    //                gotoHomeBtn.gameObject.SetActive(true);
    //                Debug.Log("hello ======123555");
    //                Menumanager.On_MessagePanel("No any player online yet.");

    //                LeaveRoom();

    //                //{
    //                //    LeaveRoom();
    //                //    GameManager.Instance._Wifi = WIFI.vsComputer;
    //                //    GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
    //                //    GameManager.Instance.Online_Bot_Mode = true;
    //                //    SceneManager.LoadScene("GameScene");
    //                //}
    //            }
    //        }

    //        yield return new WaitForSeconds(1.0f);
    //    }
    //}
}
