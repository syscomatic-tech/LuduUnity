using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SocketIO;

public class LoginManager : MonoBehaviour
{
    public GameObject loginPanel;
    private MenuManager menuManager;
    public RoomManager Roommanager;
    public FirebaseFacebookManager FFBManager;
    public MultiplayerModeSettings mpModeSetting;
    public GameObject loading;
    public UIInput inputPhone, inputName, inputReferCode;
    private SocketIOComponent socket;
    public UILabel PP, TC;
    int timer = 30;
    public UILabel otptimer;
    public Coroutine startOTPTimer;
    public GameObject resendButton;
    [SerializeField] private GameObject accountBannedPopUp;

    void Awake()
    {
        menuManager = transform.parent.GetComponent<MenuManager>();
        GameManager.Instance.UserPhone = "";

        if (PlayerPrefs.HasKey("LoginType") && GameManager.Instance.EndGame == false)
        {
            loading.SetActive(true);
        }
        else
            loading.SetActive(false);
    }


    private void GetWinningsPerPlayer()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("username", PlayerPrefs.GetString("UserName"));
        JSONObject jdata = new JSONObject(data);

        socket.Emit("REQ_GETTWOPLAYERWINS", jdata);
    }



    private void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("GET_LOGIN_RESULT", OnGetLoginResult);
        socket.On("GET_REGISTER_RESULT", OnGetRegisterResult);
        socket.On("REQ_VALID_PHONE_RESULT", OnGetValidAccountResult);
        socket.On("REQ_GAMESETTINGS_RESULT", OnGetSettingResult);
        socket.On("GETTWOPLAYERWINS", OnGetTwoPlayerWins);
        socket.On("GETFOURPLAYERWINS", OnGetFourPlayerWins);
        GetWinningsPerPlayer();
        Invoke("LoadGameSettings", 1.5f);

        if (GameManager.Instance.isLogin == false)
        {
            // print("Auto Logging.");
            //PlayerPrefs.SetString("LoginType", "Google");
            Invoke("AutoLogin", 1.0f);
        }

        if (GameManager.Instance.GoogleLogined && GameManager.Instance.EndGame == false)
        {
            Debug.Log("Registering device");
            loading.SetActive(true);
            Invoke("Register", 2.0f);
        }

    }

    private void OnGetFourPlayerWins(SocketIOEvent evt)
    {
        var result = evt.data.GetField("fourPlayersWins");
        GameManager.Instance.FourPlayerWins = result.ToString();
        UIManager.Instance.editProfileFourPlayersWins.text = GameManager.Instance.FourPlayerWins;
    }

    private void OnGetTwoPlayerWins(SocketIOEvent evt)
    {
        var result = evt.data.GetField("twoPlayersWins");
        GameManager.Instance.TwoPlayerWins = result.ToString();
        UIManager.Instance.editProfileTwoPlayersWins.text = GameManager.Instance.TwoPlayerWins;
    }

    public void LogOut()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        JSONObject jdata = new JSONObject(data);
        if (socket)
            socket.Emit("REQ_LOGOUT", jdata);
    }

    public void AutoLogin()
    {
        if (TestManager.Instance.isTestingAutoLogin)
        {
            print("Test Login.");
            PlayerPrefs.SetString("UserPhone", "987654321");
            GameManager.Instance.GoogleID = "TestLogin";
            GameManager.Instance.UserEmail = "test@gmail.com";
            loading.SetActive(true);
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("logintype", "Google");
            data.Add("username", "TestLogin");
            data.Add("google_id", "TestLogin");
            data.Add("useremail", "test@gmail.com");
            data.Add("userphone", "987654321");
            JSONObject jdata = new JSONObject(data);
            socket.Emit("REQ_LOGIN", jdata);
            // FindObjectOfType<ReferWindow>().CheckReferWindow();
            return;
        }

        if (PlayerPrefs.HasKey("LoginType") == false)
            return;
        loginPanel.SetActive(false);
        string logType = PlayerPrefs.GetString("Google");

        switch (logType)
        {
            case "Google":
                GameManager.Instance._Login_Mode = LOGIN_MODE.google;
                GameManager.Instance.UserPhone = PlayerPrefs.GetString("UserPhone");
                GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");
                GameManager.Instance.UserName = PlayerPrefs.GetString("UserName");
                UIManager.Instance.userName.text = GameManager.Instance.UserName;
                Debug.Log(" googleid = " + GameManager.Instance.GoogleID);
                break;
            case "Phone":
                Debug.Log("Phone login 1");
                GameManager.Instance._Login_Mode = LOGIN_MODE.phone;
                GameManager.Instance.UserPhone = PlayerPrefs.GetString("UserPhone");
                break;
        }

        UIManager.Instance.userName.text = GameManager.Instance.UserName;
        Login(PlayerPrefs.GetString("LoginType"));
    }

    private bool openones = true;
    private void OnGetSettingResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        print(evt.data.ToString());
        if (result == "success")
        {
            GameManager.Instance.EnableBot = int.Parse(Global.JsonToString(evt.data.GetField("bot_mode").ToString(), "\""));

            GameManager.Instance.AppVersion = float.Parse(Global.JsonToString(evt.data.GetField("secemail").ToString(), "\""));
            GameManager.Instance.WebsiteURL = evt.data.GetField("website_url").ToString().Replace("\"", "");

            GameManager.Instance.Commission = int.Parse(Global.JsonToString(evt.data.GetField("commission").ToString(), "\""));
            GameManager.Instance.MinWithdraw = int.Parse(Global.JsonToString(evt.data.GetField("min_withdraw").ToString(), "\""));
            // GameManager.Instance.MaxWithdraw = int.Parse(Global.JsonToString(evt.data.GetField("max_withdraw").ToString(), "\""));
            GameManager.Instance.ReferBonus = int.Parse(Global.JsonToString(evt.data.GetField("refer_bonus").ToString(), "\""));
            GameManager.Instance.whatsappLink = Global.JsonToString(evt.data.GetField("whatsapp_link").ToString(), "\"");
            GameManager.Instance.youtubeLink = Global.JsonToString(evt.data.GetField("youtube_link").ToString(), "\"");
            GameManager.Instance.telegramLink = Global.JsonToString(evt.data.GetField("github").ToString(), "\"");
            GameManager.Instance.instagramLink = Global.JsonToString(evt.data.GetField("instagram").ToString(), "\"");
            GameManager.Instance.twitterLink = Global.JsonToString(evt.data.GetField("twitter").ToString(), "\"");

            GameManager.Instance.PurchaseLink = Global.JsonToString(evt.data.GetField("purchase_link").ToString(), "\"");
            GameManager.Instance.PP = Global.JsonToString(evt.data.GetField("privacy_desc").ToString(), "\"");
            GameManager.Instance.TC = Global.JsonToString(evt.data.GetField("terms_desc").ToString(), "\"");
            PP.text = GameManager.Instance.PP;
            TC.text = GameManager.Instance.TC;

            if (openones)
            {
                openones = false;
                GameManager.Instance.DailyWinnerPlayerName.text = Global.JsonToString(evt.data.GetField("winnername").ToString(), "\"");
                GameManager.Instance.DailyWinnerPlayerAmount.text = Global.JsonToString(evt.data.GetField("winamount").ToString(), "\"") + " ₹";
                GameManager.Instance.DailyWinnerPlayerAmountMsg.text = Global.JsonToString(evt.data.GetField("winnermsg").ToString(), "\"");
                GameManager.Instance.DailyWinnerPlayerAmountTile.text = Global.JsonToString(evt.data.GetField("winnertitle").ToString(), "\"");
                GameManager.Instance.photo1.url =
                    Global.JsonToString(evt.data.GetField("winnerprofile").ToString(), "\"");
                GameManager.Instance.DailyWinnerPlayer.SetActive(true);
                //  GameManager.Instance.DailyWinnerPlayerAmountimage.GetComponent<Label>().text = Global.JsonToString(evt.data.GetField("purchase_link").ToString(), "\"");
            }
        }
    }

    public void CloseDailyWinnerPlayer()
    {
        GameManager.Instance.DailyWinnerPlayer.SetActive(false);
    }



    private void OnDestroy()
    {
        if (socket != null)
        {
            socket.Off("GET_LOGIN_RESULT", OnGetLoginResult);
            socket.Off("GET_REGISTER_RESULT", OnGetRegisterResult);
            socket.Off("REQ_VALID_PHONE_RESULT", OnGetValidAccountResult);
            socket.Off("REQ_GAMESETTINGS_RESULT", OnGetSettingResult);
        }
    }

    private void LoadGameSettings()
    {
        socket.Emit("REQ_GAME_SETTINGS");
    }

    public void Login_Google()
    {
        OnGoogleLogin();
    }

    public void Login_Phone()
    {
        if (inputPhone.value.Length < 10)
        {
            inputPhone.value = "";
            menuManager.On_MessagePanel("Please Input Corret Mobile Number.");
            return;
        }

        resendButton.SetActive(false);
        StartCoroutine(FFBManager.RequestOTP(inputPhone.value));
        startOTPTimer = StartCoroutine(startTimer());
        Debug.Log("Phone login 2");
        GameManager.Instance._Login_Mode = LOGIN_MODE.phone;
    }

    public void GetOTP()
    {
        if (inputPhone.value.Length < 10)
        {
            inputPhone.value = "";
            menuManager.On_MessagePanel("Please Input Corret Mobile Number.");
            return;
        }

        resendButton.SetActive(false);
        StartCoroutine(FFBManager.RequestOTP(inputPhone.value));
        startOTPTimer = StartCoroutine(startTimer());
    }


    IEnumerator startTimer()
    {
        while (true)
        {
            timer--;
            otptimer.text = "Resend code in " + timer + "s";
            if (timer == 0)
            {
                resendButton.SetActive(true);
                break;
            }
            yield return new WaitForSeconds(1.0f);
        }
    }

    public void ClickResend()
    {
        timer = 30;
        startOTPTimer = StartCoroutine(startTimer());
        resendButton.SetActive(false);
        StartCoroutine(FFBManager.RequestOTP(inputPhone.value));
    }

    public void Input_ProfileName()
    {
        if (inputName.value.Length == 0)
        {
            menuManager.On_MessagePanel("Please Input Corret Name.");
            return;
        }

        GameManager.Instance.usedReferCode = inputReferCode.value;
        GameManager.Instance.UserName = inputName.value;
        Register();
    }

    #region socket emits
    public void Valid_Account()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("phone", GameManager.Instance.UserPhone);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_VALID_PHONE", jdata);
    }

    private void Login(string logtype)
    {
        GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");//PlayerPrefs.SetString("GoogleID", GameManager.Instance.GoogleID);
        GameManager.Instance.UserEmail = PlayerPrefs.GetString("Email");
        loading.SetActive(true);
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("logintype", logtype);
        switch (logtype)
        {
            case "Google":
                data.Add("google_id", PlayerPrefs.GetString("g_name"));
                data.Add("useremail", PlayerPrefs.GetString("g_email"));
                data.Add("userphone", PlayerPrefs.GetString("phone"));
                break;
            case "Phone":
                print($"User Phone is {PlayerPrefs.GetString("UserPhone")}");
                data.Add("userphone", PlayerPrefs.GetString("UserPhone"));
                break;
        }
        var jdata = new JSONObject(data);
        socket.Emit("REQ_LOGIN", jdata);
    }

    public void LoginWithGoogle()
    {
        GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");
        print($"Login with Google {GameManager.Instance.GoogleID}");
        loading.SetActive(true);
        Dictionary<string, string> data = new Dictionary<string, string>();

        data.Add("logintype", "Google");
        data.Add("google_id", PlayerPrefs.GetString("GoogleID"));
        Debug.Log("google signin, username:" + GameManager.Instance.UserName + " id : " + GameManager.Instance.GoogleID);

        JSONObject jdata = new JSONObject(data);

        socket.Emit("REQ_LOGIN", jdata);
    }

    public void Register()
    {
        Debug.Log("Registering, username:" + GameManager.Instance.UserName + " id : " + GameManager.Instance.GoogleID);
        loading.SetActive(true);
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("username", PlayerPrefs.GetString("g_name"));
        data.Add("loginMode", "google");
        data.Add("google_id", PlayerPrefs.GetString("g_name"));
        data.Add("userphone", PlayerPrefs.GetString("phone"));
        data.Add("referral", PlayerPrefs.GetString("referal"));
        data.Add("useremail", PlayerPrefs.GetString("g_email"));
        data.Add("userphoto", PlayerPrefs.GetString("pic_url"));
        data.Add("device_token", PlayerPrefs.GetString("device_token"));
        Debug.Log("datas in Emit : " + GameManager.Instance.UserName + GameManager.Instance._Login_Mode + GameManager.Instance.GoogleID + GameManager.Instance.UserPhone + GameManager.Instance.usedReferCode + GameManager.Instance.UserEmail);
        JSONObject jdata = new JSONObject(data);
        Debug.Log("jdata = " + jdata.Print() + " jdata? : " + jdata.ToString());
        socket.Emit("REQ_REGISTER", jdata);
    }
    #endregion

    #region socket events
    private void OnGetValidAccountResult(SocketIOEvent evt)
    {
        Debug.Log("Valid account");
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result.Equals("success"))
        {
            menuManager.Off_OTPPanel();
            menuManager.On_NamePanel();
        }
        else
        {
            Login("Phone");
        }
    }
    private void OnGetLoginResult(SocketIOEvent evt)
    {
        GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");
        GameManager.Instance.UserEmail = PlayerPrefs.GetString("Email");
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        print("Login Result is " + evt.data.ToString());
        if (result.Equals("success"))
        {
            if (GameManager.Instance.UserName == null)
            {
                GameManager.Instance.UserName = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");
            }
            else
            {
                GameManager.Instance.UserName = PlayerPrefs.GetString("UserName");
            }

            GameManager.Instance.UserID = Global.JsonToString(evt.data.GetField("userid").ToString(), "\"");
            GameManager.Instance.GoogleID = Global.JsonToString(evt.data.GetField("google_id").ToString(), "\"");
            GameManager.Instance.UserPhone = Global.JsonToString(evt.data.GetField("userphone").ToString(), "\"");
            GameManager.Instance.UserEmail = Global.JsonToString(evt.data.GetField("useremail").ToString(), "\"");
            GameManager.Instance.AvatarURL = Global.JsonToString(evt.data.GetField("photo").ToString(), "\"");

            GameManager.Instance.Level = int.Parse(evt.data.GetField("level").ToString());

            GameManager.Instance.Referral_count = int.Parse(evt.data.GetField("referral_count").ToString());
            GameManager.Instance.Referral_code = Global.JsonToString(evt.data.GetField("referral_code").ToString(), "\"");

            var points = float.Parse(Global.JsonToString(evt.data.GetField("points").ToString(), "\""));
            var winningAmount = float.Parse(Global.JsonToString(evt.data.GetField("ant").ToString(), "\""));

            GameManager.Instance.Points = GameManager.Instance.ConvertToDecimalPoints(points);
            GameManager.Instance.Ant = GameManager.Instance.ConvertToDecimalPoints(winningAmount);
            GameManager.Instance.Added_Amount = int.Parse(evt.data.GetField("added").ToString());

            GameManager.Instance.KYCStatus = evt.data.GetField("kyc_status").ToString();
            GameManager.Instance.banned = int.Parse(evt.data.GetField("banned").ToString());

            GameManager.Instance.BankID = Global.JsonToString(evt.data.GetField("bank_id").ToString(), "\"");
            GameManager.Instance.UPIID = Global.JsonToString(evt.data.GetField("upi_id").ToString(), "\"");
            GameManager.Instance.UPIName = Global.JsonToString(evt.data.GetField("upi_name").ToString(), "\"");

            GameManager.Instance.AccName = Global.JsonToString(evt.data.GetField("acc_number").ToString(), "\"");
            GameManager.Instance.BankName = Global.JsonToString(evt.data.GetField("bank_name").ToString(), "\"");
            GameManager.Instance.AccHolder = Global.JsonToString(evt.data.GetField("acc_holder").ToString(), "\"");
            GameManager.Instance.IFSC = Global.JsonToString(evt.data.GetField("ifsc").ToString(), "\"");


            var onlineMultiplayer = evt.data.GetField("online_multiplayer");
            GameManager.Instance.Online_Multiplayer.played = int.Parse(onlineMultiplayer.GetField("played").ToString());
            GameManager.Instance.Online_Multiplayer.won = int.Parse(onlineMultiplayer.GetField("won").ToString());

            var friendMultiplayer = evt.data.GetField("friend_multiplayer");
            GameManager.Instance.Friend_Multiplayer.played = int.Parse(friendMultiplayer.GetField("played").ToString());
            GameManager.Instance.Friend_Multiplayer.won = int.Parse(friendMultiplayer.GetField("won").ToString());

            var quickLudoMultiplayer = evt.data.GetField("quickludo_multiplayer");
            GameManager.Instance.QuickLudoMultiplayer.played = int.Parse(quickLudoMultiplayer.GetField("played").ToString());
            GameManager.Instance.QuickLudoMultiplayer.won = int.Parse(quickLudoMultiplayer.GetField("won").ToString());

            var tokensCaptured = evt.data.GetField("tokens_captured");
            GameManager.Instance.TokensCaptued.mine = int.Parse(tokensCaptured.GetField("mine").ToString());
            GameManager.Instance.TokensCaptued.opponents = int.Parse(tokensCaptured.GetField("opponents").ToString());

            var wonStreaks = evt.data.GetField("won_streaks");
            GameManager.Instance.WonStreaks.current = int.Parse(wonStreaks.GetField("current").ToString());
            GameManager.Instance.WonStreaks.best = int.Parse(wonStreaks.GetField("best").ToString());

            GameManager.Instance.usedReferCode = Global.JsonToString(evt.data.GetField("used_refer_code").ToString(), "\"");
            GameManager.Instance._Login_Mode = LOGIN_MODE.google;

            GameManager.Instance.playerRegion = Global.JsonToString(evt.data.GetField("region").ToString(), "\"");

            switch (GameManager.Instance._Login_Mode)
            {
                case LOGIN_MODE.google:
                    PlayerPrefs.SetString("LoginType", "Google");
                    GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");//PlayerPrefs.SetString("GoogleID", GameManager.Instance.GoogleID);
                    GameManager.Instance.UserEmail = PlayerPrefs.GetString("Email");
                    if (PlayerPrefs.HasKey("UserPhone"))
                    {
                        GameManager.Instance.UserPhone = PlayerPrefs.GetString("UserPhone");
                    }
                    break;
                case LOGIN_MODE.phone:
                    Debug.Log("Phone login 3");
                    PlayerPrefs.SetString("LoginType", "Phone");
                    //PlayerPrefs.SetString("UserPhone", GameManager.Instance.UserPhone);
                    break;
            }

            if (GameManager.Instance.UserPhone == "")
            {
                FindObjectOfType<ReferWindow>().CheckReferWindow();
            }

            LoginSuccess();
        }
        else if (result == "failed")
        {
            loading.SetActive(false);
            switch (GameManager.Instance._Login_Mode)
            {
                case LOGIN_MODE.google:
                    menuManager.On_MessagePanel("This Mobile already registered. \r\n Please try as another mobile !");
                    break;
                case LOGIN_MODE.phone:
                    Debug.Log("Phone login 4");
                    menuManager.On_MessagePanel("Login Info is not correct. \r\n Login Failed !");
                    break;
                default:
                    menuManager.On_MessagePanel("Login Info is not correct. \r\n Login Failed !");
                    break;
            }
        }
        else
        {
            menuManager.On_MessagePanel("Anyone logined already. \r\n Login Failed !");
        }
    }

    private void OnGetRegisterResult(SocketIOEvent evt)
    {
        Debug.Log("User Registered :" + evt);
        string loginmode = "google";
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            // GameManager.Instance.UserName = Global.JsonToString(evt.data.GetField("username").ToString(), "\"");
            GameManager.Instance.UserID = Global.JsonToString(evt.data.GetField("userid").ToString(), "\"");
            GameManager.Instance.Points = float.Parse(Global.JsonToString(evt.data.GetField("points").ToString(), "\""));
            GameManager.Instance.Referral_code = Global.JsonToString(evt.data.GetField("referral_code").ToString(), "\"");

            switch (GameManager.Instance._Login_Mode)
            {
                case LOGIN_MODE.google:
                    PlayerPrefs.SetString("LoginType", "Google");
                    GameManager.Instance.GoogleID = PlayerPrefs.GetString("GoogleID");
                    GameManager.Instance.UserEmail = PlayerPrefs.GetString("Email");
                    break;
                case LOGIN_MODE.phone:
                    Debug.Log("Phone login 5");
                    PlayerPrefs.SetString("LoginType", "Phone");
                    PlayerPrefs.SetString("UserPhone", GameManager.Instance.UserPhone);
                    break;
            }

            SignupSuccess();
        }
        else
        {
            if (loginmode == "google")
            {
                Debug.Log("failed result");
                Login("Google");
            }
            else
            {
                Debug.Log("Server error");
                menuManager.On_MessagePanel("Server error!");
            }
        }
    }
    #endregion

    void LoginSuccess()
    {
        if (GameManager.Instance.banned == 0)
        {
            loading.SetActive(false);
            loginPanel.SetActive(false);
            accountBannedPopUp.SetActive(true);
            return;
        }

        accountBannedPopUp.SetActive(false);
        GameManager.Instance.isLogin = true;
        // Invoke("DelayGotoHome", 2.0f);
        DelayGotoHome();
        UIManager.Instance.userName.text = GameManager.Instance.UserName;

        UIManager.Instance.playerNameTextMainMenu.text = GameManager.Instance.UserName;
        UIManager.Instance.playerNameEditProfileText.text = GameManager.Instance.UserName;
        UIManager.Instance.userIdEditProfileText.text = "Player ID:" + GameManager.Instance.UserID;
        UIManager.Instance.referralCodeEditProfileText.text = "Refer Code:" + GameManager.Instance.Referral_code;
        UIManager.Instance.totalWinningsProfileText.text = GameManager.Instance.Ant.ToString();
        UIManager.Instance.gamesWonEditProfileText.text = (GameManager.Instance.Online_Multiplayer.won + GameManager.Instance.Friend_Multiplayer.won).ToString();
        UIManager.Instance.gamesPlayedEditProfileText.text = (GameManager.Instance.Online_Multiplayer.played + GameManager.Instance.Friend_Multiplayer.played).ToString();
    }
    void SignupSuccess()
    {
        GameManager.Instance.isLogin = true;
        FindObjectOfType<ReferWindow>().CheckReferWindow();
        Invoke("DelayGotoHome", 2.0f);
    }

    void DelayGotoHome()
    {
        loginPanel.SetActive(false);
        loading.SetActive(false);
        menuManager.On_Home();
    }

    IEnumerator WaitingLogin()
    {
        yield return new WaitForSeconds(10.0f);
        loading.SetActive(false);
        GameManager.Instance.UserName = "Player1";
        LoginSuccess();
    }
    public void OnGoogleLogin()
    {
        SceneManager.LoadScene("SnsLogin");
    }
}

public enum LOGIN_MODE
{
    none,
    google,
    phone
}


