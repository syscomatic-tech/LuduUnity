using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using System.Linq;
using System.Threading.Tasks;

public class LudoRoundController : MonoBehaviour
{
    public GameObject prizePoolPanel;
    public GameObject Loading;
    public UILabel MyPoints, timerText;
    public UILabel WinMoneyLabel;
    public AdsScript adsmanager;
    public int TurnId = -1;
    public int MoveSteps = 0;
    public  int playTime = 120;//game time
    public string _roller = "";
    public GameMode gameMode = GameMode.arrow;
    public GameObject WinmoneyUI, BidsUI;
    [Space(10.0f)]
    public List<LudoPlayerController> PlayerControllers = new List<LudoPlayerController>();
    public List<UserDetail> UserDetails = new List<UserDetail>();
    [Header("Effect")]
    public GameObject CoinEffect;
    public GameObject Firework;
    public AudioClip token_start;
    public AudioClip token_walk;
    public AudioClip token_cut;
    public AudioClip token_finish;
    public AudioClip star_path;
    public AudioClip token_quick_move;
    public AudioClip token_arrow;
    public AudioClip wait_timer;

    [Space(10.0f)]
    public GameObject Line4p;
    public GameObject Line6p;
    public GameObject Board4p;
    public GameObject Board6p;
    public GameObject Pawns4p;
    public GameObject Yards4P;
    public GameObject Pawns6p;
    public GameObject Yards6P;
    public GameObject Paths4p;
    public GameObject Paths6p;
    public GameObject DiceController;
    public GameObject[] players4p;
    public GameObject[] players6p;
    [Space(10.0f)]
    public GameObject GameEndPopup;
    // public List<int> Ranking = new List<int>();
    public Transform RankGrid;
    public GameObject RankItem;

    private int playerCount;
    private List<Vector3> winnerMarkPos = new List<Vector3>();
    private SocketIOComponent socket;
    private string socketID;
    UserInfo firstUser = new UserInfo();
    int firstTurnId = 0;
    public string turnuser = "";
    public int diceNumber = 1;
    public GameObject DisconnectedPanel;
    IEnumerator CoroutineDisconnectTime;
    IEnumerator CoroutineBgrTime;
    public GameObject prizeDistribution, prizeItem;
    public Transform prizeTrans;
    public UILabel prizePool, winText;
    public UILabel logTxt;
    List<UserInfo> buffUsers = new List<UserInfo>();
    Coroutine playtimeCoroutine;
    bool alreadyPlayedTimer = false;
    bool isConnected = true;
    int isCal = 0;
    string diconnected_username = "";
    public UILabel Timer;
    public GameObject ExitPanel;
    bool isPaused = false;
    private bool isResumed = false;
    public string outerid = "";
    public string outerName = "";
    public UILabel log;
    public List<UILabel> moverNameList = new List<UILabel>();
    public GameObject chatIcon;
    public GameObject disconnectNetwork;

    public bool isRepeatTurn;
    public bool isFinalPath;

    public delegate void GoingBackGround();

    public GoingBackGround DelegateGoingBackGround;

    void Awake()
    {
        Application.targetFrameRate = 60;
        GameManager.Instance.EndGame = false;
        GameManager.Instance.CurrentRounds++;
        if (GameManager.Instance._GamePlayType == GamePlayType.four)
        {
            // GameManager.Instance.RoomWinMoney = GameManager.Instance.WinAmt_2;
            Debug.Log("GameManager.Instance.RoomWinMoney : " + GameManager.Instance.RoomWinMoney);
            if (GameManager.Instance._GameType == GameType.team)
            {
                GameManager.Instance.WinAmt_4_1 = GameManager.Instance.WinAmt_2 / 2f;
                GameManager.Instance.WinAmt_4_2 = GameManager.Instance.WinAmt_2 / 2f;
            }
            else
            {
                GameManager.Instance.WinAmt_4_1 = GameManager.Instance.WinAmt_2;
                GameManager.Instance.WinAmt_4_2 = 0;
                GameManager.Instance.WinAmt_4_3 = 0;
            }
        }
        else if (GameManager.Instance._GamePlayType == GamePlayType.two)
        {
            // GameManager.Instance.RoomWinMoney = GameManager.Instance.WinAmt_2;
        }
        //prizePool.text = "₹ " + GameManager.Instance.RoomWinMoney.ToString();
        Debug.Log("GameManager.Instance.RoomWinMoney : " + GameManager.Instance.RoomWinMoney);
        prizePool.text = "₹ " + GameManager.Instance.RoomWinMoney.ToString();

        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom)
        {
            Loading.SetActive(true);
        }

        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance.Online_Bot_Mode)
        {
            WinmoneyUI.SetActive(true);
            BidsUI.SetActive(true);
            WinmoneyUI.transform.Find("Winmoney").GetComponent<UILabel>().text = GameManager.Instance.RoomWinMoney.ToString();
            BidsUI.transform.Find("Bids").GetComponent<UILabel>().text = GameManager.Instance.RoomStakeMoney.ToString();
        }
        else
        {
            WinmoneyUI.SetActive(false);
            BidsUI.SetActive(false);
        }

        MyPoints.text = GameManager.Instance.Points.ToString("N0");

        playerCount = (int)GameManager.Instance._GamePlayType;

        if (playerCount <= 4)
        {
            
            Line4p.SetActive(true);
            Board4p.SetActive(true);
            Board4p.GetComponent<UISprite>().spriteName = GameManager.Instance.boardFormat;// "board4p_{0}", GameManager.Instance._PlayerType);
            Pawns4p.SetActive(true);
            Paths4p.SetActive(true);
            for (int i = 0; i < 4; i++)
            {
                PlayerType pt = (PlayerType)(GameManager.Instance.playerColors[i]);
                string str = pt.ToString();
                for (int j = 0; j < 4; j++)
                {
                    Pawns4p.transform.GetChild(i).GetChild(j).GetComponent<UISprite>().spriteName = string.Format("player_{0}", str);
                    Yards4P.transform.GetChild(i).GetChild(j).GetComponent<UISprite>().spriteName = string.Format("pawnBg_{0}", str);
                }
            }
            List<int> positions = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                positions.Add(i);
            }
            if (playerCount == 2)
            {
                positions.Clear();
                positions.Add(0); positions.Add(2);
                players4p[1].gameObject.SetActive(false);
                players4p[3].gameObject.SetActive(false);
            }
            else if (playerCount == 3)
            {
                players4p[3].gameObject.SetActive(false);
            }
            for (int i = 0; i < positions.Count; i++)
            {
                PlayerControllers.Add(players4p[positions[i]].GetComponent<LudoPlayerController>());
                UserDetails.Add(new UserDetail());
            }
            for (int i = 0; i < PlayerControllers.Count; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    PlayerControllers[i].Pawns.GetChild(j).GetComponent<LudoPawnController_LudoWar>().turnId = i;
                }
            }
            if (playerCount == 2)
            {
                PlayerType pt = (PlayerType)(GameManager.Instance.playerColors[0]);
                string str = pt.ToString();
                players4p[0].SetActive(true);
                players4p[0].transform.Find("Timer/Timer").GetComponent<UISprite>().spriteName = string.Format("timer_circle_{0}", str);
                players4p[0].transform.Find("FramePanel/Image").GetComponent<UISprite>().spriteName = string.Format("TurnMark_{0}", str);
                PlayerType pt1 = (PlayerType)(GameManager.Instance.playerColors[2]);
                string str1 = pt1.ToString();
                players4p[2].SetActive(true);
                players4p[2].transform.Find("Timer/Timer").GetComponent<UISprite>().spriteName = string.Format("timer_circle_{0}", str1);
                players4p[2].transform.Find("FramePanel/Image").GetComponent<UISprite>().spriteName = string.Format("TurnMark_{0}", str1);
            }
            else
            {
                for (int i = 0; i < positions.Count; i++)
                {
                    if (playerCount > i)
                    {
                        PlayerType pt = (PlayerType)(GameManager.Instance.playerColors[i]);
                        string str = pt.ToString();
                        players4p[positions[i]].SetActive(true);
                        players4p[positions[i]].transform.Find("Timer/Timer").GetComponent<UISprite>().spriteName = string.Format("timer_circle_{0}", str);
                        players4p[positions[i]].transform.Find("FramePanel/Image").GetComponent<UISprite>().spriteName = string.Format("TurnMark_{0}", str);
                    }
                }
            }
            players4p[0].transform.Find("Nickname").GetComponent<UILabel>().text = GameManager.Instance.UserName;

            if (GameManager.Instance._Wifi == WIFI.offline)
            {
                for (int i = 0; i < players4p.Length; i++)
                {
                    players4p[i].GetComponent<LudoPlayerController>().DiceController.Active_DiceInit_Click();
                }
            }
            else
            {
                players4p[0].GetComponent<LudoPlayerController>().DiceController.Active_DiceInit_Click();
                for (int i = 1; i < players4p.Length; i++)
                {
                    players4p[i].GetComponent<LudoPlayerController>().DiceController.NoneActive_DiceInit_Click();
                    if (GameManager.Instance._Wifi == WIFI.vsComputer)
                    {
                        players4p[i].GetComponent<LudoPlayerController>().isAUTO = true;
                        print("Yes __ He whos");
                    }
                }
            }
        }
        else
        {
            Debug.Log("6 players active");
            Line6p.SetActive(true);
            Board6p.SetActive(true);
            Board6p.GetComponent<UISprite>().spriteName = string.Format("board6p_{0}", GameManager.Instance._PlayerType);
            Pawns6p.SetActive(true);
            Paths6p.SetActive(true);
            DiceController.SetActive(true);            

            if (playerCount == 5)
            {
                players6p[5].gameObject.SetActive(false);
            }
            for (int i = 0; i < 6; i++)
            {
                PlayerType pt = (PlayerType)(GameManager.Instance.playerColors[i]);
                string str = pt.ToString();
                for (int j = 0; j < 4; j++)
                {
                    Pawns6p.transform.GetChild(i).GetChild(j).GetComponent<UISprite>().spriteName = string.Format("pawn_{0}", str);
                    Yards6P.transform.GetChild(i).GetChild(j).GetComponent<UISprite>().spriteName = string.Format("pawnBg_{0}", str);
                }
            }
            for (int i = 0; i < players6p.Length; i++)
            {
                if (playerCount > i)
                {
                    PlayerType pt = (PlayerType)(GameManager.Instance.playerColors[i]);
                    string str = pt.ToString(); print(str);
                    players6p[i].SetActive(true);
                    players6p[i].transform.Find("Timer/Timer").GetComponent<UISprite>().spriteName = string.Format("timer_circle_{0}", str);
                    players6p[i].transform.Find("FramePanel/Image").GetComponent<UISprite>().spriteName = string.Format("TurnMark_{0}", str);
                }
                PlayerControllers.Add(players6p[i].GetComponent<LudoPlayerController>());
                UserDetails.Add(new UserDetail());
            }
        }
        switch (GameManager.Instance._GameMode)
        {
            case GameMode.classic:
                break;
            case GameMode.quick:
                for (int i = 0; i < PlayerControllers.Count; i++)
                {
                    PlayerControllers[i].transform.Find("QuickMode").gameObject.SetActive(true);
                }
                break;
            case GameMode.arrow:
                if (playerCount <= 4)
                    Board4p.transform.GetChild(0).gameObject.SetActive(true);
                else
                    Board6p.transform.GetChild(0).gameObject.SetActive(true);
                break;
            default:
                break;
        }
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            firstUser = GameManager.Instance.Users[0];
            ReArray(); 
           
            firstTurnId = GameManager.Instance.Users.IndexOf(firstUser);
            _roller = GameManager.Instance.Users[0].userid;
        }
        else
        {
            if(!GameManager.Instance.Online_Bot_Mode)
                GameManager.Instance.RoomWinMoney = 0;
        }
        WinMoneyLabel.text = GameManager.Instance.RoomWinMoney.ToString("N0");
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            for (int i = 0; i < playerCount; i++)
            {
                PlayerControllers[i].NickNameLabel.text = UserDetails[i].username = GameManager.Instance.Users[i].name;
                UserDetails[i].userid = GameManager.Instance.Users[i].userid;
                UserDetails[i].photoURL = GameManager.Instance.Users[i].photourl;
                if (PlayerControllers[i].Photo.GetComponent<OpponentProfilePic>())
                {
                    PlayerControllers[i].Photo.GetComponent<OpponentProfilePic>().LoadImage(UserDetails[i].photoURL);
                }
            }
        }
        else
        {
            for (int i = 0; i < PlayerControllers.Count; i++)
            {
                PlayerControllers[i].NickNameLabel.text = UserDetails[i].username = GameManager.Instance.playerNames[i];
            }
        }
        if (GameManager.Instance._Wifi == WIFI.offline)
        {
            for (int i = 0; i < players6p.Length; i++)
            {
                players6p[i].GetComponent<LudoPlayerController>().DiceController.Active_DiceInit_Click();
            }
        }
        else
        {
            players6p[0].GetComponent<LudoPlayerController>().DiceController.Active_DiceInit_Click();
            for (int i = 1; i < players6p.Length; i++)
            {
                players6p[i].GetComponent<LudoPlayerController>().DiceController.NoneActive_DiceInit_Click();
                if (GameManager.Instance._Wifi == WIFI.vsComputer)
                    players6p[i].GetComponent<LudoPlayerController>().isAUTO = true;
            }
        }
        if(GameManager.Instance._Wifi == WIFI.vsComputer)
        {
            //StartCoroutine(PlayTimer());
            ReArray();
            //if (false)
            //{
                playtimeCoroutine = StartCoroutine(PlayTimer());
            //}
        }
    }

    
    public void ReArray()
    {
        int myIndex = 0;
        for (int i = 0; i < GameManager.Instance.Users.Count; i++)
        {
            buffUsers.Add(GameManager.Instance.Users[i]);
            if (GameManager.Instance.Users[i].userid == GameManager.Instance.UserID)
            {
                myIndex = i;
            }
        }

        if(GameManager.Instance.Users.Count == 4)
        {
            switch (myIndex)
            {
                case 0:
                    moverNameList[0].text = "First Mover";
                    moverNameList[1].text = "Second Mover";
                    moverNameList[2].text = "Third Mover";
                    moverNameList[3].text = "Fourth Mover";
                    break;
                case 1:
                    moverNameList[0].text = "Fourth Mover";
                    moverNameList[1].text = "First Mover";
                    moverNameList[2].text = "Seoncd Mover";
                    moverNameList[3].text = "Third Mover";
                    break;
                case 2:
                    moverNameList[0].text = "Third Mover";
                    moverNameList[1].text = "Fourth Mover";
                    moverNameList[2].text = "First Mover";
                    moverNameList[3].text = "Seoncd Mover";
                    break;
                case 3:
                    moverNameList[0].text = "Second Mover";
                    moverNameList[1].text = "Third Mover";
                    moverNameList[2].text = "Fourth Mover";
                    moverNameList[3].text = "First Mover";
                    break;
            }

            moverNameList[0].transform.parent.gameObject.SetActive(true);
            moverNameList[1].transform.parent.gameObject.SetActive(true);
            moverNameList[2].transform.parent.gameObject.SetActive(true);
            moverNameList[3].transform.parent.gameObject.SetActive(true);
        }

        if (GameManager.Instance.Users.Count == 2)
        {
            switch (myIndex)
            {
                case 0:
                    moverNameList[0].text = "First Mover";
                    moverNameList[2].text = "Second Mover";
                    break;
                case 1:
                    moverNameList[0].text = "Second Mover";
                    moverNameList[2].text = "First Mover";
                    break;
            }

            moverNameList[0].transform.parent.gameObject.SetActive(true);
            moverNameList[1].transform.parent.gameObject.SetActive(false);
            moverNameList[2].transform.parent.gameObject.SetActive(true);
            moverNameList[3].transform.parent.gameObject.SetActive(false);
        }



        GameManager.Instance.Users.Clear();
        for (int i = 0; i < buffUsers.Count; i++)
        {
            GameManager.Instance.Users.Add(buffUsers[myIndex]);
            if (myIndex < buffUsers.Count - 1)
                myIndex++;
            else
                myIndex = 0;
        }
    }

    private void Start()
    {
        GameManager.Instance.isPawnMoved = false;
        
        chatIcon.SetActive(true);
        GameManager.Instance.JoinTM = false;
        if (GameManager.Instance.isOfflineMode == true)
        {
            prizePoolPanel.SetActive(false);
        }
        socket = SocketManager.Instance.GetSocketIOComponent();
        socketID = socket.sid;  
        socket.On("REQ_CONNECTION_LEFT_RESULT",ConnectionLeft);
        socket.On("RECONNECT_RESULT", GetReconnect); //this is reconnect callback
        socket.On("REQ_TURNUSER_RESULT", OnGetTurnUser);
        socket.On("REQ_NEXT_TURN", OnGetNextTurn); //REQ_NEXT_TURN
        socket.On("REQ_ROLL_DICE_RESULT", OnGetRollDiceResult);
        socket.On("REQ_MOVE_TOKEN_RESULT", OnGetMoveTokenResult);
        socket.On("REQ_LEAVE_ROOM_RESULT", OnGetLeaveRoomResult);
        socket.On("REQ_AUTO_RESULT", OnGetAUTOResult);
        socket.On("GAME_END", OnGetEndGameResult);
        socket.On("GET_USERINFO_RESULT", GetUserInfoResult);
        socket.On("REQ_UPDATE_USERINFO_RESULT", GetUpdateUserInfoResult);
        socket.On("REQ_PAUSE_RESULT", GetPausedResult);
        socket.On("REQ_RESUME_RESULT", GetResumedResult);
        socket.On("EXIT_GAME", OnGetExitGame);
        socket.On("REQ_GET_DELAYEDTIME_RESULT",OnGetDelayedTime);

        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance.Online_Bot_Mode || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            GameManager.Instance.Online_Multiplayer.played++;

            for (int i = 0; i < UserDetails.Count; i++)
            {
                GetUserInfo(UserDetails[i].userid);
            }
        }
        else
        {
            if (GameManager.Instance.AvatarURL == "")
            {
                // if (playerCount <= 4)
                //     players4p[0].GetComponent<LudoPlayerController>().Photo.mainTexture = GameManager.Instance.AvatarImage;
                // else
                //     players6p[0].GetComponent<LudoPlayerController>().Photo.mainTexture = GameManager.Instance.AvatarImage;
            }
            else
            {
                if (playerCount <= 4)
                {
                   // players4p[0].GetComponent<LudoPlayerController>().Photo.GetComponent<ImageDownload>().url = GameManager.Instance.AvatarURL;
  //                  players4p[0].GetComponent<LudoPlayerController>().Photo.GetComponent<ImageDownload>().enabled = true;
                }
                else
                {
                    players6p[0].GetComponent<LudoPlayerController>().Photo.GetComponent<ImageDownload>().url = GameManager.Instance.AvatarURL;
                    players6p[0].GetComponent<LudoPlayerController>().Photo.GetComponent<ImageDownload>().enabled = true;
                }
            }
        }
        
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            //in online, RequestConnect method will be corutined.
            StartCoroutine(RequestConnect());
        }

        for (int i = 0; i < _trackArray.Length; i++)
        {
            _trackArray[i] = 0;
        }
        Invoke(nameof(OnNext_Turn),1f);
    }

    private async void OnGetDelayedTime(SocketIOEvent obj)
    {
       var difference = float.Parse(obj.data.GetField("difference").ToString());
       print($"OnGetDelayedTime" + difference);

       await Task.Delay(500);
       
       var allPlayers = PlayerControllers;
       
       var currentPlayer = allPlayers.FirstOrDefault(player => player.Timer.enabled);
       var finalTime = 1f-(difference/19f);
        
       playTime -= (int)difference;
       
       if(currentPlayer != null)
        currentPlayer.Timer.fillAmount = finalTime;
    }

    private void ConnectionLeft(SocketIOEvent obj)
    {
        print("Your Opponenet Lost Connection.");
        disconnectNetwork.SetActive(true);  
    }

    void DisableEvents()
    {
        socket.Off("RECONNECT_RESULT", GetReconnect);
        socket.Off("REQ_TURNUSER_RESULT", OnGetTurnUser);
 
        socket.Off("REQ_NEXT_TURN ", OnGetNextTurn);
        socket.Off("REQ_ROLL_DICE_RESULT", OnGetRollDiceResult);
        socket.Off("REQ_MOVE_TOKEN_RESULT", OnGetMoveTokenResult);
        socket.Off("REQ_LEAVE_ROOM_RESULT", OnGetLeaveRoomResult);
        socket.Off("REQ_AUTO_RESULT", OnGetAUTOResult);
        socket.Off("GAME_END", OnGetEndGameResult);
        socket.Off("GET_USERINFO_RESULT", GetUserInfoResult);
        socket.Off("REQ_UPDATE_USERINFO_RESULT", GetUpdateUserInfoResult);
        socket.Off("REQ_PAUSE_RESULT", GetPausedResult);
        socket.Off("REQ_RESUME_RESULT", GetResumedResult);
        socket.Off("EXIT_GAME", OnGetExitGame);
        socket.Off("REQ_CONNECTION_LEFT_RESULT", ConnectionLeft);
    }
    public void Initialize_Dices(string log)
    {
        print($"Init Dice Log {log}");
        PlayerControllers[TurnId].Dice_Init();
        
        TurnOff();
        OnNext_Turn();
    }
    
    public void Initialize_Dices()
    {
        if(GameManager.Instance.isDiceRolled == false)
            return;
        
        print($"Init Dice Log 1011");

        PlayerControllers[TurnId].Dice_Init();
        
        TurnOff();
        OnNext_Turn();
    }

    public void ResetDice()
    {
        GameManager.Instance.timercheck = false;
    }

    public async void OnNext_Turn()
    {
        print("Log OnNextTurn");
        GameManager.Instance.isPawnMoved = false;

        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            if (TurnId == -1)
                TurnId = firstTurnId;            
            GameManager.Instance.botMoved = false;

            if (MoveSteps == 6)
            {
                // Delay for pawn coming out from home.
                await Task.Delay(750);
            }
            SetTurnUser();
        }
        else
        {
            if (TurnId == -1)
            {
                TurnId = 1;
                PlayerControllers[TurnId].TurnOn();
                return;
            }

            if ((MoveSteps < 6 && isRepeatTurn == false) || isFinalPath)
            {
                if (TurnId < playerCount - 1)
                {
                    TurnId++;
                }
                else
                {
                    TurnId = 0;
                }
            }
            PlayerControllers[TurnId].TurnOn();

            if (isRepeatTurn)
                isRepeatTurn = false;

            if (isFinalPath)
                isFinalPath = false;
            
            MoveSteps = 0;
        }

    }
    public void TurnOff()
    {
        PlayerControllers[TurnId].TurnOff();
    }

    public void SetTurnUser()
    {
        print("Request Turn User ");

        var localUsers = GameManager.Instance.Users;
        var turndata = new Dictionary<string, string>();
        turndata.Add("repeatTurn",isRepeatTurn ? "true" : "false");
        turndata.Add("finalPath",isFinalPath ? "true" : "false");
        turndata.Add("roomid", GameManager.Instance.RoomID.ToString());
        turndata.Add("dice", MoveSteps.ToString());
        turndata.Add("username", GameManager.Instance.UserName);
        turndata.Add("userid", GameManager.Instance.UserID);
        
        var moved = "";
        var turnMoved = "";
        
        var myindex = localUsers.FindIndex(x=>x.userid == GameManager.Instance.UserID);
        var turnUserindex = localUsers.FindIndex(x=>x.userid == turnuser);
        
        if (turnUserindex == -1)
            turnUserindex = 0;
      
        for (int i = 0; i < PlayerControllers[myindex].PawnsMoved.Count; i++)
        {
            var pawn = PlayerControllers[myindex].PawnsMoved[i];
            moved += pawn.isOnBoard ? PlayerControllers[myindex].PawnsMoved[i].currentPath : "-1";

            if (i != PlayerControllers[myindex].PawnsMoved.Count - 1)
                moved += ",";
        }
    
        turndata.Add("pawns_moved", moved);

        for (int i = 0; i < PlayerControllers[turnUserindex].PawnsMoved.Count; i++)
        {
            var pawn = PlayerControllers[turnUserindex].PawnsMoved[i];
            turnMoved += pawn.isOnBoard ? PlayerControllers[turnUserindex].PawnsMoved[i].currentPath : "-1";

            if (i != PlayerControllers[turnUserindex].PawnsMoved.Count - 1)
                turnMoved += ",";
        }
        
        turndata.Add("turnuser", turnuser);
        
        turndata.Add("myTimechance", "" + PlayerControllers[myindex].timeChance);
        turndata.Add("turnuserTimechance", "" + PlayerControllers[turnUserindex].timeChance);
        turndata.Add("pawns_turn_moved", turnMoved);
        
        if (isRepeatTurn)
            isRepeatTurn = false;

        if (isFinalPath)
            isFinalPath = false;

        socket.Emit("REQ_TURNUSER", new JSONObject(turndata));  
    }

    public void ManualMoves()
    {
        string moved = "10,10,10,12";
        string completed = "";
        string statics = "";
        string[] pawn_moved = new string[] { }; if (moved.Length > 0) pawn_moved = moved.Split(',');
        string[] pawn_statics = new string[] { }; if (statics.Length > 0) pawn_statics = statics.Split(',');
        string[] pawn_completed = new string[] { }; if (completed.Length > 0) pawn_completed = completed.Split(',');
        
        for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        {
            if (GameManager.Instance.Users[j].userid == GameManager.Instance.UserID)
            {
                if (PlayerControllers[j].PawnsMoved.Count < pawn_moved.Length)
                {
                    int lef = pawn_moved.Length - PlayerControllers[j].PawnsMoved.Count;
                }
                if (pawn_moved.Length > 0 && PlayerControllers[j].PawnsMoved.Count == pawn_moved.Length)
                {
                    for (int k = 0; k < PlayerControllers[j].PawnsMoved.Count; k++)
                    {
                        if (PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().currentPath != int.Parse(pawn_moved[k]))
                        {
                            int diff = int.Parse(pawn_moved[k]) - PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().currentPath;
                            CheckForWin();
                            PlayerControllers[j].Score += diff;
                            PlayerControllers[j].lbScore.text = PlayerControllers[j].Score.ToString();
                            PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().currentPath = int.Parse(pawn_moved[k]);
                            for (int l = 0; l < PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().real_paths.Count; l++)
                            {
                                if (PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().real_paths[l].GetComponent<LudoPathController>().Pawns.Contains(PlayerControllers[j].PawnsMoved[k]))
                                {
                                    PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().real_paths[l].GetComponent<LudoPathController>().Pawns.Remove(PlayerControllers[j].PawnsMoved[k]);
                                }
                            }
                            PlayerControllers[j].PawnsMoved[k].GetComponent<LudoPawnController_LudoWar>().DirectMove();
                        }
                    }
                }
                break;
            }
        }
    }
    
    private void OnGetTurnUser(SocketIOEvent evt)
    {
        print("Get Turn User Data is " + evt.data);
        if (alreadyPlayedTimer == false && GameManager.Instance.EndGame == false)
        {
            playtimeCoroutine = StartCoroutine(PlayTimer());
        }            
        
        GameManager.Instance.timercheck = false;
        
        Loading.SetActive(false);
        turnuser = Global.JsonToString(evt.data.GetField("turnuser").ToString(), "\"");
        print($"Turn User Is {turnuser}");
        diceNumber = int.Parse(Global.JsonToString(evt.data.GetField("dice").ToString(), "\""));
        var allusers = evt.data.GetField("allusers");
        for (int i = 0; i < allusers.Count; i++)
        {
            var jsonItem = allusers[i];
            string id = Global.JsonToString(jsonItem.GetField("userid").ToString(), "\"");
            string timechance = Global.JsonToString(jsonItem.GetField("timechance").ToString(), "\"");
            string moved = Global.JsonToString(jsonItem.GetField("moved").ToString(), "\"");
            string[] pawn_moved = new string[] { };
            if (moved.Length > 0) pawn_moved = moved.Split(',');

        for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        {
            if (GameManager.Instance.Users[j].userid == id)
            {
                var playerController = PlayerControllers[j];
                var playerPawns = playerController.PawnsMoved;
                
                playerController.timeChance = int.Parse(timechance);
                playerController.TimerCheck1();

                for (var index = 0; index < playerPawns.Count; index++)
                {
                    var pawn = playerPawns[index];
                    var oldCurrentPath = pawn.currentPath;
                    var newCurrentPath = int.Parse(pawn_moved[index]);
                    var difference = newCurrentPath - oldCurrentPath;

                    // print($"Difference is {difference} and New Current Path is {newCurrentPath} and Old Current Path is {oldCurrentPath}");
                    
                    if (difference != 0 ) 
                    {
                        playerController.Score += difference;
                        playerController.lbScore.text = PlayerControllers[j].Score.ToString();
                        
                        if(pawn.currentPath >= 0)
                            pawn.real_paths[pawn.currentPath].GetComponent<LudoPathController>().Pawns.Remove(pawn);
                        pawn.currentPath = newCurrentPath;
                        pawn.DirectMove();
                    }
                }
            }
        }
       
        }

        print("Turnuser :" + turnuser + ", diceNumber : " + diceNumber);

                for (int i = 0; i < GameManager.Instance.Users.Count; i++)
                {
                    PlayerControllers[i].DiceController.value = diceNumber;
                    if (GameManager.Instance.Users[i].userid == turnuser)
                    {
                        TurnId = i;
                        MoveSteps = diceNumber;
                        PlayerControllers[i].TurnOn();
                        // MoveSteps = 0;
                        //break;
                    }
                    else
                    {
                        PlayerControllers[i].TurnOff();
                        PlayerControllers[i].Dice_Init();
                    }
                }
    }

    public void SetPawnData(string playerId)
    {
        var localUsers = GameManager.Instance.Users;
        var turndata = new Dictionary<string, string>();
        turndata.Add("roomid", GameManager.Instance.RoomID.ToString());
        turndata.Add("username", GameManager.Instance.UserName);
        turndata.Add("userid", playerId);
        
        var moved = "";
        
        var pawnIndex = localUsers.FindIndex(x=>x.userid == playerId);
        
        if (pawnIndex == -1)
            pawnIndex = 0;
      
        for (int i = 0; i < PlayerControllers[pawnIndex].PawnsMoved.Count; i++)
        {
            var pawn = PlayerControllers[pawnIndex].PawnsMoved[i];
            moved += pawn.isOnBoard ? PlayerControllers[pawnIndex].PawnsMoved[i].currentPath : "-1";

            if (i != PlayerControllers[pawnIndex].PawnsMoved.Count - 1)
                moved += ",";
        }
    
        turndata.Add("pawns_moved", moved);
        
        socket.Emit("REQ_UPDATE_PAWNDATA", new JSONObject(turndata));  
    }

    public void CheckForWin()
    {
        var requiredPawnsToWin = GameManager.Instance.isQuickLudoMode ? 1 : 4;
        var finishedPlayers = PlayerControllers
            .Select(ludoPlayerController => ludoPlayerController.PawnsMoved.Count(pawn => pawn.IsFinished))
            .Count(finishedPawns => finishedPawns == requiredPawnsToWin);

        var finishedPlayer = PlayerControllers
            .FirstOrDefault(ludoPlayerController =>
                ludoPlayerController.PawnsMoved.Count(pawn => pawn.IsFinished) == requiredPawnsToWin);

        if (finishedPlayer)
        {
            finishedPlayer.Score += 1000;
        }
        

        if (finishedPlayers > 0)
        {
            WinCondition();
        }
    }

    public List<int> _scorelist = new List<int>();

    private int GetTurnIdWithScore(int score)
    {
        foreach (var item in PlayerControllers.Where(item => item.Score == score))
        {
            return item.TurnId;
        }

        return -1;
    }
    
    private void WinCondition()
    {
                alreadyPlayedTimer = false;
                GameManager.Instance.EndGame = true;
                GameManager.Instance.giveUp = false;

                for (var i = 0; i < playerCount; i++)
                {
                    PlayerControllers[i].Paused = true;
                }

                ShowRankResult("0");
                LeaveGame();
    }
    private void OnGetNextTurn(SocketIOEvent evt)
    {
        Debug.Log("On Next Turn User===============##### - user " + evt);
        if (alreadyPlayedTimer == false && GameManager.Instance.EndGame == false)
        {
            print("PlayTimer() >>>>  called   ");
            playtimeCoroutine = StartCoroutine(PlayTimer());
        }

        GameManager.Instance.timercheck = false;
        //change id here
        Loading.SetActive(false);
        turnuser = Global.JsonToString(evt.data.GetField("turnuserid").ToString(), "\"");
        diceNumber = int.Parse(evt.data.GetField("dicenumber").ToString());

        for (int i = 0; i < GameManager.Instance.Users.Count; i++)
        {
            if (GameManager.Instance.Users[i].userid == turnuser)
            {
                TurnId = i;
                MoveSteps = diceNumber;
                // PlayerControllers[i].DiceController.value = diceNumber; // 
                PlayerControllers[i].TurnOn();
                MoveSteps = 0;
                //break;
            }
            else
            {
                PlayerControllers[i].Dice_Init();
            }
        }
    }

    IEnumerator PlayTimer()
    {
        playTime = 120;
        
        while (true)
        {            
            playTime --;
            alreadyPlayedTimer = true;

        var threeTimesSkippedPlayers = PlayerControllers.Count(player => player.timeChance == 3);

        if (threeTimesSkippedPlayers > 0)
        {
            yield return new WaitForSeconds(1f);
            ShowRankResult("5");
        }
        
        if (playTime == 0)
        {
            print("GAME END _________");
            alreadyPlayedTimer = false; 
            GameManager.Instance.EndGame = true;
        }
            yield return new WaitForSeconds(1.0f);
        }
    }

    internal int rollEvent = 0;
    
    public void Roll_Event()
    {
        if (turnuser != GameManager.Instance.UserID)
            return;
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        data.Add("roller", turnuser);
        data.Add("dice", diceNumber.ToString());
        
        socket.Emit("REQ_ROLL_DICE", new JSONObject(data));
        _roller = GameManager.Instance.UserID;
        rollEvent++;
        Debug.Log( turnuser + " Roll Dice "+ rollEvent);
    }

    private void OnGetRollDiceResult(SocketIOEvent evt)
    {
        // if (isFromBackGround)
        // {
        //     print("BackGround Log 2");
        //     return;
        // }
        
        print($"Dice Roll Resule {evt.ToString()}");
        string roller = Global.JsonToString(evt.data.GetField("roller").ToString(), "\"");
        int dice_number = int.Parse(Global.JsonToString(evt.data.GetField("dice").ToString(), "\""));
        
        _roller = roller;
        for (int i = 0; i < GameManager.Instance.Users.Count; i++)
        {
            if (GameManager.Instance.Users[i].userid == roller)
            {
                var diceController = PlayerControllers[i].DiceController;
                
                TurnId = i;
                diceController.value = dice_number;
                diceController.Dice_Roll();
                break;
            }
        }
    }
    public void Move_StartToken_Event(int tokenIndex)
    {
        if (turnuser != GameManager.Instance.UserID)
        {
            Debug.LogError("Check turnuser logic again");
            return;
        }
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        data.Add("mover", turnuser);
        data.Add("path", tokenIndex.ToString());
        data.Add("status", "startmove");
        socket.Emit("REQ_MOVE_TOKEN", new JSONObject(data));    
    }

    public void Move_Token_Event(int tokenIndex)
    {
        if (turnuser != GameManager.Instance.UserID && TurnId != 0)
        {
            return;
        }
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        data.Add("mover", turnuser);
        data.Add("path", tokenIndex.ToString());
        data.Add("status", "pathmove");
        socket.Emit("REQ_MOVE_TOKEN", new JSONObject(data));
  
    }
    private void OnGetMoveTokenResult(SocketIOEvent evt)
    {
        // if (isFromBackGround)
        // {
        //     print("BackGround Log 3");
        //     return;
        // }
        
        print($"On Get Move Token Result {evt.ToString()}");
        string status = Global.JsonToString(evt.data.GetField("status").ToString(), "\"");
        string mover = Global.JsonToString(evt.data.GetField("mover").ToString(), "\"");
        int path = int.Parse(Global.JsonToString(evt.data.GetField("path").ToString(), "\""));
       
        for (int i = 0; i < GameManager.Instance.Users.Count; i++)
        {
            if (GameManager.Instance.Users[i].userid == mover)
            {
                if (status == "startmove")
                {
                    var playerController = PlayerControllers[i];
                    var selectedPawn = playerController.PawnsMoved[path];
                    
                    selectedPawn.OnlineStartMove();
                }
                else
                {
                    var currentPlayerController = PlayerControllers[i];
                    var pawnToMove = currentPlayerController.PawnsMoved[path];
                    var currentPath = pawnToMove.currentPath;
                    var pathControllerToClick = pawnToMove.real_paths[currentPath].GetComponent<LudoPathController>();
                    
                    pathControllerToClick.OnlineClick(pawnToMove);
                }
                break;
            }
        }
    }
    private void OnGetLeaveRoomResult(SocketIOEvent evt)
    {
        print($"Leave Game Result. {evt.ToString()}");
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            string username = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");
            string userid = Global.JsonToString(evt.data.GetField("userid").ToString(), "\"");

            if(GameManager.Instance._GamePlayType == GamePlayType.four)
            {
                for (int i = 0; i < GameManager.Instance.Users.Count; i++)
                {
                    if (GameManager.Instance.Users[i].userid == userid)
                    {
                        GameManager.Instance.Users.RemoveAt(i);
                        //PlayerControllers.RemoveAt(i);
                        print("check -----------------123123");
                        PlayerControllers[i].transform.Find("Leave").gameObject.SetActive(true);
                        PlayerControllers[i].Initialize();
                        PlayerControllers[i].Paused = true;
                        PlayerControllers[i].DiceController.OnDisable_DiceInit();
                        break;
                    }
                }
            }
            
            if(GameManager.Instance.EndGame)
                return;
            
            if(GameManager.Instance._GamePlayType == GamePlayType.two)
            {
                foreach (var user in GameManager.Instance.Users)
                {
                    if (user.userid == userid)
                    {
                        var userName = user.name;
                        var currentPlayer = PlayerControllers.FirstOrDefault(x=>x.NickNameLabel.text == userName);
                        if (currentPlayer != null)
                        {
                            // currentPlayer.Score = -10000;
                            print("log11111111111=[-10000]");
                        }
                    }
                }

                ShowRankResult("Leave Game");
            }
        }
    }
    
    public bool startedPawn;

    public async void SetStartPawn()
    {
        await Task.Delay(5000);
        startedPawn = false;
    }
    public void ChangeAutoStatus(bool isAuto)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        data.Add("user", GameManager.Instance.UserName);
        data.Add("auto", isAuto.ToString());
        socket.Emit("REQ_AUTO", new JSONObject(data));
    }
    private void OnGetAUTOResult(SocketIOEvent evt)
    {
        string username = Global.JsonToString(evt.data.GetField("user").ToString(), "\"");
        string auto = Global.JsonToString(evt.data.GetField("auto").ToString(), "\"");
        if (GameManager.Instance.UserName != username)
            return;
        for (int i = 0; i < GameManager.Instance.Users.Count; i++)
        {
            if (GameManager.Instance.Users[i].name == username)
            {
                if (auto == "True")
                {
                    PlayerControllers[i].isAUTO = true;
                }
                else
                {
                    PlayerControllers[i].isAUTO = false;
                }
                break;
            }
        }
    }
    public void GetUserInfo(string userid)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", userid);
        socket.Emit("REQ_USER_INFO", new JSONObject(data));
    }

    private void GetUserInfoResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result.Equals("success"))
        {
            string name = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");            
            string userid = Global.JsonToString(evt.data.GetField("userid").ToString(), "\"");
            string photoURL = Global.JsonToString(evt.data.GetField("photo").ToString(), "\"");
            int points = int.Parse(evt.data.GetField("points").ToString());
            int level = int.Parse(evt.data.GetField("level").ToString());
            int referral_count = int.Parse(evt.data.GetField("referral_count").ToString());

            JSONObject online_multiplayer = evt.data.GetField("online_multiplayer");
            HistoryPlay Online_Multiplayer = new HistoryPlay();
            Online_Multiplayer.played = int.Parse(online_multiplayer.GetField("played").ToString());
            Online_Multiplayer.won = int.Parse(online_multiplayer.GetField("won").ToString());

            JSONObject friend_multiplayer = evt.data.GetField("friend_multiplayer");
            HistoryPlay Friend_Multiplayer = new HistoryPlay();
            Friend_Multiplayer.played = int.Parse(friend_multiplayer.GetField("played").ToString());
            Friend_Multiplayer.won = int.Parse(friend_multiplayer.GetField("won").ToString());

            JSONObject tokens_captured = evt.data.GetField("tokens_captured");
            HistoryToken TokensCaptued = new HistoryToken();
            TokensCaptued.mine = int.Parse(tokens_captured.GetField("mine").ToString());
            TokensCaptued.opponents = int.Parse(tokens_captured.GetField("opponents").ToString());

            JSONObject won_streaks = evt.data.GetField("won_streaks");
            HistoryWonStreaks WonStreaks = new HistoryWonStreaks();
            WonStreaks.current = int.Parse(won_streaks.GetField("current").ToString());
            WonStreaks.best = int.Parse(won_streaks.GetField("best").ToString());

            for (int i = 0; i < UserDetails.Count; i++)
            {
                if (UserDetails[i].userid == userid)
                {
                    UserDetails[i].userid = userid;                    
                    UserDetails[i].photoURL = photoURL;
                    UserDetails[i].points = points;
                    UserDetails[i].level = level;
                    UserDetails[i].referral_count = referral_count;
                    UserDetails[i].online_multiplayer = Online_Multiplayer;
                    UserDetails[i].friend_multiplayer = Friend_Multiplayer;
                    UserDetails[i].tokens_captured = TokensCaptued;
                    UserDetails[i].won_streaks = WonStreaks;

                    if (photoURL != "")
                    {
                        PlayerControllers[i].Photo.GetComponent<ImageDownload>().url = photoURL;
                        PlayerControllers[i].Photo.GetComponent<ImageDownload>().enabled = true;
                    }
                    break;
                }
            }
        }
    }
    private void OnGetEndGameResult(SocketIOEvent evt)
    {
        print("----Arrived GameEnd response ----");
        GameForceEnd();
        DisconnectedPanel.SetActive(false);
        
        string outerid = Global.JsonToString(evt.data.GetField("outerid").ToString(), "\"");
        ShowRankResult("3",outerid);
        GameManager.Instance.Users.Clear();
    }
    private void OnGetExitGame(SocketIOEvent evt) 
    {
        DisconnectedPanel.SetActive(false);
        ExitGameScene();
    }
    private int GetUserIndex(int ran)
    {
            int index = 0;
            for (int i = 0; i < PlayerControllers.Count; i++)
            {
                if (ran == PlayerControllers[i].TurnId)
                {
                    index = i;
                }
            }

            return index;
    }

    private int[] _trackArray = new int[4];

    private bool _disconnectSocketCalled;

    

    private void ConnectionLeftSocket()
    {
        var data = new Dictionary<string, string>();
        data.Add("roomId", GameManager.Instance.RoomID.ToString());
        var jsonData = new JSONObject(data);
        socket.Emit("REQ_CONNECTION_LEFT",jsonData);
    }
    
    private void Update()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            // print("DisConnected Due to Network Reachability.");
            if (_disconnectSocketCalled == false)
            {
                disconnectNetwork.SetActive(true);  
                print("data add and socket called");
                ConnectionLeftSocket();
                _disconnectSocketCalled = true;
            }
            Time.timeScale = 0f;
        }
    }

    public void ShowRankResult(string log,string outerid = "")
    {
        GameEndPopup.SetActive(true);
        Debug.Log($"ShowRankResult called Log {log}");
        
        print($"Oouter Id is {outerid}");
        if(playtimeCoroutine != null)
            StopCoroutine(playtimeCoroutine);

        float rank1, rank2, rank3;
        List<float> winmoneys = new List<float>();
        
        if (playerCount > 2)
        {
            rank1 = GameManager.Instance.WinAmt_4_1;
            rank2 = -GameManager.Instance.RoomStakeMoney;
            rank3 = -GameManager.Instance.RoomStakeMoney;
            winmoneys.Add(rank1);
            winmoneys.Add(rank2);
            winmoneys.Add(rank3);
            winmoneys.Add(-GameManager.Instance.RoomStakeMoney);
        }
        else
        {
            winmoneys.Add(GameManager.Instance.RoomWinMoney);
            winmoneys.Add(-GameManager.Instance.RoomStakeMoney);
        }
        
        _scorelist.Clear();
      
        print("Show Rank Result Log 1");

        if (outerid != "")
        {
            // var exitedPlayerIndex = GameManager.Instance.Users.FindIndex(x => x.userid == outerid);
            // PlayerControllers[exitedPlayerIndex].Score = -100;
        }

        var threeTimesSkippedPlayers = PlayerControllers.Where(player => player.timeChance == 3).ToList();

        for (int i = 0; i < threeTimesSkippedPlayers.Count; i++)
        {
            threeTimesSkippedPlayers[i].Score = -100 * (i+1);
            print("log11111111111=[-100]");
        }
        
        _scorelist = PlayerControllers.Select(player => player.Score).ToList();

        _scorelist.Sort();
        _scorelist.Reverse();
            
        var myRank = -1;

        if (GameManager.Instance.Online_Bot_Mode)
        {
            for (int i = 0; i < _scorelist.Count; i++)
            {
                var currentScore = _scorelist[i];
                var currentPlayer = PlayerControllers.FirstOrDefault(x => x.Score == currentScore);

                if (GameManager.Instance._GamePlayType == GamePlayType.two)
                {
                    if (currentPlayer != null)
                    {
                        if (i == 0)
                        {
                            if (currentPlayer.Pawns.GetChild(0).GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                AddBotGameHistory(winmoneys[0],0,"Win");
                            }
                        }
                        else
                        {
                            if (currentPlayer.Pawns.GetChild(0).GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                AddBotGameHistory(0,Mathf.Abs(winmoneys[1]),"Loss");
                            }
                        }
                    }
                }
                if (GameManager.Instance._GamePlayType == GamePlayType.four)
                {
                    if (currentPlayer != null)
                    {
                        if (i == 0)
                        {
                            if (currentPlayer.Pawns.GetChild(0).GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                AddBotGameHistory(winmoneys[0],0,"Win");
                            }
                        }
                        else
                        {
                            if (currentPlayer.Pawns.GetChild(0).GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                AddBotGameHistory(0,Mathf.Abs(winmoneys[i]),"Loss");
                            }
                        }
                    }
                }
            }
        }
        for (var index = 0; index < _scorelist.Count; index++)
        {
            var obj = RankItem.transform.Find("Avatar").transform.GetChild(1).GetComponent<RankAvatars>();
            var objPhoto = RankItem.transform.Find("Avatar").transform.GetChild(1).GetComponent<UITexture>();
            var currentIndexPlayerScore = _scorelist[index];
                
            if (currentIndexPlayerScore == PlayerControllers[0].Score && _trackArray[0] == 0)
            {
                _trackArray[0] = 1;
                obj.url = GameManager.Instance.AvatarURL;
                myRank = index;
                    
                RankItem.transform.Find("Username").GetComponent<UILabel>().text = PlayerControllers[0].NickNameLabel.text;
            }
            else if (currentIndexPlayerScore == PlayerControllers[1].Score && _trackArray[1] == 0)
            {
                obj.url = "";
                objPhoto.mainTexture = GameManager.Instance._GamePlayType == GamePlayType.two ? obj.avatars[1].texture : obj.avatars[0].texture;
                _trackArray[1] = 1;
                RankItem.transform.Find("Username").GetComponent<UILabel>().text = PlayerControllers[1].NickNameLabel.text;
            }
            else if (currentIndexPlayerScore == PlayerControllers[2].Score && _trackArray[2] == 0) 
            {
                obj.url = "";
                objPhoto.mainTexture = obj.avatars[1].texture;
                _trackArray[2] = 1;
                RankItem.transform.Find("Username").GetComponent<UILabel>().text = PlayerControllers[2].NickNameLabel.text;
            }
            else if (currentIndexPlayerScore == PlayerControllers[3].Score && _trackArray[3] == 0)
            {
                obj.url = "";
                objPhoto.mainTexture = obj.avatars[2].texture;
                _trackArray[3] = 1;
                RankItem.transform.Find("Username").GetComponent<UILabel>().text = PlayerControllers[3].NickNameLabel.text;
            }

            //RankItem.transform.Find("Photo").GetComponent<UITexture>().mainTexture = PlayerControllers[GetUserIndex(Ranking[index])].Photo.mainTexture;
                
            RankItem.transform.Find("Avatar").Find("border").GetComponent<UISprite>().spriteName = index == 0 ? "winnerborder" : "avatarbordericon";
            RankItem.transform.Find("+balance").GetComponent<UILabel>().text = winmoneys[index].ToString();
            RankItem.transform.Find("Score").GetComponent<UILabel>().text = PlayerControllers[GetUserIndex(GetTurnIdWithScore(_scorelist[index]))].Score.ToString();
                
            if (GameManager.Instance._Wifi == WIFI.jackpot)
            {
                RankItem.transform.Find("+balance").GetComponent<UILabel>().text = "" + 0;
            }

            RankItem.transform.Find("badge").Find("RankNo").GetComponent<UILabel>().text = index switch
            {
                0 => "1st",
                1 => "2nd",
                2 => "3rd",
                3 => "4th",
                _ => RankItem.transform.Find("badge").Find("RankNo").GetComponent<UILabel>().text
            };

            NGUITools.AddChild(RankGrid, RankItem);
              
        }
        if (GameManager.Instance._GamePlayType == GamePlayType.two)
        {
            if (myRank == 0 && GameManager.Instance.giveUp == false)
            {
                winText.text = "You Won ";// + winmoneys[myRank].ToString();
                GameManager.Instance.Online_Multiplayer.won++;
                if (GameManager.Instance.isQuickLudoMode)
                {
                    GameManager.Instance.QuickLudoMultiplayer.won++;
                }
                int temp = int.Parse(GameManager.Instance.TwoPlayerWins);
                temp++;
                GameManager.Instance.TwoPlayerWins = temp.ToString();
                //GameManager.Instance.Points += GameManager.Instance.RoomStakeMoney;
                // GameManager.Instance.Points += winmoneys[myRank];
                GameManager.Instance.Ant += winmoneys[myRank];
                //Counting(GameManager.Instance.Points, GameManager.Instance.Points - winmoneys[i]);
                AddGameHistory(winmoneys[myRank], "Win",1);
                ReferEarningUpdater.Instance.UpdateReferEarnings(winmoneys[myRank]);
                UserDataUpdater.Instance.UpdateUserInfo();
                Firework.SetActive(true);
            }
            else if(myRank == -1)
            {
                winText.text = "Something Went Wrong.";
                Firework.SetActive(false);
            }
            else
            {
                winText.text = "You Lose";
                Firework.SetActive(false);
                AddGameHistory(0, "Lose",2);
            }
        }
        
        if ((GameManager.Instance._GamePlayType == GamePlayType.four))
        {
            if (myRank == 0)
            {
                // GameManager.Instance.Points += winmoneys[myRank];
                GameManager.Instance.Ant += winmoneys[myRank];
                //Counting(GameManager.Instance.Points, GameManager.Instance.Points - winmoneys[i]);
                AddGameHistory(winmoneys[myRank], "Win",3);
                ReferEarningUpdater.Instance.UpdateReferEarnings(winmoneys[myRank]);
                UserDataUpdater.Instance.UpdateUserInfo();
                winText.text = "You Win";// + myRank; 
                
                int temp = int.Parse(GameManager.Instance.FourPlayerWins);
                temp++;
                GameManager.Instance.FourPlayerWins = temp.ToString();
                GameManager.Instance.Online_Multiplayer.won++;
                Firework.SetActive(true);
            }
            else if(myRank == -1)
            {
                winText.text = "Something Went Wrong.";
                Firework.SetActive(false);
            }
            else
            {
                winText.text = "You Lose";
                Firework.SetActive(false);
                AddGameHistory(0, "Lose",4);
            }
        }
            
        if (RankGrid.childCount > PlayerControllers.Count)
        {
                for (int i = RankGrid.childCount - 1; i >= RankGrid.childCount / 2; i--)
                {
                    NGUITools.DestroyChildren(RankGrid.GetChild(i));
                }
        }

        UpdateJackpotInfo();
        RankGrid.GetComponent<UIGrid>().Reposition();
        Debug.Log("Inside win condition");
        StartCoroutine(StopAllPlayers());
    }
    IEnumerator StopAllPlayers()
    {
        print("----------All Play Stoped--------");
        yield return new WaitForSeconds(2.0f);
        GameEndPopup.SetActive(true);
        for (int i = 0; i < PlayerControllers.Count; i++)
        {
            PlayerControllers[i].Paused = true;
            PlayerControllers[i].isAUTO = false;
            PlayerControllers[i].DiceController.Dice_Init();
            PlayerControllers[i].DiceController.gameObject.SetActive(false);
            DisableEvents();
        }
    }
    #region UPDATE USER PROFILE
    public string ActualPoint = "";

    public void UpdateJackpotInfo()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("jackpotid", GameManager.Instance.JackpotID.ToString());
        data.Add("current", GameManager.Instance.CurrentRounds.ToString());

        for (int i = 0; i < PlayerControllers.Count; i++)
        {
            if(PlayerControllers[i].NickNameLabel.GetComponent<UILabel>().text == GameManager.Instance.UserName)
            {
                GameManager.Instance.Score = PlayerControllers[i].Score;
                break;
            }
        }

        data.Add("score", GameManager.Instance.Score.ToString());
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_UPDATE_JACKPOTLIST", jdata);
    }


    private void GetUpdateUserInfoResult(SocketIOEvent evt)
    {
        print(evt.name + " : " + evt.data);
    }
    #endregion
    
    public void CloseRankingPanel()
    {
        var animator = GameEndPopup.transform.Find("PopupAnimation").GetComponent<Animator>();
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("PopupOpen"))
            animator.Play("PopupClose");
        StartCoroutine("GoMenu");
    }
    public IEnumerator GoMenu()
    {
        if (GameManager.Instance.EnableBot == 1) 
        { 
            DisconnectedPanel.SetActive(false);
            GameManager.Instance.EndGame = true;
        }
        else GameForceEnd();
        yield return new WaitForSeconds(0.5f);
        ExitGameScene();
    }

    public void ClickExitGame()
    {
        ExitPanel.SetActive(true);
    }

    public void ClickYes()
    {
        GameManager.Instance.EndGame = true;
        if (GameManager.Instance._Wifi == WIFI.jackpot)
            UpdateJackpotInfo();
        //if (GameManager.Instance._Wifi == WIFI.vsComputer) { GameManager.Instance.EndGame = true; }
        // ExitGameScene();
        
        AddGameHistory(0,"Lose",5); 

        StartCoroutine(GoMenu());
    }

    public void ClickNo()
    {
        ExitPanel.SetActive(false);
    }

    public void ExitGameScene()
    {       
        // ClickYes(); // => Point 1
        LeaveGame();
        CancelGame();
    /*    if (Advertisements.GameManager.Instance.IsInterstitialAvailable())
        {
            adsmanager.ShowInterstitial();
        }*/
        //print("Working1");
        GameManager.Instance.isOfflineMode = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
        //print("Working2");
        //Invoke(nameof(showHomePanel), 1f);
        //print("Working3");
    }
    private void showHomePanel()
    {
        UIManager.Instance.homePanel.SetActive(true);
        UIManager.Instance.adScrollView.SetActive(true);
    }
    public void LeaveGame() // request the game end socket to server.
    {
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {           
            print("Leaving Game");
            GameManager.Instance.EndGame = true;

            Dictionary<string, string> data = new Dictionary<string, string>();
            data["roomid"] = "" + GameManager.Instance.RoomID;
            data["username"] = GameManager.Instance.UserName;
            data["userid"] = GameManager.Instance.UserID;
            socket.Emit("REQ_LEAVE_ROOM", new JSONObject(data));
        }
    }

    public void Leave()
    {
        GameManager.Instance.EndGame = true;
        GameManager.Instance.isOfflineMode = false;
        Dictionary<string, string> data = new Dictionary<string, string>();
        data["roomid"] = "" + GameManager.Instance.RoomID;
        data["username"] = GameManager.Instance.UserName;
        data["userid"] = GameManager.Instance.UserID;
        socket.Emit("REQ_LEAVE_ROOM", new JSONObject(data));
        // UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }
    
    public void LeaveGame(string name, string userid) // request the game end socket to server.
    {
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            GameManager.Instance.EndGame = true;

            if (CoroutineBgrTime != null)
                StopCoroutine(CoroutineBgrTime);
            Dictionary<string, string> data = new Dictionary<string, string>();
            data["roomid"] = "" + GameManager.Instance.RoomID;
            data["username"] = name;
            data["userid"] = userid;
            socket.Emit("REQ_LEAVE_ROOM", new JSONObject(data));
        }
    }

    public void CancelGame()
    {
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            GameManager.Instance.WonStreaks.current = 0;
            GameManager.Instance.TokensCaptued.mine += PlayerControllers[0].captured_mine;
            GameManager.Instance.TokensCaptued.opponents += PlayerControllers[0].captured_opponent;

            if (GameManager.Instance.RoomWinMoney > 0)
                GameManager.Instance.RoomWinMoney = 0;

            //UpdateUserInfo();
        }
    }
    
    public void AddBotGameHistory(float winMoney,float lossMoney,string status)
    {
        print("Add Game History Log "+ log);
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("entry", GameManager.Instance.RoomStakeMoney.ToString());    
        data.Add("win_money", winMoney.ToString());
        data.Add("loss_money", lossMoney.ToString());
        data.Add("game_status", status);
        
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_ADD_BOT_GAME_HIST", jdata);
    }

    public void AddGameHistory(float point,string status,int log)
    {
        print("Add Game History Log "+ log);
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("tournament_id", GameManager.Instance.TournamentID);
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("username", GameManager.Instance.UserName);        
        data.Add("seat_limit", playerCount.ToString());
        data.Add("gamemode", GameManager.Instance._Wifi.ToString());
        data.Add("stake_money", GameManager.Instance.RoomStakeMoney.ToString());        
        data.Add("game_status", status);
        data.Add("win_money", point.ToString());
        
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_GAME_HIST", jdata);
    }

    public void IncreaseCoin()
    {
        GameManager.Instance.Vibrating();
        CoinEffect.SetActive(false);
        CoinEffect.SetActive(true);
        Invoke("Disable_Effect", 1.0f);
    }
    void Disable_Effect()
    {
        CoinEffect.SetActive(false);
    }
    public void Counting(float target, float current)
    {
        StartCoroutine(Count((float)(target), (float)(current)));
    }
    IEnumerator Count(float target, float current)
    {
        float duration = 0.8f;
        float offset = (target - current) / duration;
        while (current < target)
        {
            current += offset * Time.deltaTime;
            MyPoints.text = ((int)current).ToString("N0");
            yield return null;
        }
        current = target;
        MyPoints.text = ((int)current).ToString("N0");
        IncreaseCoin();
    }
    #region Reconnection

    IEnumerator RequestConnect()
    {
        while (true)
        {
            if (socket.disconnected) //when detect the socket disconnect in client.
            {
                ShowWarning(); //display warning screen.
            }
            else
            {
                HidenWarning();//hide warning screen.
                
            }
            yield return null;
        }        
    }

    public void ShowWarning()
    {
        if (isConnected)
        {
            isConnected = false;
            if (GameEndPopup.activeSelf)
                return;
     
            StartCoroutine(ShowDisconnected());
        }
    }
    IEnumerator CheckOpponentConnect()
    {
        while (true)
        {
            yield return new WaitForSeconds(5.0f);
             ShowOppornentWarning();
        }
    }
    public void ShowOppornentWarning()
    {
        if (DisconnectedPanel == null)
            DisconnectedPanel = GameObject.Find("UI Root/Camera/DisconnectedPanel").gameObject;
        int i = 0;
        if (socket.disconnected == false)
        {
            for (int j = 0; j < PlayerControllers.Count; j++)
            {
                if (PlayerControllers[j].Timer.GetComponent<UISprite>().enabled == false)
                {
                    i++;
                }
            }
            if (i == PlayerControllers.Count)
            {
                if (DisconnectedPanel.activeSelf == false)
                {
                 // DisconnectedPanel.SetActive(true);
                 // DisconnectedPanel.transform.Find("MyConnectError").gameObject.SetActive(false);
                 // DisconnectedPanel.transform.Find("OpponentConnectError").gameObject.SetActive(true);
                 // Timer.gameObject.SetActive(false);
                }
            }
            else
                DisconnectedPanel.SetActive(false);
        }
        if (GameEndPopup.activeSelf)
            DisconnectedPanel.SetActive(false);
    }
    IEnumerator ShowDisconnected()
    {
        yield return null;
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
           // DisconnectedPanel.SetActive(true);
           // DisconnectedPanel.transform.Find("MyConnectError").gameObject.SetActive(true);
          //  DisconnectedPanel.transform.Find("OpponentConnectError").gameObject.SetActive(false);

            CoroutineDisconnectTime = CheckDisconnectTime();
            StartCoroutine(CoroutineDisconnectTime);
        }
    }
    

    IEnumerator CheckDisconnectTime() //this is disconnect time counter.
    {
        float estimatedTime = 0;
        string strTime = "";
        Timer.gameObject.SetActive(true);
        while (true)
        {
            yield return null;
            estimatedTime += Time.deltaTime;
            strTime = pad(Mathf.RoundToInt(estimatedTime), 2);
            Timer.text = "00:" + strTime;
            if (strTime == "59") //if timer is 60 secs, then game end.
            {
                ExitGameScene();
            }
        }
    }

    public void HidenWarning() //when reconnected it will be called
    {
        if (!isConnected)
        {
            isConnected = true;
            if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
                StartCoroutine(EmitReconnect());
        }
    }
    IEnumerator EmitReconnect()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        data.Add("username", GameManager.Instance.UserName);
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("old_socketID", socketID);
        socket.Emit("RECONNECTED", new JSONObject(data));
        yield return null;
        socketID = socket.sid;
    
    }
    
    private void StopPlay_Index(string outerid)
    {
        for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        {
            if (GameManager.Instance.Users[j].userid == outerid)
            {
                PlayerControllers[j].Stopplay();
                break;
            }
        }
    }
    private void ResumePlay_Index(string outerid)
    {
        for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        {
            if (GameManager.Instance.Users[j].userid == outerid)
            {
                PlayerControllers[j].GetComponent<LudoPlayerController>().ResumePlay();
                break;
            }
        }
    }
    private void GetReconnect(SocketIOEvent evt)
    {
        //int roomID = int.Parse(evt.data.GetField("roomid").ToString());
        //string reconnecter = Global.JsonToString(evt.data.GetField("reconnecter").ToString(), "\"");
        //string status = Global.JsonToString(evt.data.GetField("status").ToString(), "\"");
        //string mover = Global.JsonToString(evt.data.GetField("mover").ToString(), "\"");
        //string pa = Global.JsonToString(evt.data.GetField("path").ToString(), "\"");
        //if (pa == "") pa = "10";
        //int path = int.Parse(pa);
       
        //if(CoroutineDisconnectTime != null)
        //    StopCoroutine(CoroutineDisconnectTime);
        //if(GameManager.Instance.RoomID == roomID)
        //    Replay();
        //if (reconnecter == GameManager.Instance.UserID && GameManager.Instance.UserID == turnuser)
        //    return;
        //if (reconnecter != GameManager.Instance.UserID && GameManager.Instance.UserID != turnuser)
        //    return;
        
        //StartCoroutine(ContinuePlay(roomID, status, path, mover, reconnecter));
    }
    
    IEnumerator ContinuePlay(int roomID, string status, int path, string mover, string reconnecter)
    {
        yield return null;

        if (GameManager.Instance.RoomID == roomID)
        {
            if (reconnecter == GameManager.Instance.UserID && GameManager.Instance.UserID != turnuser)
            {
                if (turnuser == mover)
                {
                    int i = 0;
                    for (int j = 0; j < UserDetails.Count; j++)
                    {
                        if (UserDetails[j].userid == mover)
                        {
                            i = j;
                        }
                    }
                    if (PlayerControllers[i].DiceController.isTurn && !PlayerControllers[i].DiceController.isRolled)
                    {

                        PlayerControllers[i].DiceController.Dice_Roll();
                        yield return new WaitForSeconds(4.0f);
                        if (path != 10)
                        {
                            if (status == "startmove")
                            {
                                log.text += "@ start move after dice";
                                // PlayerControllers[i].PawnsStatic[path].GetComponent<LudoPawnController_LudoWar>().OnlineStartMove();
                                log.text += "@" + MoveSteps;

                            }
                            else if (status == "pathmove")
                            {
                                log.text += "@ path move after dice";
                                // int currentpath = PlayerControllers[i].PawnsMoved[path].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                // PlayerControllers[i].PawnsMoved[path].GetComponent<LudoPawnController_LudoWar>().real_paths[currentpath].GetComponent<LudoPathController>().OnlineClick(PlayerControllers[i].PawnsMoved[path]);

                                print("Diabled OnClick Function.");
                                
                                log.text += "@" + MoveSteps;
                            }
                        }
                    }
                    else
                    {
                        if (path != 10)
                        {
                            if (status == "startmove")
                            {
                                log.text += "@ start move";
                                // PlayerControllers[i].PawnsStatic[path].GetComponent<LudoPawnController_LudoWar>().OnlineStartMove();
                            }
                            else if (status == "pathmove")
                            {
                                print("Diabled OnClick Function.");
                                log.text += "@ path move";
                                int currentpath = PlayerControllers[i].PawnsMoved[path].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                // PlayerControllers[i].PawnsMoved[path].GetComponent<LudoPawnController_LudoWar>().real_paths[currentpath].GetComponent<LudoPathController>().OnlineClick();
                            }
                        }
                    }
                }
                else
                {

                    int i = 0;
                    for (int j = 0; j < UserDetails.Count; j++)
                    {
                        if (UserDetails[j].userid == turnuser)
                        {
                            i = j;
                        }
                    }
                    if (PlayerControllers[i].DiceController.isTurn && !PlayerControllers[i].DiceController.isRolled)
                    {
                        PlayerControllers[i].DiceController.Dice_Roll();
                    }
                }
            }
            else if (reconnecter != GameManager.Instance.UserID && GameManager.Instance.UserID== turnuser)
            {

            }
        }
    }

    #endregion
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (GameManager.Instance._Wifi != WIFI.online && GameManager.Instance.isQuickLudoMode == false)
        {
            print("Going inside Return");
            return;
        }
        
        Debug.Log($"Game is in paused state : {pauseStatus}");
        isPaused = pauseStatus;
        DelegateGoingBackGround.Invoke();
        if (isPaused)
        {
            var data = new Dictionary<string, string>();
            data.Add("roomid", GameManager.Instance.RoomID.ToString());
            data.Add("outerName", GameManager.Instance.UserName);
            data.Add("outerID", GameManager.Instance.UserID);
            data.Add("Timer", GameManager.Instance.Timer.ToString());
            socket.Emit("REQ_PAUSE", new JSONObject(data));
            PauseTime();
            
        }
        else
        {
            var data = new Dictionary<string, string>();
            data.Add("roomid", GameManager.Instance.RoomID.ToString());
            data.Add("outerName", GameManager.Instance.UserName);
            data.Add("outerID", GameManager.Instance.UserID);
            
            socket.Emit("REQ_RESUME", new JSONObject(data));
            SetIsBackGround();
            // RestartTime();
        }
    }


    public void showOuters(string outerid)
    {
        for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        {
            if (GameManager.Instance.Users[j].userid == outerid)
            {
                PlayerControllers[j].GetComponent<LudoPlayerController>().ShowOut();
                break;
            }
        }
    }
    public IEnumerator hidenOuters(string outerid)
    {
        yield return new WaitForSeconds(1f);

        var outerUserIndex = GameManager.Instance.Users.FindIndex(x => x.userid == outerid);
        PlayerControllers[outerUserIndex].GetComponent<LudoPlayerController>().HidenOut();
        
        // for (int j = 0; j < GameManager.Instance.Users.Count; j++)
        // {
        //     if (GameManager.Instance.Users[j].userid == outerid)
        //     {
        //         PlayerControllers[j].GetComponent<LudoPlayerController>().HidenOut();
        //         break;
        //     }
        // }
    }

    public bool isFromBackGround;

    private async void SetIsBackGround()
    {
        isFromBackGround = true;
        await Task.Delay(1500);
        isFromBackGround = false;
    }
    
    private void GetPausedResult(SocketIOEvent evt)
    {
        Debug.Log("Pause Event Result " + evt);
        int roomID = int.Parse(Global.JsonToString(evt.data.GetField("roomid").ToString(), "\""));
        
        if (GameManager.Instance.RoomID == roomID)
        {
            outerid = Global.JsonToString(evt.data.GetField("outerid").ToString(), "\"");
            outerName = Global.JsonToString(evt.data.GetField("outerName").ToString(), "\"");
            print(outerName + " are now background status -------------");
            showOuters(outerid);
            
           
        }
    }
    DateTime before;


    public void PauseTime()
    {
        before = DateTime.Now;
    }

    private void RestartTime()
    {
        var now = DateTime.Now;
        var timeToReduce = (now - before).TotalSeconds;
        var allPlayers = GameManager.Instance.Users;
        var currentPlayerUserId = GameManager.Instance.UserID;

        var currentPlayerIndex = allPlayers.FindIndex(player => player.userid == currentPlayerUserId);
        var currenPlayerController = PlayerControllers[currentPlayerIndex];
        var timerTimeToReduce = 1f / 25f * (float)timeToReduce;
        
        playTime -= (int)timeToReduce;
        currenPlayerController.Timer.fillAmount -= timerTimeToReduce;
    }
    IEnumerator CheckBackgroundTime() //this is disconnect time counter.
    {
        print("CheckBackground time ----- ");
        float estimatedTime = 0;
        string strTime = "";
        Timer.text = "";
        Timer.gameObject.SetActive(true);
        while (true)
        {
            yield return null;
            estimatedTime += Time.deltaTime;
            print($"Game Estimate time is {estimatedTime}");
            strTime = pad(Mathf.RoundToInt(estimatedTime), 2);
            Timer.text = "00:" + strTime;
            if (strTime == "60") //if timer is 60 secs, then game end.
            {
                //ExitGameScene();
                LeaveGame(outerName, outerid);
                CancelGame();
                break;
            }
        }
    }

    private void GetResumedResult(SocketIOEvent evt)
    {
        string outerID = Global.JsonToString(evt.data.GetField("outerID").ToString(), "\"");
        StartCoroutine(hidenOuters(outerID));
       
        string roomid = Global.JsonToString(evt.data.GetField("roomid").ToString(), "\"");
        string turnId =  Global.JsonToString(evt.data.GetField("turnUser").ToString(), "\"");

        var data = new Dictionary<string, string>();
        data.Add("roomId",GameManager.Instance.RoomID.ToString());

        var jsonObject = new JSONObject(data);
        socket.Emit("REQ_GET_DELAYEDTIME",jsonObject);
        outerid = "";
        outerName = "";

         turnuser = Global.JsonToString(evt.data.GetField("turnUser").ToString(), "\"");
        // diceNumber = int.Parse(Global.JsonToString(evt.data.GetField("dice").ToString(), "\""));
         var allusers = evt.data.GetField("allusers");
         for (var i = 0; i < allusers.Count; i++)
         {
             var jsonItem = allusers[i];
             var id = Global.JsonToString(jsonItem.GetField("userid").ToString(), "\"");
             var timeChance = Global.JsonToString(jsonItem.GetField("timechance").ToString(), "\"");
             var moved = Global.JsonToString(jsonItem.GetField("moved").ToString(), "\"");
             var pawnMoved = new string[] { };
             if (moved.Length > 0) pawnMoved = moved.Split(',');

             var allGameUsers = GameManager.Instance.Users;
             var currentPlayerIndex = allGameUsers.FindIndex(x => x.userid == id);

             if (currentPlayerIndex != -1)
             {
                 var playerController = PlayerControllers[currentPlayerIndex];
                 var playerPawns = playerController.PawnsMoved;

                 playerController.timeChance = int.Parse(timeChance);
                 playerController.TimerCheck1();

                 for (var index = 0; index < playerPawns.Count; index++)
                 {
                     var pawn = playerPawns[index];
                     var oldCurrentPath = pawn.currentPath;
                     var newCurrentPath = int.Parse(pawnMoved[index]);
                     var difference = newCurrentPath - oldCurrentPath;

                     if (difference != 0 && outerID == GameManager.Instance.UserID)
                     {
                         playerController.Score += difference;
                         playerController.lbScore.text = PlayerControllers[currentPlayerIndex].Score.ToString();
                         
                         if (pawn.currentPath >= 0)
                             pawn.real_paths[pawn.currentPath].GetComponent<LudoPathController>().Pawns.Remove(pawn);
                         pawn.currentPath = newCurrentPath;
                         pawn.DirectMove();
                     }
                 }
             }
             print($"Resumed Result is {turnuser}");
         }
    }
    
    public void GameForceEnd()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomid", GameManager.Instance.RoomID.ToString());
        socket.Emit("Game_Fore_End", new JSONObject(data));
        DisconnectedPanel.SetActive(false);
    }

    string pad(int n, int width)
    {
        string n_s = n.ToString();

        if (n_s.Length >= width)
            return n_s;
        else
        {
            string a = "";
            for (int i = 0; i < width - n_s.Length; i++)
            {
                a += "0";
            }
            a += n_s;
            return a;
        }
    }
    
    public void Click_PrizePool()
    {
        prizeTrans.parent.Find("EntryFee").Find("value").GetComponent<UILabel>().text = "₹ " + GameManager.Instance.RoomStakeMoney.ToString();
        for (int i = 0; i < playerCount; i++)
        {
            GameObject temp = Instantiate(prizeItem, prizeTrans);
            temp.transform.Find("Rankno").GetComponent<UILabel>().text = "Rank " + (i + 1);
            if(playerCount == 2)
            {
                switch (i)
                {
                    case 0:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + GameManager.Instance.RoomWinMoney.ToString();
                        break;
                    case 1:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + "0";
                        break;
                }                
            }
            if (playerCount == 4)
            {
                switch (i)
                {
                    case 0:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + GameManager.Instance.WinAmt_4_1.ToString();
                        break;
                    case 1:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + GameManager.Instance.WinAmt_4_2.ToString() ;
                        break;
                    case 2:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + GameManager.Instance.WinAmt_4_3.ToString();
                        break;
                    case 3:
                        temp.transform.Find("prize").GetComponent<UILabel>().text = "₹ " + "0";
                        break;
                }
            }
        }
        prizeTrans.GetComponent<UIGrid>().enabled = true;
        prizeDistribution.SetActive(true);
    }
    public void Click_Gotit()
    {
        for (int i = 0; i < prizeTrans.childCount; i++)
            Destroy(prizeTrans.GetChild(i).gameObject);
        prizeDistribution.SetActive(false);
    }
}
[Serializable]
public class UserDetail
{
    public string username = "";    
    public string userid = "";
    public string photoURL = "";
    public int points;
    public int level;
    public int referral_count;
    public HistoryPlay online_multiplayer = new HistoryPlay();
    public HistoryPlay friend_multiplayer = new HistoryPlay();
    public HistoryToken tokens_captured = new HistoryToken();
    public HistoryWonStreaks won_streaks = new HistoryWonStreaks();
}
public enum GameMode
{
    classic, quick, arrow
}

public enum GameType
{
    solo, team
}

public enum GamePlayType
{
    two = 2, three = 3, four = 4, five = 5, six = 6
}

public enum PlayerType //player selection of pawn colour can be changed here and also the sequence of colours 
{
    blue = 1, red=2, green=3, yellow=4, purple=5, orange=6
}