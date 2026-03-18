using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    private SocketIOComponent socket;
    public MenuManager Menumanager;
    public LoginManager loginManager;
    public SearchUserManager SManager;
    public MultiplayerModeSettings MMS;
    public GameObject SharePanel;
    public PlayWithFriendsManager PrivateRoomManager;
    public ContestManager Contestmanager;    
    public UILabel MyPoints;
    public Transform tournamTrans, onePlayers, oneVSonePlayers, threewinnersPlayers, twoWinnersPlayers, jackpotTrans;
    public GameObject tournamItem, jackpotItem, roomLobbyPanel, jackpotPanel, waitTimerPanel;
    public UIButton gotoHomeBtn;
    private int no_of_players = 0;
    public Toggle previousToggle;
    public bool isSinglePlayerMode = false;//in 4 player mode
    public bool isQuickLudoMode = false;
    public string usUsedString = "";
    public bool isOfflineMode = false;
    
    public Coroutine startOTPTimer;
    public Text MyText;
    private int timer = 60;
    public string userphone;
    public GameObject verifyMobilePanel;
    public GameObject walletPanel;
    public Text verificationCode;
    public Text otptimer;
    public Text title;
    public Button getOTP;
    public InputField inputPhone;
    private bool clickedOnClose = false;
    public GameObject[] grid;
    public GameObject ScrollResetObject;
    public Button testButton;

    public GameObject searchingScreen;

    public static RoomManager Instance;

    [FormerlySerializedAs("twoPlayerGames")] public Transform twoPlayerGrid;
    [FormerlySerializedAs("fourPlayerGames")] public Transform fourPlayerGrids;

    private void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("REQ_CREATE_ROOM_RESULT", OnGetCreateRoomResult);
        socket.On("REQ_CHECK_ROOMS_RESULT", OnGetCheckRoomsResult);
        socket.On("REQ_ENTER_ROOM_RESULT", OnGetEnterRoomResult);
        socket.On("REQ_USERLIST_ROOM_RESULT", OnGetUserListResult);
        socket.On("REQ_LEAVE_ROOM_RESULT", OnGetLeaveRoomResult);
        socket.On("GET_USERINFO_RESULT", GetUserInfoResult);
        socket.On("REQ_UPDATE_USERINFO_RESULT", GetUpdateUserInfoResult);
        socket.On("REQ_ROOM_INFO_RESULT", OnGetRoomInfoResult);
        //socket.On("REQ_RANK_LIST_RESULT", OnGetRankListResult);
        socket.On("REQ_JOIN_ROOM_RESULT", OnGetJoinRoomResult);
        socket.On("REQ_TOURNAMENT_RESULT", OnGetTournamentResult);
        socket.On("REQ_JACKPOT_RESULT", OnGetJackpotResult);
        socket.On("REQ_JOIN_JACKPOT_RESULT", OnGetJackpotListResult);
        socket.On("REQ_JACKPOT_CHECK_RESULT", OnGetCheckJackpotResult);
        socket.On("REQ_CHECK_JACKPOT_RESULT", OnGetCheckJackpotEntry);
        socket.On("REQ_TOURNAMENT_MEMBERS", OnGetTournamentMemebers);
        socket.On("REQ_CLICKED_TM_MEMBER", OnClickedTournamentMemebers);
        socket.On("GAME_END", OnGetEndGameResult);


        GameManager.Instance.RoomID = 0;
        GameManager.Instance.PrivateRoomId = string.Empty;
        GameManager.Instance.RoomStakeMoney = 0;
        GameManager.Instance.RoomWinMoney = 0;
        GameManager.Instance.isCreateRoom = false;
        GameManager.Instance.Users.Clear();

        // Invoke(nameof(GeneratePlayOnlinePanel),2f);
        
        // Invoke(nameof(CallEvent),5f);
    }

    public void AddPhoneNumber()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        
        print($"User Name is {GameManager.Instance.UserName}");
        print($"Phone Number is {inputPhone.text}");
        
        data.Add("username",GameManager.Instance.UserName);
        data.Add("phone", inputPhone.text);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_ADD_PHONE", jdata);
        
        print("Adding phone number.");
    }

    private void CallEvent()
    { 
        socket.Emit("REQ_TOURNAMENT");
    }
    public void PlayOnline()
    {
        // socket.Emit("REQ_TOURNAMENT");
    }

    public void DestroyPrefabs()
    {
        // for (int i = 0; i < tournamTrans.childCount; i++)
        // {
        //     Destroy(tournamTrans.GetChild(i).gameObject);
        // }
    }
    

    private void OnDestroy()
    {
        socket.Off("REQ_CREATE_ROOM_RESULT", OnGetCreateRoomResult);
        socket.Off("REQ_CHECK_ROOMS_RESULT", OnGetCheckRoomsResult);
        socket.Off("REQ_ENTER_ROOM_RESULT", OnGetEnterRoomResult);
        socket.Off("REQ_USERLIST_ROOM_RESULT", OnGetUserListResult);
        socket.Off("REQ_LEAVE_ROOM_RESULT", OnGetLeaveRoomResult);
        socket.Off("GET_USERINFO_RESULT", GetUserInfoResult);
        socket.Off("REQ_UPDATE_USERINFO_RESULT", GetUpdateUserInfoResult);
        socket.Off("REQ_ROOM_INFO_RESULT", OnGetRoomInfoResult);
        //socket.Off("REQ_RANK_LIST_RESULT", OnGetRankListResult); 
        socket.Off("REQ_JOIN_ROOM_RESULT", OnGetJoinRoomResult);
        socket.Off("REQ_TOURNAMENT_RESULT", OnGetTournamentResult);
        socket.Off("REQ_JACKPOT_RESULT", OnGetJackpotResult);
        socket.Off("REQ_JOIN_JACKPOT_RESULT", OnGetJackpotListResult);
        socket.Off("REQ_JACKPOT_CHECK_RESULT", OnGetCheckJackpotResult);
        socket.Off("REQ_CHECK_JACKPOT_RESULT", OnGetCheckJackpotEntry);
        socket.Off("REQ_TOURNAMENT_MEMBERS", OnGetTournamentMemebers);
        socket.Off("REQ_CLICKED_TM_MEMBER", OnClickedTournamentMemebers);
        socket.Off("GAME_END", OnGetEndGameResult);
    }


    private void OnGetEndGameResult(SocketIOEvent evt)
    {
        print("----Arrived Opponent Disconnect response ----");       

        if (waitTimerPanel.activeSelf)
        {
            waitTimerPanel.SetActive(false);
            GameManager.Instance.EnableStartGame = false;
            GameManager.Instance.JoinTM = false;
            Menumanager.On_MessagePanel("Opponent disconnected. \nPlease join in another tournament");
            joinSprite.SetActive(false);
            gotoHomeBtn.gameObject.SetActive(true);
            GameManager.Instance.Users.Clear();
            LeaveRoom();
            return;
        }            

        GameManager.Instance.EnableStartGame = false;
        LeaveRoom();
        GameManager.Instance.Users.Clear();
    }

    private DateTime JanFirst1970 = new DateTime(1970, 1, 1);
    public long getTime()
    {
        return (long)((DateTime.Now.ToUniversalTime() - JanFirst1970).TotalMilliseconds + 0.5);
    }

    private void GeneratePlayOnlinePanel()
    {
        // socket.Emit("REQ_TOURNAMENT");
    }

    public void OnPlayOnlineRoom(int joinedPlayers)
    {
        no_of_players = joinedPlayers;
        //loginManager.loading.SetActive(true);
        GameManager.Instance._Wifi = WIFI.online;
        // socket.Emit("REQ_TOURNAMENT");

        // Menumanager.GetComponent<UICamera>().enabled = false;
        if (joinedPlayers == 4)
        {
            var obj = ScrollResetObject.gameObject.transform.localPosition;
            obj =new Vector3(obj.x, 318f, obj.z);
            ScrollResetObject.gameObject.transform.localPosition = obj;
            ScrollResetObject.GetComponent<UIPanel>().clipOffset = new Vector2(ScrollResetObject.GetComponent<UIPanel>().clipOffset.x, -186f);
        }

        foreach (Transform item in tournamTrans)
        {
            var bet = item.GetComponent<TournamentManager>();

            if (bet.playerCount == no_of_players)
            {
                bet.gameObject.SetActive(true);
            }
            else
            {
                bet.gameObject.SetActive(false);
                //Destroy(item);
            }
        }
        
    }

    private JSONObject jsonArrayTournaments;
    private int tournamLeangth = 0;
    
    private int _numberOfPlayer;
    private GameObject Temp;

    private void SetTournamentsStatic()
    {
        SocketIOEvent evt = null;

        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");        
        //jsonArrayTournaments.Clear();
        jsonArrayTournaments = evt.data.GetField("tournaments");        
        if (result == "success")
        {
            int count = int.Parse(evt.data.GetField("tournam_length").ToString());
            //no_of_players = playerCount;
            //Debug.Log("Playercount : " + no_of_players);
            tournamLeangth = count;
            string strTIDs = "";
            //Menumanager.On_GetTournaments();

            Debug.Log("Count is" + count);

            // UIManager.Instance.gameConfigurationScreens[0].gameObject.SetActive(true);

            tournamTrans.transform.localPosition = Vector3.zero;
            //StopAllCoroutines();
            // foreach (Transform item in tournamTrans)
            // {
            //     Destroy(item.gameObject);
            // }

            for (int i = 0; i < count; i++)
            {
                string players = Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_player"].ToString(), "\"");
                //if (_numberOfPlayer != int.Parse(players)) return;

                int interval = int.Parse(evt.data.GetField("tournaments")[i]["tournament_interval"].ToString());
                int playerCount = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_player"].ToString(), "\""));
                Debug.Log("number of players : " + playerCount);
              
                    Temp = Instantiate(tournamItem, twoPlayerGrid);//tournament list instantiated from here
                    Temp.name = i.ToString();
                    int tournament_id = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["id"].ToString(), "\""));
                    long createdTime = long.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["created_at"].ToString(), "\""));
                    long serverTime = long.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["server_time"].ToString(), "\""));
                    int deltaTime = (int)(getTime() / 1000 - serverTime);
                    createdTime -= deltaTime;
                    Debug.Log("Interval is : " + interval);
                    int remainingTime = (int)(getTime() / 1000 - createdTime);

                    remainingTime = interval - remainingTime % interval;
                remainingTime = 10;
                Debug.Log("getTime = " + getTime() + " remaining time = " + remainingTime );
                if(Temp == null)
                {
                    print("Temp is null");
                }
                Text timerText = Temp.transform.GetChild(3).GetComponent<Text>();
                GameManager.Instance.EnableStartGame = false;

                    // StartCoroutine(StartTimer(remainingTime, interval));
                    
                //Debug.Log("hello =222222222222222=====123555" + GameManager.Instance.EnableStartGame);
                //Debug.Log("chirag =======>" + remainingTime + "=======>" + timerText + "======>" + interval);

                  
                    string tmTitle = Global.JsonToString(evt.data.GetField("tournaments")[i]["title"].ToString(), "\"");
                    int bid_amount = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["bid_amount"].ToString(), "\""));
                    string winners = Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_winner"].ToString(), "\"");
                    string wining_two = Global.JsonToString(evt.data.GetField("tournaments")[i]["two_player_winning"].ToString(), "\"");
                    string wining_four_1 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_1"].ToString(), "\"");
                    string wining_four_2 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_2"].ToString(), "\"");
                    string wining_four_3 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_3"].ToString(), "\"");
                    string winnings = "";
                    int prizepool = bid_amount * playerCount;
                    int actualwin = prizepool - ((prizepool * GameManager.Instance.Commission) / 100);
                    //int _actualwinamount = int.Parse(wining_two) - actualwin;
                    wining_two =  actualwin.ToString();
                    strTIDs += tournament_id + ",";

                    //Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "₹ " + bid_amount.ToString();                
                    //Temp.transform.Find("title").GetComponent<UILabel>().text = tmTitle;

                    //if (GameManager.Instance.JoinTM && GameManager.Instance.TournamentID == tournament_id.ToString())
                    //{
                    //    Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "joined";
                    //    Temp.transform.Find("Joined").gameObject.SetActive(true);
                    //}

                    //if (wining_four_1 == "0")
                    //{
                    //    winnings = wining_two.ToString();
                    //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_two.ToString();
                    //}
                    //else
                    //{
                    //    winnings = wining_four_1.ToString();
                    //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_four_1.ToString();
                    //}
                    var tempComponent = Temp.GetComponent<TournamentManager>();
                    tempComponent.tournamentID = tournament_id.ToString();
                    tempComponent.refreshTime = createdTime.ToString();
                    tempComponent.refreshInterval = interval.ToString();
                    tempComponent.players = players;
                    tempComponent.winners = winners;
                    tempComponent.entry = bid_amount.ToString();
                    tempComponent.win = winnings;
                    tempComponent.win_2 = wining_two;
                    tempComponent.win_4_1 = wining_four_1;
                    tempComponent.win_4_2 = wining_four_2;
                    tempComponent.win_4_3 = wining_four_3;
                    //Temp.GetComponent<Toggle>().group = tournamTrans.GetComponent<ToggleGroup>();
                    Temp.transform.Find("ValueBG").transform.Find("ValueTxt").GetComponent<UILabel>().text = wining_two;
                    Temp.transform.Find("EntryTxt").GetComponent<UILabel>().text = "Entry: " + bid_amount.ToString();
                    //GameObject.Find("Main").transform.GetChild(i).transform.Find("Text (Legacy)").GetComponent<Text>().text = players;
                    //Debug.Log("number of players required are : " + players);
                    Debug.Log("interval is : " + interval);
                    
                //int playerCount = int.Parse(evt.data.GetField("tournaments")[i]["no_of_player"].ToString());
                //Debug.Log("Playercount is : " + playerCount);
                //if (interval == 0)
                //    continue;
                Debug.Log("Input assigned from button : " + no_of_players);
                tempComponent.playerCount = playerCount;
                if (playerCount == 4)
                {
                    bid[i] = bid_amount;
                    Temp.transform.SetParent(fourPlayerGrids);
                    // Temp.SetActive(false);
                    // Destroy(Temp);
                    
                    StartCoroutine(SetGrid());
                }
                else if (playerCount == 2)
                {
                    Temp.transform.SetParent(twoPlayerGrid);
                    // Temp.SetActive(false);
                    // Destroy(Temp);
                    StartCoroutine(SetGrid());
                }

                if (isSinglePlayerMode == true && bid_amount >= 500)
                {
                    Temp.SetActive(false);
                    StartCoroutine(SetGrid());
                }
                
                //Temp.SetActive(true);

            }

            StartCoroutine(SetGrid());
            //grid.GetComponent<UICenterOnChild>().enabled = true;
            Ad.SetActive(false);
            GetTotalTournamentMemebers(strTIDs);
            //tournamTrans.GetComponent<UIGrid>().enabled = true;

            //   roomLobbyPanel.SetActive(true); // Changed Panel with main panel.
        }
        else
        {
            Menumanager.On_MessagePanel("Sorry ! \r\n No Created Tournaments now");
        }
        loginManager.loading.SetActive(false);
    }
    private void OnGetTournamentResult(SocketIOEvent evt = null)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");        
        //jsonArrayTournaments.Clear();
        jsonArrayTournaments = evt.data.GetField("tournaments");        
        if (result == "success")
        {
            int count = int.Parse(evt.data.GetField("tournam_length").ToString());
            //no_of_players = playerCount;
            //Debug.Log("Playercount : " + no_of_players);
            tournamLeangth = count;
            string strTIDs = "";
            //Menumanager.On_GetTournaments();

            Debug.Log("Count is" + count);

            // UIManager.Instance.gameConfigurationScreens[0].gameObject.SetActive(true);

            tournamTrans.transform.localPosition = Vector3.zero;
            //StopAllCoroutines();
            // foreach (Transform item in tournamTrans)
            // {
            //     Destroy(item.gameObject);
            // }

            for (int i = 0; i < count; i++)
            {
                string players = Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_player"].ToString(), "\"");
                //if (_numberOfPlayer != int.Parse(players)) return;

                int interval = int.Parse(evt.data.GetField("tournaments")[i]["tournament_interval"].ToString());
                int playerCount = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_player"].ToString(), "\""));
                Debug.Log("number of players : " + playerCount);
              
                    Temp = Instantiate(tournamItem, twoPlayerGrid);//tournament list instantiated from here
                    Temp.name = i.ToString();
                    int tournament_id = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["id"].ToString(), "\""));
                    long createdTime = long.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["created_at"].ToString(), "\""));
                    long serverTime = long.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["server_time"].ToString(), "\""));
                    int deltaTime = (int)(getTime() / 1000 - serverTime);
                    createdTime -= deltaTime;
                    Debug.Log("Interval is : " + interval);
                    int remainingTime = (int)(getTime() / 1000 - createdTime);

                    remainingTime = interval - remainingTime % interval;
                remainingTime = 10;
                Debug.Log("getTime = " + getTime() + " remaining time = " + remainingTime );
                if(Temp == null)
                {
                    print("Temp is null");
                }
                Text timerText = Temp.transform.GetChild(3).GetComponent<Text>();
                GameManager.Instance.EnableStartGame = false;

                    // StartCoroutine(StartTimer(remainingTime, interval));
                    
                //Debug.Log("hello =222222222222222=====123555" + GameManager.Instance.EnableStartGame);
                //Debug.Log("chirag =======>" + remainingTime + "=======>" + timerText + "======>" + interval);

                  
                    string tmTitle = Global.JsonToString(evt.data.GetField("tournaments")[i]["title"].ToString(), "\"");
                    int bid_amount = int.Parse(Global.JsonToString(evt.data.GetField("tournaments")[i]["bid_amount"].ToString(), "\""));
                    string winners = Global.JsonToString(evt.data.GetField("tournaments")[i]["no_of_winner"].ToString(), "\"");
                    string wining_two = Global.JsonToString(evt.data.GetField("tournaments")[i]["two_player_winning"].ToString(), "\"");
                    string wining_four_1 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_1"].ToString(), "\"");
                    string wining_four_2 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_2"].ToString(), "\"");
                    string wining_four_3 = Global.JsonToString(evt.data.GetField("tournaments")[i]["four_player_winning_3"].ToString(), "\"");
                    string winnings = "";
                    int prizepool = bid_amount * playerCount;
                    int actualwin = prizepool - ((prizepool * GameManager.Instance.Commission) / 100);
                    //int _actualwinamount = int.Parse(wining_two) - actualwin;
                    wining_two =  actualwin.ToString();
                    strTIDs += tournament_id + ",";

                    //Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "₹ " + bid_amount.ToString();                
                    //Temp.transform.Find("title").GetComponent<UILabel>().text = tmTitle;

                    //if (GameManager.Instance.JoinTM && GameManager.Instance.TournamentID == tournament_id.ToString())
                    //{
                    //    Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "joined";
                    //    Temp.transform.Find("Joined").gameObject.SetActive(true);
                    //}

                    //if (wining_four_1 == "0")
                    //{
                    //    winnings = wining_two.ToString();
                    //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_two.ToString();
                    //}
                    //else
                    //{
                    //    winnings = wining_four_1.ToString();
                    //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_four_1.ToString();
                    //}
                    var tempComponent = Temp.GetComponent<TournamentManager>();
                    tempComponent.tournamentID = tournament_id.ToString();
                    tempComponent.refreshTime = createdTime.ToString();
                    tempComponent.refreshInterval = interval.ToString();
                    tempComponent.players = players;
                    tempComponent.winners = winners;
                    tempComponent.entry = bid_amount.ToString();
                    tempComponent.win = winnings;
                    tempComponent.win_2 = wining_two;
                    tempComponent.win_4_1 = wining_four_1;
                    tempComponent.win_4_2 = wining_four_2;
                    tempComponent.win_4_3 = wining_four_3;
                    //Temp.GetComponent<Toggle>().group = tournamTrans.GetComponent<ToggleGroup>();
                    Temp.transform.Find("ValueBG").transform.Find("ValueTxt").GetComponent<UILabel>().text = wining_two;
                    Temp.transform.Find("EntryTxt").GetComponent<UILabel>().text = "Entry: " + bid_amount.ToString();
                    //GameObject.Find("Main").transform.GetChild(i).transform.Find("Text (Legacy)").GetComponent<Text>().text = players;
                    //Debug.Log("number of players required are : " + players);
                    Debug.Log("interval is : " + interval);
                    
                //int playerCount = int.Parse(evt.data.GetField("tournaments")[i]["no_of_player"].ToString());
                //Debug.Log("Playercount is : " + playerCount);
                //if (interval == 0)
                //    continue;
                Debug.Log("Input assigned from button : " + no_of_players);
                tempComponent.playerCount = playerCount;
                if (playerCount == 4)
                {
                    bid[i] = bid_amount;
                    Temp.transform.SetParent(fourPlayerGrids);
                    // Temp.SetActive(false);
                    // Destroy(Temp);
                    
                    StartCoroutine(SetGrid());
                }
                else if (playerCount == 2)
                {
                    Temp.transform.SetParent(twoPlayerGrid);
                    // Temp.SetActive(false);
                    // Destroy(Temp);
                    StartCoroutine(SetGrid());
                }

                if (isSinglePlayerMode == true && bid_amount >= 500)
                {
                    Temp.SetActive(false);
                    StartCoroutine(SetGrid());
                }
                
                //Temp.SetActive(true);

            }

            StartCoroutine(SetGrid());
            //grid.GetComponent<UICenterOnChild>().enabled = true;
            Ad.SetActive(false);
            GetTotalTournamentMemebers(strTIDs);
            //tournamTrans.GetComponent<UIGrid>().enabled = true;

            //   roomLobbyPanel.SetActive(true); // Changed Panel with main panel.
        }
        else
        {
            Menumanager.On_MessagePanel("Sorry ! \r\n No Created Tournaments now");
        }
        loginManager.loading.SetActive(false);
    }

    public void GetTwoPlayerList()
    {
        twoPlayerGrid.gameObject.SetActive(true);
        fourPlayerGrids.gameObject.SetActive(false);
    }

    public void GetFourPlayerList()
    {
        SetTeamMatches();
        twoPlayerGrid.gameObject.SetActive(false);
        fourPlayerGrids.gameObject.SetActive(true);
        StartCoroutine(SetGrid());
    }

    private int[] bid =  new int[100];
    void SetTeamMatches()
    {
        
        for (int i = 0; i < fourPlayerGrids.transform.childCount; i++)
        {
            var tempComponent = fourPlayerGrids.GetChild(i).gameObject.GetComponent<TournamentManager>();
            if (GameManager.Instance.isQuickLudoMode == false)
            {
                
                    if (int.Parse(tempComponent.entry) > 300 && GameManager.Instance._GameType == GameType.solo)
                    {
                        fourPlayerGrids.GetChild(i).gameObject.SetActive(false);
                    }
                    else if (GameManager.Instance._GameType == GameType.team)
                    {
                        fourPlayerGrids.GetChild(i).gameObject.SetActive(true);
                    }
                

            }
            else if (GameManager.Instance.isQuickLudoMode == true)
            {
                fourPlayerGrids.GetChild(i).gameObject.SetActive(true);
            }
        }
    }
    IEnumerator SetGrid()
    {
        yield return new WaitForSeconds(1f);
        foreach (var item in grid)
        {
            item.GetComponent<UIGrid>().enabled = true; 
        }
        
    }

    

    public void SinglePlayerButton()
    {
        isSinglePlayerMode = true;
    }
    
    public void SinglePlayerModeButton()
    {
        GameManager.Instance._GameType = GameType.solo;
    }

    public void TeamUpModeButton()
    {
        isSinglePlayerMode = false;
        GameManager.Instance._GameType = GameType.team;
    }

    public void FourPlayerModeSolo()
    {
        isSinglePlayerMode = true;
    }

    public void QuickLudoMode()
    {
        var obj = ScrollResetObject.gameObject.transform.localPosition;
        obj =new Vector3(obj.x, 333, obj.z);
        ScrollResetObject.gameObject.transform.localPosition = obj;
        ScrollResetObject.GetComponent<UIPanel>().clipOffset = new Vector2(ScrollResetObject.GetComponent<UIPanel>().clipOffset.x, -200f);
        GameManager.Instance.isQuickLudoMode = true;
    }
    
    public void NotQuickLudoMode()
    {
        GameManager.Instance.isQuickLudoMode = false;
    }
    
    public void OfflineMode()
    {
        isOfflineMode = true;
    }

    public void OfflineModeClosed()
    {
        isOfflineMode = false;
    }
    
    public GameObject Ad;
    public void RefreshTournamentList(GameObject obj)
    {
        switch (obj.name)
        {
            case "all":
                ResetTournament("all");
                break;
            case "1":
                ResetTournament("1Player");
                break;
            case "1v1":
                ResetTournament("1v1");
                break;
            case "3":
                ResetTournament("3Winners");
                break;
            case "2":
                ResetTournament("2Winners");
                break;
        }
    }

    private void ResetTournament(string filterKey)
    {
        //for (int i = 0; i < tournamTrans.childCount; i++)
        //    Destroy(tournamTrans.GetChild(i).gameObject);

        //string strTIDs = "";
        if(filterKey == "all")
        {
            if(onePlayers.childCount > 0)
            {
                for (int i = 0; i < onePlayers.childCount; i++)
                {
                    print("aaa");
                    onePlayers.GetChild(i).SetParent(tournamTrans);
                }
            }
            if (oneVSonePlayers.childCount > 0)
            {
                for (int i = 0; i < oneVSonePlayers.childCount; i++)
                {
                    oneVSonePlayers.GetChild(i).SetParent(tournamTrans);
                }
            }
            if (threewinnersPlayers.childCount > 0)
            {
                for (int i = 0; i < threewinnersPlayers.childCount; i++)
                {
                    threewinnersPlayers.GetChild(i).SetParent(tournamTrans);
                }
            }
            if (twoWinnersPlayers.childCount > 0)
            {
                for (int i = 0; i < twoWinnersPlayers.childCount; i++)
                {
                    twoWinnersPlayers.GetChild(i).SetParent(tournamTrans);
                }
            }
            tournamTrans.GetComponent<UIGrid>().Reposition();
        }
        else if(filterKey == "1Player")
        {
            if (tournamTrans.childCount > 0)
            {
                for (int i = 0; i < tournamTrans.childCount; i++)
                {
                    if (tournamTrans.GetChild(i).GetComponent<TournamentManager>().winners == "1")
                    {
                        tournamTrans.GetChild(i).SetParent(onePlayers);
                    }
                }
                onePlayers.GetComponent<UIGrid>().Reposition();
            }
        }
        else if (filterKey == "1v1")
        {
            if (tournamTrans.childCount > 0)
            {
                for (int i = 0; i < tournamTrans.childCount; i++)
                {
                    if (tournamTrans.GetChild(i).transform.Find("title").GetComponent<UILabel>().text == "1 VS 1")
                    {
                        tournamTrans.GetChild(i).SetParent(oneVSonePlayers);
                    }
                }
                oneVSonePlayers.GetComponent<UIGrid>().Reposition();
            }
        }
        else if (filterKey == "3Winners")
        {
            if (tournamTrans.childCount > 0)
            {
                for (int i = 0; i < tournamTrans.childCount; i++)
                {
                    if (tournamTrans.GetChild(i).GetComponent<TournamentManager>().winners == "3")
                    {
                        tournamTrans.GetChild(i).SetParent(threewinnersPlayers);
                    }
                }
                threewinnersPlayers.GetComponent<UIGrid>().Reposition();
            }
        }
        else if (filterKey == "2Winners")
        {
            if (tournamTrans.childCount > 0)
            {
                for (int i = 0; i < tournamTrans.childCount; i++)
                {
                    if (tournamTrans.GetChild(i).GetComponent<TournamentManager>().winners == "2")
                    {
                        tournamTrans.GetChild(i).SetParent(twoWinnersPlayers);
                    }
                }
                twoWinnersPlayers.GetComponent<UIGrid>().Reposition();
            }
        }
        
        //for (int i = 0; i < tournamLeangth; i++)
        //{
        //    int interval = int.Parse(jsonArrayTournaments[i]["tournament_interval"].ToString());

        //    if (interval == 0)
        //        continue;

        //    string winners = Global.JsonToString(jsonArrayTournaments[i]["no_of_winner"].ToString(), "\"");
        //    string tmTitle = Global.JsonToString(jsonArrayTournaments[i]["title"].ToString(), "\"");
        //    switch (filterKey)
        //    {
        //        case "all":
        //            break;
        //        case "1Player":
        //            if(winners != "1")
        //                continue;
        //            break;
        //        case "1v1":
        //            if (tmTitle != "1 VS 1")
        //                continue;
        //            break;
        //        case "3Winners":
        //            if (winners != "3")
        //                continue;
        //            break;
        //        case "2Winners":
        //            if (winners != "2")
        //                continue;
        //            break;
        //    }
           
            //GameObject Temp = Instantiate(tournamItem, tournamTrans);
            //Temp.name = i.ToString();
            //int tournament_id = int.Parse(Global.JsonToString(jsonArrayTournaments[i]["id"].ToString(), "\""));
            //long createdTime = long.Parse(Global.JsonToString(jsonArrayTournaments[i]["created_at"].ToString(), "\""));
            //long serverTime = long.Parse(Global.JsonToString(jsonArrayTournaments[i]["server_time"].ToString(), "\""));
            //int deltaTime = (int)(getTime() / 1000 - serverTime);
            //createdTime -= deltaTime;
            //int remainingTime = (int)(getTime() / 1000 - createdTime);
            //remainingTime = interval - remainingTime % interval;
            //UILabel timerText = Temp.transform.Find("title").Find("timer").GetComponent<UILabel>();
            //GameManager.Instance.EnableStartGame = false;
            //Debug.Log("hello <<<<<<<<<<<<======123555" + GameManager.Instance.EnableStartGame);
            //Debug.Log("chirag <<<<<<<<<<<=======>" + remainingTime + "=======>" + timerText + "======>" + interval);
            //StartCoroutine(StartTimer(remainingTime, timerText, interval));

            
            //int bid_amount = int.Parse(Global.JsonToString(jsonArrayTournaments[i]["bid_amount"].ToString(), "\""));
            //string players = Global.JsonToString(jsonArrayTournaments[i]["no_of_player"].ToString(), "\"");
            
            //string wining_two = Global.JsonToString(jsonArrayTournaments[i]["two_player_winning"].ToString(), "\"");
            //string wining_four_1 = Global.JsonToString(jsonArrayTournaments[i]["four_player_winning_1"].ToString(), "\"");
            //string wining_four_2 = Global.JsonToString(jsonArrayTournaments[i]["four_player_winning_2"].ToString(), "\"");
            //string wining_four_3 = Global.JsonToString(jsonArrayTournaments[i]["four_player_winning_3"].ToString(), "\"");
            //string winnings = "";

            //strTIDs += tournament_id + ",";

            //Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "₹ " + bid_amount.ToString();
            //Temp.transform.Find("title").GetComponent<UILabel>().text = tmTitle;

            //if (GameManager.Instance.JoinTM && GameManager.Instance.TournamentID == tournament_id.ToString())
            //{
            //    Temp.transform.Find("Entry").Find("value").GetComponent<UILabel>().text = "joined";
            //    Temp.transform.Find("Joined").gameObject.SetActive(true);
            //}

            //if (wining_four_1 == "0")
            //{
            //    winnings = wining_two.ToString();
            //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_two.ToString();
            //}
            //else
            //{
            //    winnings = wining_four_1.ToString();
            //    Temp.transform.Find("title").Find("Prize").GetComponent<UILabel>().text = "₹ " + wining_four_1.ToString();
            //}

            //Temp.GetComponent<TournamentManager>().tournamentID = tournament_id.ToString();
            //Temp.GetComponent<TournamentManager>().refreshTime = createdTime.ToString();
            //Temp.GetComponent<TournamentManager>().refreshInterval = interval.ToString();
            //Temp.GetComponent<TournamentManager>().players = players;
            //Temp.GetComponent<TournamentManager>().winners = winners;
            //Temp.GetComponent<TournamentManager>().entry = bid_amount.ToString();
            //Temp.GetComponent<TournamentManager>().win = winnings;
            //Temp.GetComponent<TournamentManager>().win_2 = wining_two;
            //Temp.GetComponent<TournamentManager>().win_4_1 = wining_four_1;
            //Temp.GetComponent<TournamentManager>().win_4_2 = wining_four_2;
            //Temp.GetComponent<TournamentManager>().win_4_3 = wining_four_3;
            
        //}

        //GetTotalTournamentMemebers(strTIDs);
        //tournamTrans.GetComponent<UIGrid>().enabled = true;
        //roomLobbyPanel.SetActive(true);
        //loginManager.loading.SetActive(false);
    }

    private void GetTotalTournamentMemebers(string strTIDs)
    {
        print("strTIDs >> " + strTIDs);
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("tournament_ids", strTIDs);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_TOURNAMENT_MEMBERS", jdata);
    }


    private void OnGetTournamentMemebers(SocketIOEvent evt)
    {
        Debug.Log("OnGetTournamentMemebers");
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            int count = int.Parse(evt.data.GetField("length").ToString());
            for (int i = 0; i < count; i++)
            {
                string  tournament_id = Global.JsonToString(evt.data.GetField("members")[i]["key"].ToString(), "\"");
                string joinmemeber = evt.data.GetField("members")[i]["play_count"].ToString();

                for (int j = 0; j < tournamTrans.childCount; j++)
                {
                    if(tournamTrans.GetChild(j).GetComponent<TournamentManager>().tournamentID == tournament_id)
                    {
                        tournamTrans.GetChild(j).Find("title").Find("joinmemebers").GetComponent<UILabel>().text = joinmemeber + " joined";
                    }
                }
            }
        }
        else
        {
            
        }
    }

    public void GetClickedTournamentMembers(string tournament_id)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("tournament_id", tournament_id);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_CLICK_TOURNAMENT_MEMBER", jdata);
    }


    private void OnClickedTournamentMemebers(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
              //  Debug.Log("OnClickedTournamentMemebers-");
        if (result == "success")
        {
            for (int j = 0; j < tournamTrans.childCount; j++)
            {
                // string tournament_id = Global.JsonToString(evt.data.GetField("tournament_id").ToString(), "\"");
                // string joinmemeber = evt.data.GetField("members").ToString();
                // if (tournamTrans.GetChild(j).GetComponent<TournamentManager>().tournamentID == tournament_id)
                // {
                //     //tournamTrans.GetChild(j).Find("title").Find("joinmemebers").GetComponent<UILabel>().text = joinmemeber + " joined";
                //     break;
                // }
            }
        }
        else
        {

        }
    }


    public void OnPlayJackPot()
    {
        //loginManager.loading.SetActive(true);        
        socket.Emit("REQ_JACKPOT");
    }
    
    private void OnGetJackpotResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            int count = int.Parse(evt.data.GetField("jackpot_length").ToString());

            for (int i = 0; i < count; i++)
            {
                GameObject Temp = Instantiate(jackpotItem, jackpotTrans);
                Temp.name = i.ToString();
                int jackpot_id = int.Parse(Global.JsonToString(evt.data.GetField("jackpots")[i]["id"].ToString(), "\""));
                int jackpot_entry = int.Parse(Global.JsonToString(evt.data.GetField("jackpots")[i]["jackpot_entry"].ToString(), "\""));
                int number_of_game = int.Parse(Global.JsonToString(evt.data.GetField("jackpots")[i]["number_of_game"].ToString(), "\""));

                int winnings = jackpot_entry * number_of_game * (100 - GameManager.Instance.Commission) / 100;

                Temp.transform.Find("title").Find("label").GetComponent<UILabel>().text = "Jackpot- " + jackpot_id.ToString();
                Temp.transform.Find("entry").GetComponent<UILabel>().text = "₹ " + jackpot_entry.ToString();
                Temp.transform.Find("total").GetComponent<UILabel>().text = number_of_game.ToString();
                Temp.transform.Find("current").GetComponent<UILabel>().text = "0";

                Temp.GetComponent<JackpotManager>().jackpotID = jackpot_id.ToString();
                Temp.GetComponent<JackpotManager>().entry = jackpot_entry.ToString();
                Temp.GetComponent<JackpotManager>().totalRound = number_of_game.ToString();
                Temp.GetComponent<JackpotManager>().winnings = winnings.ToString();
                Temp.GetComponent<JackpotManager>().currentRound = "0";
            }

            Check_JackpotStatus();
        }
        else
        {
            Menumanager.On_MessagePanel("Sorry ! \r\n No Created Jackpots now");
        }
    }

    private void Check_JackpotStatus(bool paramsetting = false)
    {        
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_JACKPOT_STATUS", jdata);
    }

    private void OnGetCheckJackpotResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            print("------------ JackpotCheckResult -------------" + evt.data.ToString());
            int  count = int.Parse(evt.data.GetField("length").ToString());
            for (int i = 0; i < count; i++)
            {
                int jackpot_id = int.Parse(Global.JsonToString(evt.data.GetField("myJackpot")[i]["jackpotid"].ToString(), "\""));
                int current = int.Parse(Global.JsonToString(evt.data.GetField("myJackpot")[i]["current"].ToString(), "\""));
                int total = int.Parse(Global.JsonToString(evt.data.GetField("myJackpot")[i]["total"].ToString(), "\""));
                if (current > total)
                    current = total;
                for (int j = 0; j < jackpotTrans.childCount; j++)
                {
                    string id = jackpotTrans.GetChild(j).GetComponent<JackpotManager>().jackpotID;
                    if (jackpot_id == int.Parse(id))
                    {
                        jackpotTrans.GetChild(j).GetComponent<JackpotManager>().currentRound = current.ToString();
                        jackpotTrans.GetChild(j).Find("progress").GetComponent<UISprite>().fillAmount = (float)current / (float)total;
                        jackpotTrans.GetChild(j).Find("total").GetComponent<UILabel>().text = total.ToString();
                        jackpotTrans.GetChild(j).Find("current").GetComponent<UILabel>().text = current.ToString();
                        jackpotTrans.GetChild(j).Find("Join").gameObject.SetActive(false);
                        jackpotTrans.GetChild(j).Find("Play").gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {

        }

        jackpotTrans.GetComponent<UIGrid>().enabled = true;
        jackpotPanel.SetActive(true);
        loginManager.loading.SetActive(false);
    }

    public void Join_Jackpots()
    {
        print("----- request join Jackpot -----");
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("username", GameManager.Instance.UserName);
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("JackpotID", GameManager.Instance.JackpotID.ToString());
        data.Add("Entry", GameManager.Instance.JackpotEntry.ToString());
        data.Add("Current", GameManager.Instance.CurrentRounds.ToString());
        data.Add("Total", GameManager.Instance.TotalRounds.ToString());
        data.Add("Score", GameManager.Instance.Score.ToString());
        data.Add("Winnings", GameManager.Instance.Ant.ToString());
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_JOIN_JACKPOT", jdata);
    }

    private void OnGetCheckJackpotEntry(SocketIOEvent evt)
    {
        Menumanager.On_MessagePanel("Not enough money");
    }

    private void OnGetJackpotListResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            Menumanager.On_MessagePanel("You already joined in this Jackpot");
        }
        else
        {
            Menumanager.On_MessagePanel("You Joined in Jackpot- " + Global.JsonToString(evt.data.GetField("jackpotid").ToString(), "\""));
            string jackpotid = Global.JsonToString(evt.data.GetField("jackpotid").ToString(), "\"");
            for (int i = 0; i < jackpotTrans.childCount; i++)
            {
                if(jackpotTrans.GetChild(i).GetComponent<JackpotManager>().jackpotID == jackpotid)
                {
                    jackpotTrans.GetChild(i).Find("Join").gameObject.SetActive(false);
                    jackpotTrans.GetChild(i).Find("Play").gameObject.SetActive(true);
                    break;
                }
            }
        }

        loginManager.loading.SetActive(false);
    }


    public Coroutine[] timerCorutines;
    public void GotoHome()
    {
        for (int i = 0; i < tournamTrans.childCount; i++)
            Destroy(tournamTrans.GetChild(i).gameObject);
        for (int j = 0; j < jackpotTrans.childCount; j++)
            Destroy(jackpotTrans.GetChild(j).gameObject);
        Ad.SetActive(true);
    }


    public void BeginTimer()
    {
        print("Timer Started");
        GameManager.Instance.cancelgame = false;
        int remainingTime = 60;
        int interval = 60;

        StartCoroutine(StartTimer(remainingTime, interval));
    }

    public Coroutine routine;

    private IEnumerator StartTimer(int remainingTime, int interval)
    { 
        ShowSearchingPanel(); 
        
        while (true)
        {
            remainingTime--;

            if (GameManager.Instance.cancelgame)
            {
                break;
            }
            // int minutes = remainingTime / 60;
            // int seconds = remainingTime % 60;
            // string minuteText = "";
            // string secondText = "";
            // if (minutes < 10)
            //     minuteText = "0" + minutes.ToString();
            // else
            // {
            //     minuteText = minutes.ToString();
            // }

            // timerText.text = minuteText + "m " + secondText + "s";
            // timerText.text = secondText + "s";

            // if (timerText.transform.parent.GetComponent<Toggle>().isOn)
            // {
            //     Debug.Log("Remaining time is : " + remainingTime);
            // }

            if (remainingTime < 61)
            {
                if (GameManager.Instance.EnableBot == 0 && GameManager.Instance.EnableStartGame == false)
                {
                
                }
                else if (GameManager.Instance.JoinTM && GameManager.Instance._Wifi != WIFI.jackpot /*&& timerText != null && timerText.transform.parent.GetComponent<Toggle>().isOn*/) //GameManager.Instance.JoinTM == true
                {
                    Menumanager.searchingText.text = "Waiting for Opponent " + remainingTime + "s"; 
                }
                //if (GameManager.Instance.JoinTM == true && GameManager.Instance.EnableStartGame == false && GameManager.Instance._Wifi != WIFI.jackpot && 
                //    timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf)
                //{
                //    //LeaveRoom();
                //    waitTimerPanel.SetActive(true);
                //    waitTimerPanel.transform.Find("timeValue").GetComponent<UILabel>().text = secondText;
                //    GameManager.Instance._Wifi = WIFI.vsComputer;
                //    GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                //    GameManager.Instance.Online_Bot_Mode = true;
                //    //SceneManager.LoadScene("GameScene");
                //    NGUIDebug.Log("enable start " + false);
                //}
            }

            if (remainingTime == 0)
            {
                remainingTime = interval;

                if (GameManager.Instance.JoinTM  && GameManager.Instance.EnableStartGame &&
                    GameManager.Instance._Wifi != WIFI.jackpot)
                    // && timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf/*timerText.transform.parent.parent.Find("Entry").Find("value").GetComponent<UILabel>().text == "joined"*/)
                {
                    MMS.OnStartGame("Log 4");
                }

                if (!GameManager.Instance.EnableStartGame && GameManager.Instance.JoinTM &&  GameManager.Instance._Wifi != WIFI.jackpot) //&&//  timerText.transform.parent.parent.Find("Joined").gameObject.activeSelf)
                {
                    Debug.Log("Match with bot began");
                    GameManager.Instance.JoinTM = false;
                    gotoHomeBtn.gameObject.SetActive(true);
                    GameManager.Instance.BotRandom = UnityEngine.Random.Range(0, 2);

                    LeaveRoom();
                    GameManager.Instance._Wifi = WIFI.vsComputer;
                    GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                    GameManager.Instance.Online_Bot_Mode = true;
                    if (GameManager.Instance.EnableBot == 1 && GameManager.Instance._GamePlayType != GamePlayType.four && GameManager.Instance.isQuickLudoMode == false)
                    {
                        GameManager.Instance._Wifi = WIFI.vsComputer;
                        GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                        GameManager.Instance.Online_Bot_Mode = true;
                        int[] randomInts = GetRandomInt(4, 0, 20);
                        string BotName = "";
                        for (int i = 0; i < randomInts.Length; i++)
                        {
                            BotName = SManager.randomNames[randomInts[i]];
                            GameManager.Instance.playerNames[i] = SManager.randomNames[randomInts[i]];
                        }

                        GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                        GameManager.Instance.Points -= GameManager.Instance.RoomStakeMoney;
                        UserDataUpdater.Instance.UpdateUserInfo();
                        UserInfo info = new UserInfo();
                        info.name = BotName;
                        info.userid = "_BOT4524";
                        info.points = 150;
                        info.level = 5;
                        GameManager.Instance.Users.Add(info);
                        SceneManager.LoadScene("GameScene");
                    }

                    if (GameManager.Instance._Wifi != WIFI.vsComputer)
                    {
                        Menumanager.On_MessagePanel("No any player online yet.");
                    }
                }
            }
            yield return new WaitForSeconds(1.0f);
        }
    }

    private void ShowSearchingPanel()
    {
        UIManager.Instance.gameSelectionCanvas.SetActive(false);
        UIManager.Instance.gameConfigurationScreens[0].SetActive(false);
        // waitTimerPanel.SetActive(true);
        // waitTimerPanel.transform.Find("timeValue").GetComponent<UILabel>().text = secondText;
        Menumanager.searchingPlayersPanel.SetActive(true);
        UIManager.Instance.homePanel.SetActive(false);
    }
    private int[] GetRandomInt(int length, int min, int max)
    {
        int[] randArray = new int[length];
        bool isSame;
        for (int i = 0; i < length; ++i)
        {
            while (true)
            {
                randArray[i] = UnityEngine.Random.Range(min, max);
                isSame = false;
                for (int j = 0; j < i; ++j)
                {
                    if (randArray[j] == randArray[i])
                    {
                        isSame = true;
                        break;
                    }
                }
                if (!isSame)
                    break;
            }
        }
        return randArray;
    }
    private void OnGetJoinRoomResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");

        print("Current Room info is " + evt.data);

        if(result == "failed")
        {
            Debug.Log("no money 2");
            Debug.Log("Not-3");
            Debug.Log("no money 4");
            Menumanager.On_MessagePanel("Not enough money!");
        }
    }

    public void CreateRoom()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("username", GameManager.Instance.UserName);
        string room_title = "";
        if (GameManager.Instance._Wifi == WIFI.online)
            room_title = GameManager.Instance.UserName + " has set a challenge";
        else if (GameManager.Instance._Wifi == WIFI.privateRoom)
        {
            int myRandomNo = UnityEngine.Random.Range(1000000, 9999999);
            room_title = myRandomNo.ToString();
            GameManager.Instance.PrivateRoomId = room_title;
        }
        data.Add("refresh_time", GameManager.Instance.refreshTime);
        data.Add("refresh_interval", GameManager.Instance.refreshInterval);
        data.Add("room_title", room_title);
        data.Add("seat_limit", ((int)GameManager.Instance._GamePlayType).ToString());
        data.Add("status", "ready");
        data.Add("game_mode", GameManager.Instance.isQuickLudoMode ? "quickLudo" : "classic");
        data.Add("wifi_mode", GameManager.Instance._Wifi.ToString()) ;
        data.Add("stake_money", GameManager.Instance.RoomStakeMoney.ToString());
        data.Add("win_money", GameManager.Instance.RoomWinMoney.ToString());
        data.Add("tournament_id", GameManager.Instance.TournamentID);
        data.Add("jackpot_id",GameManager.Instance.JackpotID.ToString());
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_CREATE_ROOM", jdata);
    }

    private void OnGetCreateRoomResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            print("Room Created.");
            int roomID = int.Parse(evt.data.GetField("roomID").ToString());
            GameManager.Instance.RoomID = roomID;
            if (GameManager.Instance._Wifi == WIFI.online)
            {                
                //SManager.gameObject.SetActive(true);
                Join_Room();
            }
            else if(GameManager.Instance._Wifi == WIFI.jackpot)
            {
                GameManager.Instance.JoinedJackpot = true;
                SManager.gameObject.SetActive(true);
                Join_Room();
            }
            else if (GameManager.Instance._Wifi == WIFI.privateRoom)
            {
                GameManager.Instance.isCreateRoom = true;
                GameManager.Instance.PrivateRoomId += roomID.ToString();
                SManager.gameObject.SetActive(true);
                Join_Room();
                //SharePanel.SetActive(true);
            }
        }
        else
        {
            Debug.Log("Not-2");
            Debug.Log("no money 5");
            Menumanager.On_MessagePanel("Not enough coins");
            gotoHomeBtn.gameObject.SetActive(true);
            //MMS.gameObject.SetActive(true);
        }
    }
    public void Join_Room()
    {
        print("Joining Room.");
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("username", GameManager.Instance.UserName);
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("stake_money", GameManager.Instance.RoomStakeMoney.ToString());
        data.Add("roomID", GameManager.Instance.RoomID.ToString());
        data.Add("photo", GameManager.Instance.AvatarURL.ToString());
        data.Add("jackpot_id", GameManager.Instance.JackpotID.ToString());
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_JOIN_ROOM", jdata);
    }

    private void OnGetEnterRoomResult(SocketIOEvent evt)
    {
        print($"Joined Room {evt.ToString()}");
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        
        if (result == "success")
        {
            if (GameManager.Instance.Points >= GameManager.Instance.RoomStakeMoney)
            {
                GameManager.Instance.Points -= GameManager.Instance.RoomStakeMoney;
            }
            else
            {
                GameManager.Instance.Ant -= GameManager.Instance.RoomStakeMoney;
            }
           
            GameManager.Instance.EnableStartGame = true;
            print("Enrty Charged");
            UserDataUpdater.Instance.UpdateUserInfo();

            if(GameManager.Instance._Wifi == WIFI.jackpot)
            {
                GameManager.Instance.JoinedJackpot = true;
                SManager.searching = true;
                SManager.gameObject.SetActive(true);
            }
            else if (GameManager.Instance._Wifi == WIFI.privateRoom)
            {
                SManager.searching = true;
                SManager.gameObject.SetActive(true);
                if (PrivateRoomManager.gameObject.activeSelf)
                    PrivateRoomManager.gameObject.SetActive(false);
            }
        }
        // else
        // {
        //     print("You can't enter room because you are in this room");
        //     Menumanager.On_MessagePanel("You can't enter room \r\n because you are in this room");
        //     gotoHomeBtn.gameObject.SetActive(true);
        // }
    }
    


    public List<string> players = new List<string>();
    public List<string> playerPhotos = new List<string>();
    public UILabel joinText;
    public GameObject joinSprite;
    public UILabel joinedtimerText;
    private void OnGetUserListResult(SocketIOEvent evt)
    {        
        int roomid = int.Parse(Global.JsonToString(evt.data.GetField("roomid").ToString(), "\""));

        if (roomid == GameManager.Instance.RoomID)
        {
            JSONObject UserArray = evt.data.GetField("userlist");
            
            if (UserArray == null)
                return;

            players.Clear(); 
            playerPhotos.Clear();
            GameManager.Instance.Users.Clear();

            for (int i = 0; i < UserArray.Count; i++)
            {
                JSONObject jsonItem = UserArray[i];
                string username = Global.JsonToString(jsonItem.GetField("username").ToString(), "\"");
                string photourl = Global.JsonToString(jsonItem.GetField("photo").ToString(), "\"");
                string userid = Global.JsonToString(jsonItem.GetField("userid").ToString(), "\"");
                int points = int.Parse(Global.JsonToString(jsonItem.GetField("points").ToString(), "\""));
                int level = int.Parse(Global.JsonToString(jsonItem.GetField("level").ToString(), "\""));
                if (!GameManager.Instance.UserName.Equals(username))
                {
                    players.Add(username);
                    playerPhotos.Add(photourl);
                }
                UserInfo info = new UserInfo();
                info.name = username;
                info.userid = userid;
                info.points = points;
                info.level = level;
                info.photourl = photourl;
                GameManager.Instance.Users.Add(info);
            }
            if (GameManager.Instance._Wifi == WIFI.online)
            {
                GameManager.Instance.JoinTM = true;
                //joinText.text = "joined";
               // joinSprite.SetActive(true);
            }

            if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
            {
                if (players.Count == (int)GameManager.Instance._GamePlayType - 1)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        StartCoroutine(match_player(i));
                    }
                }
            }
        }
    }

    IEnumerator match_player(int i)
    {
        yield return new WaitForSeconds(1.0f);
        print("name ------- " + players[i] + " photo url  ------------ " + playerPhotos[i]);
        SManager.OnFindPlayer(i, players[i], playerPhotos[i]);
        // GameManager.Instance.EnableStartGame = true;
    }

    public void LeaveRoom()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data["userid"] = "" + GameManager.Instance.UserID;
        data["roomid"] = "" + GameManager.Instance.RoomID;
        data["username"] = GameManager.Instance.UserName;
        socket.Emit("REQ_LEAVE_ROOM", new JSONObject(data));
    }
    private void OnGetLeaveRoomResult(SocketIOEvent evt)
    {
        string username = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");
        string message = Global.JsonToString(evt.data.GetField("message").ToString(), "\"");
    
        if (players.Contains(username))
        {
            int index = players.IndexOf(username);
            players.RemoveAt(index); playerPhotos.RemoveAt(index);
            if(SManager.gameObject.activeSelf)
                SManager.OnLeavePlayer(index);
        }

        if(GameManager.Instance.JoinedJackpot)
            GameManager.Instance.JoinedJackpot = false;
    }
    public void RequestRoomInfo()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("roomID", GameManager.Instance.RoomID.ToString());
        JSONObject jdata = new JSONObject(data);
     
        socket.Emit("REQ_ROOM_INFO", jdata);
    }
    private void OnGetRoomInfoResult(SocketIOEvent evt)
    {
        int playercount = int.Parse(evt.data.GetField("seatlimit").ToString());
        if (playercount == 0)
            return;
        string gamemode = Global.JsonToString(evt.data.GetField("gamemode").ToString(), "\"");
        if (gamemode == "classic")
            GameManager.Instance._GameMode = GameMode.classic;
        else if (gamemode == "arrow") {
            GameManager.Instance._GameMode = GameMode.arrow;
        }
        else if(gamemode == "quick")
            GameManager.Instance._GameMode = GameMode.quick;

        GameManager.Instance.RoomStakeMoney = int.Parse(Global.JsonToString(evt.data.GetField("stakemoney").ToString(), "\""));
        GameManager.Instance.RoomWinMoney = int.Parse(Global.JsonToString(evt.data.GetField("winmoney").ToString(), "\""));
        
        Debug.Log("GameManager.Instance.RoomWinMoney : " + GameManager.Instance.RoomWinMoney + " data : " + evt.data);

        if(playercount == 2)
        {            
            GameManager.Instance._GamePlayType = GamePlayType.two;
        }           

        if (playercount == 4)
        {
            print("44444444444444444444");
            GameManager.Instance._GamePlayType = GamePlayType.four;
        }
            

        PrivateRoomManager.joinStart();
    }
    public void Request_RankList(string type)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("rank_type", type);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_RANK_LIST", jdata);
    }

    //private void OnGetRankListResult(SocketIOEvent evt)
    //{
    //    string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
    //    if (result.Equals("success"))
    //    {
    //        JSONObject UserArray = evt.data.GetField("users");
    //        if (UserArray == null)
    //            return;
    //        Contestmanager.InitUI(UserArray);
    //    }
    //}
    
    public void AddGameHistory(int point, string status)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();

        data.Add("userid", GameManager.Instance.UserID);
        data.Add("username", GameManager.Instance.UserName);        
        data.Add("seat_limit", GameManager.Instance._GamePlayType.ToString());
        data.Add("gamemode", GameManager.Instance._Wifi.ToString());
        data.Add("stake_money", GameManager.Instance.RoomStakeMoney.ToString());
        data.Add("game_status", status);
        data.Add("win_money", point.ToString());

        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_GAME_HIST", jdata);
    }



    #region GET USERINFO
    public void GetUserInfo(string username)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("username", username);
        socket.Emit("REQ_USER_INFO", new JSONObject(data));
    }

    private void GetUserInfoResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result.Equals("success"))
        {
            string name = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");
            string photoURL = Global.JsonToString(evt.data.GetField("photo").ToString(), "\"");
            int points = int.Parse(Global.JsonToString(evt.data.GetField("points").ToString(), "\""));
            int level = int.Parse(Global.JsonToString(evt.data.GetField("level").ToString(), "\""));
            int referralCount = int.Parse(Global.JsonToString(evt.data.GetField("referral_count").ToString(), "\""));
        }
    }
    #endregion

    #region UPDATE USER PROFILE

    public string ActualWinPoint = "";
    public string ActualPoint = "";

    private void GetUpdateUserInfoResult(SocketIOEvent evt)
    {
        
    }
    #endregion

    #region Match Way

    public void Check_Match_Way()
    {
        int val = (int)(GameManager.Instance._GamePlayType);
        Dictionary<string, string> data = new Dictionary<string, string>();
        // data.Add("refresh_time", GameManager.Instance.refreshTime);
        // data.Add("refresh_interval", GameManager.Instance.refreshInterval);
        data.Add("seat_limit", val.ToString());
        data.Add("game_mode", GameManager.Instance.isQuickLudoMode ? "quickLudo" : "classic");
        print($"Game Mode is {GameManager.Instance._GameMode}");
        data.Add("wifi_mode", GameManager.Instance._Wifi.ToString());
        data.Add("stake_money", GameManager.Instance.RoomStakeMoney.ToString());
        data.Add("win_money", GameManager.Instance.RoomWinMoney.ToString());
        data.Add("jackpot_id", GameManager.Instance.JackpotID.ToString());
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_CHECK_ROOMS", jdata);
    }
    private void OnGetCheckRoomsResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            Debug.Log("room id assigned");
            int roomID = int.Parse(evt.data.GetField("roomID").ToString());
            GameManager.Instance.RoomID = roomID;
            //if (GameManager.Instance._GamePlayType == GamePlayType.four)
                //SManager.gameObject.SetActive(true);
            Join_Room();
        }
        else if(result == "failed")
        {
            Debug.Log("creating room");
            CreateRoom();
        }
        // else if(result == "timeout")
        // {
        //     print("now you should wait for refresh time");
        //     Menumanager.On_MessagePanel("You should wait for next \r\n refresh time.");
        //     gotoHomeBtn.gameObject.SetActive(true);
        // }
    }
    public string _PlayerNumbers;
    public void SetNoOfPlayers(string _number)
    {
        _PlayerNumbers = _number;
    }

    public void TwoPlayerMode()
    {
        //var obj= ScrollResetObject.GetComponent<UIPanel>().clipOffset.y;

        var obj = ScrollResetObject.gameObject.transform.localPosition;
        obj =new Vector3(obj.x, 335f, obj.z);
        ScrollResetObject.gameObject.transform.localPosition = obj;
        ScrollResetObject.GetComponent<UIPanel>().clipOffset = new Vector2(ScrollResetObject.GetComponent<UIPanel>().clipOffset.x, -188f);
        
        
        GameManager.Instance._GamePlayType = GamePlayType.two;
    }

    public void FourPlayerMode()
    {
        var obj = ScrollResetObject.gameObject.transform.localPosition;
        obj =new Vector3(obj.x, 318f, obj.z);
        ScrollResetObject.gameObject.transform.localPosition = obj;
        ScrollResetObject.GetComponent<UIPanel>().clipOffset = new Vector2(ScrollResetObject.GetComponent<UIPanel>().clipOffset.x, -186f);
        GameManager.Instance._GamePlayType = GamePlayType.four;
    }
    public void PassNPlayButton()
    {
        StartCoroutine(OfflineGame(_PlayerNumbers));
    }
    
    public void OnColourSelectionForPassNPlay()
    {
        
        GameManager.Instance.playerColors = new int[6] { 2, 3, 4, 1, 5, 6 };
        GameManager.Instance.boardFormat = string.Format("Board 1");
    }
    
    public IEnumerator OfflineGame(string playersRequired)
    {
        //new bool
        switch (playersRequired)
        {
            case "2":
                GameManager.Instance._GamePlayType = GamePlayType.two;
                break;
            case "4":
                GameManager.Instance._GamePlayType = GamePlayType.four;
                break;
        }
        //print("remainingTime ---- " + remainingTime);
        while (true)
        {   
            //else
            //    timerText.color = new Color32(255, 255, 255, 255);

            //if (remainingTime == 0)
            //{
                //remainingTime = inerval;

                ////Debug.Log("hello ======123555" + GameManager.Instance.EnableStartGame);
                    Debug.Log("Match with bot began");
                    GameManager.Instance.JoinTM = false;
                    //joinText.text = "joined";
                    //  joinSprite.SetActive(false);
                    gotoHomeBtn.gameObject.SetActive(true);
                    Debug.Log("hello ======123555");
                    GameManager.Instance.BotRandom = UnityEngine.Random.Range(0, 2);
                    LeaveRoom();
                    GameManager.Instance.isOfflineMode = true;
                    //{
                    //    LeaveRoom();
                    //    GameManager.Instance._Wifi = WIFI.vsComputer;
                    //    GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                    //    GameManager.Instance.Online_Bot_Mode = true;
                    if (GameManager.Instance.EnableBot == 1)
                    {
                        GameManager.Instance._Wifi = WIFI.vsComputer;
                        GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                        GameManager.Instance.Online_Bot_Mode = true;
                        int[] randomInts = GetRandomInt(4, 0, 20);
                        string BotName = "";
                        for (int i = 0; i < randomInts.Length; i++)
                        {
                            BotName = SManager.randomNames[randomInts[i]];
                            GameManager.Instance.playerNames[i] = SManager.randomNames[randomInts[i]];
                        }
                        GameManager.Instance.playerNames[0] = GameManager.Instance.UserName;
                        // GameManager.Instance.Points -= GameManager.Instance.RoomStakeMoney;
                        UserDataUpdater.Instance.UpdateUserInfo();
                        UserInfo info = new UserInfo();
                        info.name = BotName;
                        info.userid = "_BOT4524";
                        info.points = 150;
                        info.level = 5;
                        GameManager.Instance.Users.Add(info);
                        SceneManager.LoadScene("GameScene");
                    }
                    //}
                
            //}

            yield return new WaitForSeconds(1.0f);
        }
    }

    public void WalletButton()
    {
        if (GameManager.Instance.UserPhone != "")
        {
            walletPanel.gameObject.SetActive(true);
        }
        else
        {
            verifyMobilePanel.SetActive(true);
        }
    }
    
    
    public void GetOTP()
    {
        if (inputPhone.text.Length < 10)
        {
            inputPhone.text = "";
            otpNoticePanel.ShowMessagePanel("Please Input Correct Mobile Number.");
            return;
        }

        getOTP.interactable = false;
        StartCoroutine(RequestOTP(inputPhone.text));
        startOTPTimer = StartCoroutine(startTimer());
    }
    
    public  IEnumerator startTimer()
    {
        while (true)
        {
            timer--;
            otptimer.text = timer + "s";
            if (timer == 0)
            {
                otptimer.text = "Get OTP";
                getOTP.interactable = true;
                break;
            }
            yield return new WaitForSeconds(1.0f);
        }        
    }
    
    public IEnumerator RequestOTP(string phone)
    {
        string phoneNum = "91" + phone;

        GameManager.Instance.OTP = UnityEngine.Random.Range(100000, 999999).ToString();
        GameManager.Instance.UserPhone = phone;
        //MyText.text = GameManager.Instance.OTP.ToString();

        title.text = "Enter OTP sent to " + phoneNum;

        string uri =
            $"https://www.fast2sms.com/dev/bulkV2?authorization=7WCzaOBUX1lLsv2pom04uN9JD6xtgIVye5RdSnfk38EQbATiqrByMkzulPwt4FO6fGDhonaLV7qsrpIS&route=v3&sender_id=FTWSMS&message=You%20One%20Time%20Paasword%20(OTP)%20is%20{GameManager.Instance.OTP}%20Do%20not%20share%20this%20code&language=english&flash=0&numbers={phone}";
        
        print("uri => " + uri);
        
        print($"OTP is {GameManager.Instance.OTP}");

        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            UnityWebRequest www = UnityWebRequest.Get(uri);
            yield return www.Send();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                // Show results as text
                Debug.Log(www.downloadHandler.text);

                userphone = phone;
                MyText.text = GameManager.Instance.OTP;

                // Or retrieve results as binary data
                byte[] results = www.downloadHandler.data;
            }
        }
    }

    [SerializeField]private NoticePanel otpNoticePanel;
    
    public void VerficationEnter()
    {
        if (verificationCode.text == GameManager.Instance.OTP)
        {
            PlayerPrefs.SetString("UserPhone", userphone);
            PlayerPrefs.SetInt("Verified", 1);
            GameManager.Instance.UserPhone = userphone;
            
            print($"Phone Number is {userphone}");
            
            Debug.Log("Phone number verified");
            verifyMobilePanel.SetActive(false);
            
            AddPhoneNumber();
            //StopCoroutine(loginmanager.startOTPTimer);
        }
        else
        {
            otpNoticePanel.ShowMessagePanel("OTP is not correct!");
        }
    }
    
    public void FourPlayerButtonClick()
    {
        testButton.onClick.Invoke();
    }
    #endregion

    
}
