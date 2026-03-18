using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using AssemblyCSharp;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int IntelPlayerBot { get; set; }
    public int breakPoint { get; set; }

    [Space(5.0f)]
    [Header("My Profile")]
    public Texture AvatarImage;
    public Texture KYCImage;
    public string AvatarURL;
    public string KYCImageURL = "";
    public string DeviceToken;
    public string UserName;

    public int BotMoves1 = 0;
    public int BotMoves2 = 0;
    public int BotMoves3 = 0;

    public int BotRandom = 0;
    public string deposit_amount = "";

    public int NotAllowedsteps1 = 100;
    public int NotAllowedsteps2 = 100;

    public int NotAllowedsteps3 = 100;
    public int NotAllowedsteps4 = 100;

    public string GoogleID;
    public string UserEmail;
    public string UserID;
    public int Timer = 0;
    public string UserPhone;
    public string BankID;
    public string UPIID;
    public string UPIName;
    public string AccHolder, AccName, BankName, IFSC;
    public string refreshTime;
    public string refreshInterval;
    public float Points;
    public float Ant;
    public int Added_Amount;
    public int JackpotID = -1, JackpotEntry = 0, CurrentRounds = 0, TotalRounds = 0;
    public float WinAmt_2;
    public float WinAmt_4_1;
    public float WinAmt_4_2;
    public float WinAmt_4_3;
    public float Score = 0;    
    public string Referral_code;
    public string usedReferCode;
    public int Referral_count;
    public int Level;
    public int Commission;
    public float AppVersion;
    public int MinWithdraw;
    public int MaxWithdraw;
    public int ReferBonus;
    public int ClickedNumber;
    public string whatsappLink = "";
    public string WebsiteURL = "";
    public string youtubeLink = "";
    public string telegramLink = "";
    public string instagramLink = "";
    public string twitterLink = "";
    public int EnableBot;
    public string GameVersion;
    public string PurchaseLink = "";
    public string PP, TC;
    public string OTP, OTPResponse;
    public bool Pawnmoved = false;
    public bool KYC = false, JoinJackpot = false , JoinTM = false, EnableStartGame = false, EndGame = false;
    public bool timercheck = false;
    public bool isSkipping;
    public bool isBotIntialized;
    public int MyTimeChance = 0;
    public int OppTimeChance = 0;
    public string TwoPlayerWins;
    public string FourPlayerWins;
    [Space(5.0f)]
    [Header("My History")]
    public HistoryPlay Online_Multiplayer;
    public HistoryPlay Friend_Multiplayer;
    public HistoryPlay QuickLudoMultiplayer;
    public HistoryToken TokensCaptued;
    public HistoryWonStreaks WonStreaks;
    [Space(5.0f)]
    [Header("Game Config Information")]
    public int number_of_winners;
    public string KYCStatus;
    public bool isLogin = false;
    public bool isOnApp = false;
    public bool giveUp = false;
    public bool GoogleLogined = false;
    public bool IwannaFacebookLogin = false;
    public bool Online_Bot_Mode = false;
    public LOGIN_MODE _Login_Mode = LOGIN_MODE.google;
    public WIFI _Wifi = WIFI.offline;
    public GameMode _GameMode = GameMode.classic;
    public GameType _GameType = GameType.solo;
    public GamePlayType _GamePlayType = GamePlayType.two;
    public PlayerType _PlayerType = PlayerType.blue;//colour selection for player 
    [Space(5.0f)]
    [Header("Choose Information")]
    public int[] playerColors = new int[6];
    public string boardFormat;
    public string[] playerNames;
    public string joined_players;
    [Space(5.0f)]
    [Header("Room Information")]
    public int RoomID;
    public string PrivateRoomId;
    public int RoomStakeMoney;
    public float RoomWinMoney;
    public string TournamentID;
    public bool isCreateRoom = false, JoinedJackpot = false;    
    [Space(5.0f)]
    [Header("Users in online-mode")]
    public List<UserInfo> Users = new List<UserInfo>();
    [Space(5.0f)]
    [Header("Spin")]
    public bool wheelSpin = false;
    [Header("--- Setting Data")]
    public Setting settingData;
    internal bool isBot= false;
    [Header("--- DailyWinnerPlayer")]
    public GameObject DailyWinnerPlayer;
    public UILabel DailyWinnerPlayerName;
    public UILabel DailyWinnerPlayerAmount;
    public UILabel DailyWinnerPlayerAmountMsg;
    public UILabel DailyWinnerPlayerAmountTile;
    public GameObject  Choosemodal;
    public ImageDownload photo1;
    public bool isQuickLudoMode = false;
    public bool isOfflineBotMode;
    public int banned;
    public string playerRegion;

    public bool cancelgame = false;

    public bool isOfflineMode = false;//for passnplay and vsComputermode

    public bool botMoved = true;
    
    public int _diceAmount;

    public bool isPawnMoved;
    public bool isDiceRolled;

    public bool isJoiningBotMode;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    public void Start()
    {
        Application.targetFrameRate = 60;
#if UNITY_ANDROID 
        // Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
        // Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;
#endif
    }
    

    public void OnColourSelection()
    {
        playerColors = new int[6] { 2, 3, 4, 1, 5, 6 };
        boardFormat = string.Format("Board 1");
    }

    public float ConvertToDecimalPoints(float amount)
    {
        return Mathf.Round(amount * 100.0f) * 0.01f;
    }

    public void SelectNumberOfPlayers(int numberOfPlayers)
    {
        if (numberOfPlayers == 2)
        {
            _GamePlayType = GamePlayType.two;
        }
        else if(numberOfPlayers == 3)
        {
            _GamePlayType = GamePlayType.three;
        }
        else if (numberOfPlayers == 4)
        {
            _GamePlayType = GamePlayType.four;
        }
    }
    


#if UNITY_ANDROID
    // public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token)
    // {
        // DeviceToken = token.Token;
    // }

    // public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e)
    // {
        // UnityEngine.Debug.Log("Received a new message from: " + e.Message.From);
    // }
#endif

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameObject ExitPanel = GameObject.Find("UI Root/Camera/ExitPanel").gameObject;
            if (ExitPanel != null)
            {
                ExitPanel.SetActive(true);
            }
        }
    }
    public void Vibrating()
    {
#if UNITY_IOS || UNITY_ANDROID || UNITY_EDITOR

            if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 1)
            {
                Debug.Log("Vibrating");
                Handheld.Vibrate();
            }
#endif
    }
    [ContextMenu("Write Setting Data to JSON File")]
    public void WriteSettingData()
    {
        string jsonData = JsonUtility.ToJson(settingData, true);
        string path = "";
#if UNITY_ANDROID && !UNITY_EDITOR
        path = Path.Combine(Application.persistentDataPath, "setting.json");
#elif UNITY_EDITOR
        path = Application.streamingAssetsPath + "/" + "setting.json";
#endif
        File.WriteAllText(path, jsonData);
    }

    [ContextMenu("Read Setting Data from JSON File")]
    public void ReadSettingData()
    {
        string path = "";
#if UNITY_ANDROID && !UNITY_EDITOR
        path = Path.Combine(Application.persistentDataPath, "setting.json");
#elif UNITY_EDITOR
        path = Application.streamingAssetsPath + "/" + "setting.json";
#endif

        //string jsonData = File.ReadAllText(path);
        //settingData = JsonUtility.FromJson<Setting>(jsonData);        
        //if (settingData == null)
        //    settingData = new Setting();
    }
    
}

[Serializable]
public class UserInfo
{
    public string userid;
    public string name;
    public int points;
    public int level;
    public string photourl;
}

[Serializable]
public class HistoryPlay
{
    public int played;
    public int won;
}
[Serializable]
public class HistoryToken
{
    public int mine;
    public int opponents;
}
[Serializable]
public class HistoryWonStreaks
{
    public int current;
    public int best;
}

[Serializable]
public class Setting
{
    public bool music;
    public bool sound;
    public bool vibration;
    public bool notification;
}

