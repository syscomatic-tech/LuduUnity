using UnityEngine;
using System.Collections;

using System;
using UnityEngine.SceneManagement;
//using Facebook.Unity;
using System.Collections.Generic;
//using ExitGames.Client.Photon.Chat;
//using ExitGames.Client.Photon;commented because photon
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Text.RegularExpressions;
using AssemblyCSharp;


    [System.Serializable]
    public class ReferralDetails
    {
        public string referral_code;
        public string referral_earnings;
        public string otp_code;
        public string status;
        // public string date_created;
    }

    [System.Serializable]
    public class ReferralDetail
    {
        // public List<ReferralDetails> value;
        public List<ReferralDetails> data;
        // public List<ReferralDetails> message;
    }

    [System.Serializable]
    public class ServerDetails
    {
        public string status;
        public string api_key;
        public string app_version;
        // public string date_created;
    }

    [System.Serializable]
    public class ServerDetail
    {
        // public List<ReferralDetails> value;
        public List<ServerDetails> data;
        // public List<ReferralDetails> message;
    }

public class PlayFabManager : MonoBehaviour//changed from Photon.PunBehaviour, IChatClientListener to monobehavour commented because photon
{

    private Sprite[] avatarSprites;

    public string PlayFabId;
    public string authToken;
    public string POSTAddUserURL = "#";
    public bool multiGame = true;
    public bool roomOwner = false;
    private FacebookManager fbManager;
    public GameObject fbButton;
    private FacebookFriendsMenu facebookFriendsMenu;
    //public ChatClient chatClient;commented because photon
    private bool alreadyGotFriends = false;
    public GameObject menuCanvas;
    public GameObject MatchPlayersCanvas;
    public GameObject splashCanvas;
    public bool opponentReady = false;
    public bool imReady = false;
    public GameObject playerAvatar;
    public GameObject playerName;
    public InputField InputField;
    public InputField InputField2;
    public GameObject backButtonMatchPlayers;


    public GameObject loginEmail;
    public GameObject loginPassword;
    public GameObject loginInvalidEmailorPassword;
    public GameObject loginCanvas;
    public InputField otpInputField;


    public GameObject regiterEmail;
    public GameObject registerPassword;
    public GameObject registerNickname;
    public GameObject registerInviteCode;
    public GameObject registerWhatsappNumber;
    public GameObject registerUsername;
    public GameObject registerInvalidInput;
    public GameObject registerCanvas;

    public GameObject resetPasswordEmail;
    public GameObject resetPasswordInformationText;
    public GameObject serverStatusInformationText;
    public GameObject otpSubmitInformationText;

    public bool isInLobby = false;
    public bool isInMaster = false;
    public GameObject hideobject;

    public string coinsBuyUrl, closeUrl;
    public GameObject botNotice;

    [SerializeField]
    List<string> nameList = new List<string>();
    void Awake()
    {

        //PlayerPrefs.DeleteAll();
        //PhotonNetwork.PhotonServerSettings.HostType = ServerSettings.HostingOption.PhotonCloud;
        //PhotonNetwork.PhotonServerSettings.PreferredRegion = CloudRegionCode.eu;
        ////      PhotonNetwork.PhotonServerSettings.HostType = ServerSettings.HostingOption.BestRegion;
        //PhotonNetwork.PhotonServerSettings.AppID = StaticStrings.PhotonAppID;

        //PhotonNetwork.PhotonServerSettings.Protocol = ConnectionProtocol.Udp;


        //PhotonNetwork.OnEventCall += this.OnEvent;commented because photon
        DontDestroyOnLoad(transform.gameObject);
        



    }

    void OnDestroy()
    {
        //PhotonNetwork.OnEventCall -= this.OnEvent;commented because photon
    }

    public void destroy()
    {
        if (this.gameObject != null)
            DestroyImmediate(this.gameObject);
    }

    // Use this for initialization
    void Start()
    {
        GameManager_LudoWar.Instance.playfabManager = this;
        
        Application.runInBackground = true;
        //PhotonNetwork.BackgroundTimeout = StaticStrings.photonDisconnectTimeoutLong; ;commented because photon

        //pumpkin
        // fbManager = GameObject.Find("FB").GetComponent<FacebookManager>();
        //pumpkin commented
        //if (!PhotonNetwork.connected)
        //{
        //    //     isConnected = false;
        //    PhotonNetwork.automaticallySyncScene = true;

        //    PhotonNetwork.ConnectUsingSettings("1.4");
        //}commented because photon
        facebookFriendsMenu = GameManager_LudoWar.Instance.facebookFriendsMenu;
        
        avatarSprites = GameObject.Find("StaticGameVariablesContainer").GetComponent<StaticGameVariablesController>().avatars;
    }

    void Update()
    {
        // Debug.Log("Total count of active player : " +PhotonNetwork.countOfPlayers);
        //if (chatClient != null) { chatClient.Service(); }commented because photon
    }

    // handle events:
    private void OnEvent(byte eventcode, object content, int senderid)
    {


        if (eventcode == (int)EnumPhoton.BeginPrivateGame)
        {
            //StartGame();
            LoadGameScene();
        }
        //else if (eventcode == (int)EnumPhoton.StartWithBots && senderid != PhotonNetwork.player.ID)
        //{
        //    LoadBots();
        //}
        else if (eventcode == (int)EnumPhoton.StartGame)
        {
            //Invoke("LoadGameWithDelay", UnityEngine.Random.Range(1.0f, 5.0f));
            //PhotonNetwork.LeaveRoom();
            LoadGameScene();
        }
        else if (eventcode == (int)EnumPhoton.ReadyToPlay)
        {
            GameManager_LudoWar.Instance.readyPlayersCount++;
            //LoadGameScene();
        }

    }

    public void LoadGameWithDelay()
    {
        LoadGameScene();
    }

    //public override void OnMasterClientSwitched(PhotonPlayer newMasterClient)
    //{
    //    if (GameManager_LudoWar.Instance.controlAvatars != null && GameManager_LudoWar.Instance.type == MyGameType.Private)
    //    {
    //        PhotonNetwork.LeaveRoom();
    //        GameManager_LudoWar.Instance.controlAvatars.ShowJoinFailed("Room closed");
    //    }
    //    else
    //    {
    //        if (newMasterClient.NickName == PhotonNetwork.player.NickName)
    //        {
         
    //            WaitForNewPlayer();
    //        }
    //    }

    //}



    public void StartGame()
    {
        // while (!opponentReady || !imReady /*|| (!GameManager_LudoWar.Instance.roomOwner && !GameManager_LudoWar.Instance.receivedInitPositions)*/)
        // {
        //     yield return 0;
        // }
        //PhotonNetwork.room.IsOpen = false;
        //PhotonNetwork.room.IsVisible = false;commented because photon

        CancelInvoke("StartGameWithBots");
        Invoke("startGameScene", 3.0f);

        //startGameScene();
    }

    private IEnumerator waitAndStartGame()
    {
        // while (!opponentReady || !imReady /*|| (!GameManager_LudoWar.Instance.roomOwner && !GameManager_LudoWar.Instance.receivedInitPositions)*/)
        // {
        //     yield return 0;
        // }
        while (GameManager_LudoWar.Instance.readyPlayers < GameManager_LudoWar.Instance.requiredPlayers - 1 || !imReady /*|| (!GameManager_LudoWar.Instance.roomOwner && !GameManager_LudoWar.Instance.receivedInitPositions)*/)
        {
            yield return 0;
        }
        startGameScene();
        GameManager_LudoWar.Instance.readyPlayers = 0;
        opponentReady = false;
        imReady = false;
    }

    public void startGameScene()
    {

        if (GameManager_LudoWar.Instance.currentPlayersCount >= GameManager_LudoWar.Instance.requiredPlayers || GameManager_LudoWar.Instance.type == MyGameType.Private)
        {

            LoadGameScene();

            if (GameManager_LudoWar.Instance.type == MyGameType.Private)
            {
                //PhotonNetwork.RaiseEvent((int)EnumPhoton.BeginPrivateGame, null, true, null);commented because photon
            }
            else
            {
                //PhotonNetwork.RaiseEvent((int)EnumPhoton.StartGame, null, true, null);commented because photon
            }

        }
        else
        {
            // GameManager_LudoWar.Instance.dialogPlayer.SetActive(true);

            //if (PhotonNetwork.isMasterClient)
            //    WaitForNewPlayer();commented because photon
        }
    }


    public void LoadGameScene()
    {
        GameManager_LudoWar.Instance.GameScene = "GameScene";

        if (!GameManager_LudoWar.Instance.gameSceneStarted)
        {
            SceneManager.LoadScene(GameManager_LudoWar.Instance.GameScene);
            GameManager_LudoWar.Instance.gameSceneStarted = true;
        }

    }



    public void WaitForNewPlayer()
    {
        if (/*PhotonNetwork.isMasterClient &&commented because photon*/ GameManager_LudoWar.Instance.type != MyGameType.Private)
        {

            CancelInvoke("StartGameWithBots");

            Invoke("StartGameWithBots", StaticStrings.WaitTimeUntilStartWithBots);
            // Invoke("FailedToFindPlayers", StaticStrings.WaitTimeUntilStartWithBots);


            //Invoke("FailedToFindPlayers", StaticStrings.WaitTimeUntilStartWithBots);
        }
    }

    public void FailedToFindPlayers()
    {
        // if(!(GameManager_LudoWar.Instance.currentPlayersCount > 1)){
        //     GameManager_LudoWar.Instance.dialogFails.SetActive(true);
        // }
        GameManager_LudoWar.Instance.dialogFails.SetActive(true);

        // GameManager_LudoWar.Instance.roomOwner = false;
        // GameManager_LudoWar.Instance.resetAllData();
        // PhotonNetwork.room.open = false;
        // showMenu();
        // GameManager_LudoWar.Instance.controlAvatars.ShowJoinFailed("Players Not Available");
    }

    public void CloseGame()
    {
        PlayerPrefs.SetInt("GamesPlayed", PlayerPrefs.GetInt("GamesPlayed", 1) + 1);

        //PhotonNetwork.BackgroundTimeout = StaticStrings.photonDisconnectTimeoutLong;

        ////GameManager_LudoWar.Instance.cueController.removeOnEventCall();
        //PhotonNetwork.LeaveRoom();commented because photon

        GameManager_LudoWar.Instance.playfabManager.roomOwner = false;
        GameManager_LudoWar.Instance.roomOwner = false;
        GameManager_LudoWar.Instance.resetAllData();
        SceneManager.LoadScene("MenuScene");
    }
    public void StartGameWithBots()
    {

        //if (PhotonNetwork.isMasterClient)
        //{
        //if (PhotonNetwork.room.PlayerCount < GameManager_LudoWar.Instance.requiredPlayers)
        //{

        //    // PhotonNetwork.RaiseEvent((int)EnumPhoton.StartWithBots, null, true, null);
        //    LoadBots();
        //}
        //}commented because photon
        //else
        //{
        //    Debug.Log("Not Master client");
        //}commented because photon
    }


    public void LoadBots()
    {
        y = 0;
        dexes = new int[] { 100, 100, 100, 100, 100, 100 };
        e = 0;
        dexe = new int[] { 100, 100, 100, 100, 100, 100 };
    
        Debug.Log("Close room - add bots");
        //PhotonNetwork.room.IsOpen = false;
        //PhotonNetwork.room.IsVisible = false;commented because photon

        //if (PhotonNetwork.isMasterClient)
        //{
            Debug.Log("hellllll=======>" + InitMenuScript.inst.botEnebal);
            if(InitMenuScript.inst.botEnebal == 1)
            {
                Invoke("AddBots", 3.0f);
            }
            else
            {
               // InitMenuScript.inst.botNotice.SetActive(true);
            }

        //}commented because photon
        //else
        //{
        //   // AddBots();
        //}commented because photon

    }

    public void PlayofflineMode()
    {
        GameManager_LudoWar.Instance.isLocalMultiplayer = true;
        // GameManager_LudoWar.Instance.isPlayingWithComputer = true;
        
        string BotMoves = generateBotMoves();
        extractBotMoves(BotMoves);
       
        if (GameManager_LudoWar.Instance.type == MyGameType.TwoPlayer)
        {
            GameManager_LudoWar.Instance.requiredPlayers = 2;
        }
        else
            GameManager_LudoWar.Instance.requiredPlayers = 4;

        Debug.Log("Required Player    " + GameManager_LudoWar.Instance.requiredPlayers);

        if (nameList.Count > 0)
        {
            if (nameList[0] != "")
            {
                GameManager_LudoWar.Instance.nameMy = nameList[0];
            }
            else
            {
                GameManager_LudoWar.Instance.nameMy = "Player " + 1;
            }
        }

        else
        {
            GameManager_LudoWar.Instance.nameMy = "Player " + 1;
        }
        for (int i = 0; i < GameManager_LudoWar.Instance.requiredPlayers - 1; i++)
        {
            if (GameManager_LudoWar.Instance.opponentsIDs[i] == null)
            {
                // StartCoroutine(AddBot(i));
               GameManager_LudoWar.Instance.opponentsAvatars[i] = avatarSprites[UnityEngine.Random.Range(0, avatarSprites.Length - 1)];

                if (!GameDiceController.didPassNPlay)
                {
                    GameManager_LudoWar.Instance.opponentsIDs[i] = "_BOT" + i;
                    GameManager_LudoWar.Instance.opponentsNames[i] = "Computer " + (i + 1);
                }
                else
                {
                    GameManager_LudoWar.Instance.opponentsIDs[i] = "_PassNplay" + i;
                   
                    
                    if (nameList[i+1]!="")
                    {
                        GameManager_LudoWar.Instance.opponentsNames[i] = nameList[i+1];
                    }
                    else
                    {
                        int c = i+1;
                        GameManager_LudoWar.Instance.opponentsNames[i] = "Player " + (c + 1);
                    }
                }

            }
        }
        LoadGameScene();
    }
  
    public List<String> getNameList()
    {
        return nameList;
    }
    public void setNameList(List<string> lst)
    {
        nameList = lst;
    }
    public void AddBots()
    {
        // Add Bots here

        Debug.Log("Add Bots with delay");

        //if (PhotonNetwork.room.PlayerCount < GameManager_LudoWar.Instance.requiredPlayers)
        //{

        //    if (PhotonNetwork.isMasterClient)
        //    {
        //        PhotonNetwork.RaiseEvent((int)EnumPhoton.StartWithBots, null, true, null);
        //    }

        //    for (int i = 0; i < GameManager_LudoWar.Instance.requiredPlayers - 1; i++)
        //    {
        //        Debug.Log(GameManager_LudoWar.Instance.opponentsIDs[i]);
        //        if (GameManager_LudoWar.Instance.opponentsIDs[i] == null)
        //        {
        //            StartCoroutine(AddBot(i));
        //        }
        //    }
        //}commented because photon
    }
    int y = 0;
    private int[] dexes = { 100, 100, 100, 100, 100, 100 };
    int e = 0;
    private int[] dexe = { 100, 100, 100, 100, 100, 100 };
    public IEnumerator AddBot(int i)
    {
        yield return new WaitForSeconds(i + UnityEngine.Random.Range(0.0f, 0.9f));
        { 
        newIndex:
            var MyIndex = UnityEngine.Random.Range(0, avatarSprites.Length);
            for (int h = 0; h < dexes.Length; h++)
            {
                if (dexes[h] == MyIndex)
                    goto newIndex;
            }
            if (dexes[y] == 100)
            {
                dexes[y] = MyIndex;
                y++;
            }

            GameManager_LudoWar.Instance.opponentsAvatars[i] = avatarSprites[MyIndex];
            GameManager_LudoWar.Instance.opponentsAvatarsIndex[i] = MyIndex;
            GameManager_LudoWar.Instance.opponentsIDs[i] = "_BOT" + i;
        }
        {
            newInd:
                var MyIndex = UnityEngine.Random.Range(0, GameManager_LudoWar.Instance.botsName.Length);
                for (int h = 0; h < dexe.Length; h++)
                {
                    if (dexe[h] == MyIndex)
                        goto newInd;
                }
                if (dexe[e] == 100)
                {
                    dexe[e] = MyIndex;
                    e++;
                }

            GameManager_LudoWar.Instance.opponentsNames[i] = GameManager_LudoWar.Instance.botsName[MyIndex];
            Debug.Log("Name: " + GameManager_LudoWar.Instance.opponentsNames[i]);
            GameManager_LudoWar.Instance.controlAvatars.PlayerJoined(i, "_BOT" + i);
        }
    }

    public void resetPassword()
    {
        resetPasswordInformationText.SetActive(false);


    }

    public void setInitNewAccountData(bool fb)
    {
        //    Dictionary<string, string> data = MyPlayerData.InitialUserData(fb);
        //        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);
    }


    public void updateBoughtChats(int index)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add(MyPlayerData.ChatsKey, GameManager_LudoWar.Instance.myPlayerData.GetChats() + ";'" + index + "'");


        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);


    }

    public void UpdateBoughtEmojis(int index)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add(MyPlayerData.EmojiKey, GameManager_LudoWar.Instance.myPlayerData.GetEmoji() + ";'" + index + "'");


        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);
    }

    public void addCoinsRequest(int count)
    {
        /*
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add(MyPlayerData.CoinsKey, "" + (GameManager_LudoWar.Instance.myPlayerData.GetCoins() + count));

        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);

        //Call Api to update user coins
        Debug.Log("AddCoinRequest is check : " + data[MyPlayerData.CoinsKey]);
        string url = StaticStrings.baseURL + "update-user-coins.php?playfab_id=" + GameManager_LudoWar.Instance.playfabManager.PlayFabId + "&avl_coins=" + data[MyPlayerData.CoinsKey];
        WWW www = new WWW(url);
        StartCoroutine(updateUserCoins(www));*/
    }

    public void minusCoinsRequest(int count)
    {
        /*
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add(MyPlayerData.CoinsKey, "" + (GameManager_LudoWar.Instance.myPlayerData.GetCoins() - count));

        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);

        //Call Api to update user coins
        Debug.Log("AddCoinRequest is check : " + data[MyPlayerData.CoinsKey]);
        string url = StaticStrings.baseURL + "update-user-coins.php?playfab_id=" + GameManager_LudoWar.Instance.playfabManager.PlayFabId + "&avl_coins=" + data[MyPlayerData.CoinsKey];
        WWW www = new WWW(url);
        StartCoroutine(updateUserCoins(www));*/
    }

    public void getPlayerDataRequest()
    {
        Debug.Log("Get player data request!!");

    }

    private IEnumerator getVerificationStatus(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            if (www.text == "1")
            {
                Debug.Log("User verified : " + www.text);
                StartCoroutine(loadSceneMenu());
            }
            else if (www.text == "0")
            {
                GameManager_LudoWar.Instance.facebookManager.showOtpDialog();
                Debug.Log("User is not verified : " + www.text);
            }
            else
            {
                GameManager_LudoWar.Instance.facebookManager.serverStatusDialog.SetActive(true);
                serverStatusInformationText.GetComponent<Text>().text = "Your account is not active, kindly contact with support!";
                //  GameManager_LudoWar.Instance.dialogNew.dialogTxt.GetComponent<Text>().text = www.text;
            }
        }
        else
        {
            GameManager_LudoWar.Instance.facebookManager.serverStatusDialog.SetActive(true);
            serverStatusInformationText.GetComponent<Text>().text = www.text;
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }

    }

    public void otpSubmit()
    {
        // GameManager_LudoWar.Instance.facebookManager.showResendotpbtn();
        otpSubmitInformationText.SetActive(false);
        if (otpInputField.text == PlayerPrefs.GetString("otp_code"))
        {
            Debug.Log("OTP Verified Successfully : " + otpInputField.text + " Otp Code is : " + PlayerPrefs.GetString("otp_code"));
            string url = StaticStrings.baseURL + "update-user-status.php?playfab_id=" + GameManager_LudoWar.Instance.playfabManager.PlayFabId;
            WWW www = new WWW(url);
            StartCoroutine(updateUserStatus(www));

            // GameManager_LudoWar.Instance.facebookManager.closeOtpDialog();
            // StartCoroutine(loadSceneMenu());
        }
        else
        {
            otpSubmitInformationText.SetActive(true);
            otpSubmitInformationText.GetComponent<Text>().text = "Incorrect Otp! Verification Failed. ";
        }


    }
    private IEnumerator updateUserStatus(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            if (www.text == "True")
            {
                Debug.Log("User verified : " + www.text);
                GameManager_LudoWar.Instance.facebookManager.closeOtpDialog();
                StartCoroutine(loadSceneMenu());
            }
            else
            {
                otpSubmitInformationText.SetActive(true);
                otpSubmitInformationText.GetComponent<Text>().text = "Status Update failed. ";
                //GameManager_LudoWar.Instance.facebookManager.showOtpDialog();
                Debug.Log("Unable to update user status : " + www.text);
            }
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            otpSubmitInformationText.SetActive(true);
            otpSubmitInformationText.GetComponent<Text>().text = "Status Update failed. ";
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }

    }


    private IEnumerator loadSceneMenu()
    {
        yield return new WaitForSeconds(0.1f);

        if (isInMaster && isInLobby)
        {
            //Debug.Log("Total count of active player : " + PhotonNetwork.countOfPlayers);commented because photon
            SceneManager.LoadScene("MenuScene");
        }
        else
        {
            StartCoroutine(loadSceneMenu());
        }

    }

    public void RegisterNewAccountWithID()
    {
        if (regiterEmail.GetComponent<Text>().text == "" || registerUsername.GetComponent<Text>().text == "" || InputField2.text == "" || registerNickname.GetComponent<Text>().text == "")
        {
            hideobject.gameObject.SetActive(true);
        }
        else
        {
            string email = regiterEmail.GetComponent<Text>().text;
            string password = InputField2.text;
            string nickname = registerNickname.GetComponent<Text>().text;
            string invite = registerInviteCode.GetComponent<Text>().text;
            string username = registerUsername.GetComponent<Text>().text;
            string whatsappNumber = registerWhatsappNumber.GetComponent<Text>().text;
            Debug.Log("Email is : " + email + " Password is : " + password + " Username is : " + username);
            System.Collections.Hashtable postHeader = new System.Collections.Hashtable();
            registerInvalidInput.SetActive(false);

            if (Regex.IsMatch(email, @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$") && nickname.Length > 0 && username.Length >= 10)
            {




            }
            else
            {
                registerInvalidInput.SetActive(true);
                registerInvalidInput.GetComponent<Text>().text = "Invalid input specified";
            }
        }

    }
    string results, status, coin;

    IEnumerator createInitUser(WWW www)
    {
        yield return www;
        Debug.Log(www.text);
        // check for errors
        if (www.error == null)
        {
            string msg = www.text;
            msg = msg.Replace("{", "");
            msg = msg.Replace("}", "");
            msg = msg.Replace("[", "");
            msg = msg.Replace("]", "");
            msg = msg.Replace(@"""", string.Empty);
            results = GetDataValue(msg, "value:");
            status = GetDataValue(msg, "message:");
            coin = GetDataValue(msg, "coin:");
            Debug.Log("AA" + coin);
            Debug.Log("bb" + results);
            GameManager_LudoWar.Instance.coinsCount = int.Parse(coin);

            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }
    string GetDataValue(string data, string index)
    {
        string value = data.Substring(data.IndexOf(index) + index.Length);
        if (value.Contains(","))
            value = value.Remove(value.IndexOf(","));

        return value;
    }
    IEnumerator updateUser(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }
    IEnumerator updateUserCoins(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
        }
        else
        {
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }
    //  }

    // IEnumerator Upload(String PlayfabId) {
    //     Debug.Log("Playfab id in upload : "+PlayfabId);
    //     WWWForm form = new WWWForm();
    //     String emailId = PlayerPrefs.GetString("email_account");
    //     Dictionary<string, string> headers = new Dictionary<string,string>();
    //     headers.Add("Content-Type", "application/json");
    //     // postHeader.Add("api-key", "cda1112Ok5UvAyDRrt934xs7KgVSbY0uiGjecHNfhdqBwPaTmn");
    //     List<IMultipartFormSection> formData = new List<IMultipartFormSection>();
    //     formData.Add(new MultipartFormDataSection("playfab_id=12345678"));
    //     // form.AddField("email", PlayerPrefs.GetString("email_account"));
    //     // form.AddField("password", PlayerPrefs.GetString("password"));
    //     // form.AddField("playfab_id", PlayFabId);
    //     // form.AddField("player_name", GameManager_LudoWar.Instance.nameMy);
    //     // form.AddField("logged_type", PlayerPrefs.GetString("LoggedType"));
    //     // byte[] rawData = form.data;
    //     Debug.Log(PlayerPrefs.GetString("email_account"));
    //     UnityWebRequest www = UnityWebRequest.Post("https://dtsolutions.biz/Ludo-Script/create-users.php", formData);
    //     // www.SetRequestHeader("Content-Type", "application/json");
    //     yield return www.SendWebRequest();

    //     if(www.isNetworkError || www.isHttpError) {
    //         Debug.Log(www.error);
    //     }
    //     else {
    //         Debug.Log("Form upload complete! " + www.downloadHandler.text);
    //     }
    // }

    IEnumerator WaitForRequest(WWW data)
    {
        yield return data; // Wait until the download is done
        Debug.Log(data.error);
        if (data.error != null)
        {
            Debug.Log("Working perfect" + data.text);
            //  MainUI.ShowDebug("There was an error sending request: " + data.error);
        }
        else
        {
            Debug.Log("Not Working" + data.text);
            //  MainUI.ShowDebug("WWW Request: " + data.text);
        }
    }

    public void LinkFacebookAccount()
    {

        /*LinkFacebookAccountRequest request = new LinkFacebookAccountRequest()
        {
            AccessToken = Facebook.Unity.AccessToken.CurrentAccessToken.TokenString,
            ForceLink = true
        };

        PlayFabClientAPI.LinkFacebookAccount(request, (result) =>
        {
            Dictionary<string, string> data = new Dictionary<string, string>();

            data.Add("LoggedType", "Facebook");
            data.Add("FacebookID", Facebook.Unity.AccessToken.CurrentAccessToken.UserId);
            data.Add("PlayerAvatarUrl", GameManager_LudoWar.Instance.avatarMyUrl);
            data.Add(MyPlayerData.PlayerName, GameManager_LudoWar.Instance.nameMy);
            data.Add(MyPlayerData.AvatarIndexKey, "fb");
            data.Add(MyPlayerData.CoinsKey, (GameManager_LudoWar.Instance.myPlayerData.GetCoins() + StaticStrings.CoinsForLinkToFacebook).ToString());
            GameManager_LudoWar.Instance.myAvatarGameObject.GetComponent<Image>().sprite = GameManager_LudoWar.Instance.facebookAvatar;
            GameManager_LudoWar.Instance.myNameGameObject.GetComponent<Text>().text = GameManager_LudoWar.Instance.nameMy;
            GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);

            // GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);
            Debug.Log("FacebookLinkAccount : "+data["FacebookID"]);
            string loggedType = data["LoggedType"];
            string facebookId = data["FacebookID"];

            // Call Api to update user data
            string url = StaticStrings.baseURL+"update-users.php?playfab_id="+GameManager_LudoWar.Instance.playfabManager.PlayFabId+"&avl_coins="+data[MyPlayerData.CoinsKey]+"&logged_type="+loggedType+"&facebook_id="+facebookId;
            WWW www = new WWW(url);
            StartCoroutine(updateUser(www));

            GameManager_LudoWar.Instance.FacebookLinkButton.SetActive(false);
        },
        (error) =>
        {
            Debug.Log("Error linking facebook account: " + error.ErrorMessage + "\n" + error.ErrorDetails);
            GameManager_LudoWar.Instance.connectionLost.showDialog();
        });

        */

    }

    public void LoginWithFacebook()
    {

        /*
        LoginWithFacebookRequest request = new LoginWithFacebookRequest()
        {
            TitleId = PlayFabSettings.TitleId,
            CreateAccount = true,
            AccessToken = Facebook.Unity.AccessToken.CurrentAccessToken.TokenString
        };

        PlayFabClientAPI.LoginWithFacebook(request, (result) =>
        {
            PlayFabId = result.PlayFabId;
            Debug.Log("Got PlayFabID: " + PlayFabId);



            if (result.NewlyCreated)
            {
                Debug.Log("(new account)");
                setInitNewAccountData(true);
                Dictionary<string, string> data1 = new Dictionary<string, string>();
                data1.Add(MyPlayerData.AvatarIndexKey, "fb");
                GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data1);
            }
            else
            {
                CheckIfFirstTitleLogin(PlayFabId, true);
                Debug.Log("(existing account)");
            }


            UpdateUserTitleDisplayNameRequest displayNameRequest = new UpdateUserTitleDisplayNameRequest()
            {
                DisplayName = GameManager_LudoWar.Instance.playfabManager.PlayFabId
            };

            PlayFabClientAPI.UpdateUserTitleDisplayName(displayNameRequest, (response) =>
            {
                Debug.Log("Title Display name updated successfully");
            }, (error) =>
            {
                Debug.Log("Title Display name updated error: " + error.Error);

            }, null);


            Dictionary<string, string> data = new Dictionary<string, string>();

            data.Add("LoggedType", "Facebook");
            data.Add("FacebookID", Facebook.Unity.AccessToken.CurrentAccessToken.UserId);
            if (result.NewlyCreated){
                data.Add("PlayerName", GameManager_LudoWar.Instance.nameMy);
                // Call Backend Api
                string logged_type = data["LoggedType"];
                string facebookId = data["FacebookID"];
                string plr_name = data["PlayerName"];
                string email = "";
                string password = "";
                PlayerPrefs.SetString("referral_code", UnityEngine.Random.Range(100000, 999999).ToString());
                PlayerPrefs.Save();

                string referCode = PlayerPrefs.GetString("referral_code");
                // email="+emailId+"&password="+PlayerPrefs.GetString("password")+"&playfab_id="+PlayFabId+"&player_name="+GameManager_LudoWar.Instance.nameMy+"&logged_type="+PlayerPrefs.GetString("LoggedType")
                string url = StaticStrings.baseURL+"create-users.php?playfab_id="+PlayFabId+"&email="+email+"&password="+password+"&player_name="+plr_name+"&logged_type="+logged_type+"&facebook_id="+facebookId+"&referral_code="+referCode;
                WWW www = new WWW(url);
                StartCoroutine(createInitUser(www));
        }

            else
            {
                GetUserDataRequest getdatarequest = new GetUserDataRequest()
                {
                    PlayFabId = result.PlayFabId,

                };

                PlayFabClientAPI.GetUserData(getdatarequest, (result2) =>
                {

                    Dictionary<string, UserDataRecord> data2 = result2.Data;

                    if (data2.ContainsKey("PlayerName"))
                    {
                        GameManager_LudoWar.Instance.nameMy = data2["PlayerName"].Value;
                    }
                    else
                    {
                        Dictionary<string, string> data5 = new Dictionary<string, string>();
                        data5.Add("PlayerName", GameManager_LudoWar.Instance.nameMy);
                        data5.Add(MyPlayerData.AvatarIndexKey, "fb");
                        GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data5);
                    }
                }, (error) =>
                {
                    Debug.Log("Data updated error " + error.ErrorMessage);
                }, null);
            }
            data.Add("PlayerAvatarUrl", GameManager_LudoWar.Instance.avatarMyUrl);

            GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);
            GetUserReferCode();
            GetPhotonToken();

        },
            (error) =>
            {
                Debug.Log("Error logging in player with custom ID: " + error.ErrorMessage + "\n" + error.ErrorDetails);
                GameManager_LudoWar.Instance.connectionLost.showDialog();
            });
        */
    }


    public void GetUserReferCode()
    {
        string referralUrl = StaticStrings.baseURL + "get-referral-code.php?playfab_id=" + GameManager_LudoWar.Instance.playfabManager.PlayFabId;
        WWW www = new WWW(referralUrl);
        StartCoroutine(getReferCode(www));
    }
    IEnumerator getReferCode(WWW www)
    {
        yield return www;

        // check for errors
        string data1 = www.text;
        Debug.Log("WWW Result!: " + data1);

        if (www.error == null)
        {
            ReferralDetail C = JsonUtility.FromJson<ReferralDetail>(data1);

            for (int i = 0; i < C.data.Count; i++)
            {
                Debug.Log("WWW Result!: " + C.data[i].referral_code);// contains all the data sent from the server
                PlayerPrefs.SetString("referral_code", C.data[i].referral_code);
                PlayerPrefs.SetString("otp_code", C.data[i].otp_code);
                PlayerPrefs.SetString("user_status", C.data[i].status);
                PlayerPrefs.SetString("referral_earnings", C.data[i].referral_earnings);
                PlayerPrefs.Save();
            }
        }
        else
        {
            PlayerPrefs.SetString("referral_code", "NIL");
            PlayerPrefs.SetString("referral_earnings", "NIL");
            PlayerPrefs.Save();

            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
        }
    }

    public void CheckIfFirstTitleLogin(string id, bool fb)
    {

    }

    private string androidUnique()
    {
        AndroidJavaClass androidUnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject unityPlayerActivity = androidUnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject unityPlayerResolver = unityPlayerActivity.Call<AndroidJavaObject>("getContentResolver");
        AndroidJavaClass androidSettingsSecure = new AndroidJavaClass("android.provider.Settings$Secure");
        return androidSettingsSecure.CallStatic<string>("getString", unityPlayerResolver, "android_id");
    }

    public void LoginWithEmailAccount()
    {


        loginInvalidEmailorPassword.SetActive(false);



        string email = "";
        // string password = "";
        string username = "";
        string password = "";
        // Debug.Log("Password Input Field Is : ", InputField.text);
        if (PlayerPrefs.HasKey("email_account") || PlayerPrefs.HasKey("phone_number"))
        {
            //login with username added
            username = PlayerPrefs.GetString("phone_number");
            email = PlayerPrefs.GetString("email_account");
            password = PlayerPrefs.GetString("password");
        }
        else
        {
            //login with username added and email disabled
            // email = loginEmail.GetComponent<Text>().text;
            username = loginEmail.GetComponent<Text>().text;
            // password = loginPassword.GetComponent<Text>().text;
            password = InputField.text;

        }


    }

    public void Login()
    {
        string customId = "";
        if (PlayerPrefs.HasKey("unique_identifier"))
        {
            customId = PlayerPrefs.GetString("unique_identifier");
        }
        else
        {
            customId = System.Guid.NewGuid().ToString();
            PlayerPrefs.SetString("unique_identifier", customId);
        }




        Debug.Log("UNIQUE IDENTIFIER: " + customId);




        // string name = result.PlayFabId;
        // if (PlayerPrefs.HasKey("GuestPlayerName"))
        // {
        //     //name = PlayerPrefs.GetString("GuestPlayerName");
        // }
        // else
        // {
        //     name = "Guest";
        //     for (int i = 0; i < 6; i++)
        //     {
        //         name += UnityEngine.Random.Range(0, 9);
        //     }
        //     PlayerPrefs.SetString("GuestPlayerName", name);
        //     PlayerPrefs.Save();
        //     data.Add("PlayerName", name);
        // }




    }

    public void GetPlayfabFriends()
    {
        /*
        if (alreadyGotFriends)
        {
            Debug.Log("show firneds FFFF");
            if (PlayerPrefs.GetString("LoggedType").Equals("Facebook"))
            {
                fbManager.getFacebookInvitableFriends();
            }
            else
            {

                facebookFriendsMenu.showFriends(null, null, null);
            }
        }
        else
        {
            Debug.Log("IND");
            GetFriendsListRequest request = new GetFriendsListRequest();
            request.IncludeFacebookFriends = true;
            PlayFabClientAPI.GetFriendsList(request, (result) =>
            {

                Debug.Log("Friends list Playfab: " + result.Friends.Count);
                var friends = result.Friends;

                List<string> playfabFriends = new List<string>();
                List<string> playfabFriendsName = new List<string>();
                List<string> playfabFriendsFacebookId = new List<string>();


                chatClient.RemoveFriends(GameManager_LudoWar.Instance.friendsIDForStatus.ToArray());

                List<string> friendsToStatus = new List<string>();


                int index = 0;
                foreach (var friend in friends)
                {

                    playfabFriends.Add(friend.FriendPlayFabId);

                    Debug.Log("Title: " + friend.TitleDisplayName);
                    GetUserDataRequest getdatarequest = new GetUserDataRequest()
                    {
                        PlayFabId = friend.TitleDisplayName,
                    };


                    int ind2 = index;

                    PlayFabClientAPI.GetUserData(getdatarequest, (result2) =>
                    {

                        Dictionary<string, UserDataRecord> data2 = result2.Data;
                        playfabFriendsName[ind2] = data2["PlayerName"].Value;
                        Debug.Log("Added " + data2["PlayerName"].Value);
                        GameManager_LudoWar.Instance.facebookFriendsMenu.updateName(ind2, data2["PlayerName"].Value, friend.TitleDisplayName);

                    }, (error) =>
                    {

                        Debug.Log("Data updated error " + error.ErrorMessage);
                    }, null);

                    playfabFriendsName.Add("");

                    friendsToStatus.Add(friend.FriendPlayFabId);

                    index++;
                }

                GameManager_LudoWar.Instance.friendsIDForStatus = friendsToStatus;

                chatClient.AddFriends(friendsToStatus.ToArray());

                GameManager_LudoWar.Instance.facebookFriendsMenu.addPlayFabFriends(playfabFriends, playfabFriendsName, playfabFriendsFacebookId);

                if (PlayerPrefs.GetString("LoggedType").Equals("Facebook"))
                {
                    fbManager.getFacebookInvitableFriends();
                }
                else
                {
                    GameManager_LudoWar.Instance.facebookFriendsMenu.showFriends(null, null, null);
                }
            }, OnPlayFabError);
        }
        */

    }

    /*
    void OnPlayFabError(PlayFabError error)
    {
        Debug.Log("Playfab Error: " + error.ErrorMessage);
    }
    */
    // #######################  PHOTON  ##########################

    void GetPhotonToken()
    {
        string url = StaticStrings.baseURL + "get-server-status-new.php";
        WWW www = new WWW(url);
        StartCoroutine(getServerStatus(www));

        //PlayFabClientAPI.GetPhotonAuthenticationToken(request, OnPhotonAuthenticationSuccess, OnPlayFabError);
    }

    private IEnumerator getServerStatus(WWW www)
    {
        yield return www;

        // check for errors
        if (www.error == null)
        {
            string data2 = www.text;
            ServerDetail D = JsonUtility.FromJson<ServerDetail>(data2);

            for (int i = 0; i < D.data.Count; i++)
            {
                Debug.Log("Server details: " + D.data[i].status + "app version : " + D.data[i].app_version);// contains all the data sent from the server
                PlayerPrefs.SetString("server_status", D.data[i].status);
                PlayerPrefs.SetString("api_key", D.data[i].api_key);
                PlayerPrefs.SetString("app_version", D.data[i].app_version);
                PlayerPrefs.Save();
            }

            if (PlayerPrefs.GetString("server_status") == "1")
            {

                //             PlayFabClientAPI.GetPhotonAuthenticationToken(request, OnPhotonAuthenticationSuccess, OnPlayFabError);
                Debug.Log("Server is running : " + www.text);
            }
            else
            {
                Debug.Log("App Version Changed: " + www.text);// contains all the data sent from the server
                GameManager_LudoWar.Instance.facebookManager.serverStatusDialog.SetActive(true);
                serverStatusInformationText.GetComponent<Text>().text = "An update is available, please update to continue!";
            }

            //  StartCoroutine(loadSceneMenu());
        }
        else
        {
            Debug.Log("Server is in maintainence: " + www.text);// contains all the data sent from the server
            GameManager_LudoWar.Instance.facebookManager.serverStatusDialog.SetActive(true);
            serverStatusInformationText.GetComponent<Text>().text = "Hi! Our server is in maintainence, will get back soon.";
            //  GameManager_LudoWar.Instance.dialogNew.dialogTxt.GetComponent<Text>().text = www.text;
        }





    }

    public void QuitApp()
    {
        Application.Quit(); ;
    }



    //public void connectToChat()
    //{
    //    chatClient = new ChatClient(this);
    //    GameManager_LudoWar.Instance.chatClient = chatClient;
    //    ExitGames.Client.Photon.Chat.AuthenticationValues authValues = new ExitGames.Client.Photon.Chat.AuthenticationValues();
    //    authValues.UserId = this.PlayFabId;
    //    authValues.AuthType = ExitGames.Client.Photon.Chat.CustomAuthenticationType.Custom;
    //    authValues.AddAuthParameter("username", this.PlayFabId);
    //    authValues.AddAuthParameter("Token", authToken);
    //    chatClient.Connect(StaticStrings.PhotonChatID, "1.0", authValues);
    //}commented because photon


    //public override void OnPhotonCustomRoomPropertiesChanged(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    //{

    //    Debug.Log("Custom properties changed: " + DateTime.Now.ToString());
    //}commented because photon


    //public void OnConnected()
    //{
    //    Debug.Log("Photon Chat connected!!!");
    //    chatClient.Subscribe(new string[] { "invitationsChannel" });
    //}commented because photon

    //public override void OnPhotonPlayerDisconnected(PhotonPlayer player)
    //{
    //    GameManager_LudoWar.Instance.opponentDisconnected = true;

    //    GameManager_LudoWar.Instance.invitationID = "";

    //    if (GameManager_LudoWar.Instance.controlAvatars != null)
    //    {
    //        Debug.Log("PLAYER DISCONNECTED " + player.NickName);
    //        if (PhotonNetwork.room.PlayerCount > 1)
    //        {
    //            GameManager_LudoWar.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
    //        }
    //        else
    //        {
    //            GameManager_LudoWar.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = false;
    //        }


    //        int index = GameManager_LudoWar.Instance.opponentsIDs.IndexOf(player.NickName);
    //        //PhotonNetwork.room.IsOpen = true;
    //        GameManager_LudoWar.Instance.controlAvatars.PlayerDisconnected(index);
    //    }
    //}commented because photon

    public void showMenu()
    {
        menuCanvas.gameObject.SetActive(true);

        playerName.GetComponent<Text>().text = GameManager_LudoWar.Instance.nameMy;

        if (GameManager_LudoWar.Instance.avatarMy != null)
            playerAvatar.GetComponent<Image>().sprite = GameManager_LudoWar.Instance.avatarMy;

        splashCanvas.SetActive(false);
    }

    public void OnSubscribed(string[] channels, bool[] results)
    {
        Debug.Log("Subscribed to CHAT - set online status!");
        //chatClient.SetOnlineStatus(ChatUserStatus.Online);commented because photon
    }


    public void challengeFriend(string id, string message)
    {
        //if (GameManager_LudoWar.Instance.invitationID.Length == 0 || !GameManager_LudoWar.Instance.invitationID.Equals(id))
        //{
        //chatClient.SendPrivateMessage(id, "INVITE_TO_PLAY_PRIVATE;" + /*id + this.PlayFabId + ";" +*/ GameManager_LudoWar.Instance.nameMy + ";" + message);commented because photon
        GameManager_LudoWar.Instance.invitationID = id;
        Debug.Log("Send invitation to: " + id);
        // }
    }

    string roomname;
    public void OnPrivateMessage(string sender, object message, string channelName)
    {
        if (!sender.Equals(this.PlayFabId))
        {
            if (message.ToString().Contains("INVITE_TO_PLAY_PRIVATE"))
            {
                GameManager_LudoWar.Instance.invitationID = sender;

                string[] messageSplit = message.ToString().Split(';');
                string whoInvite = messageSplit[1];
                string payout = messageSplit[2];
                string roomID = messageSplit[3];
                GameManager_LudoWar.Instance.payoutCoins = int.Parse(payout);
                //GameManager_LudoWar.Instance.invitationDialog.GetComponent<PhotonChatListener>().showInvitationDialog(0, whoInvite, payout, roomID, 0);commented because photon
            }
        }

        if ((GameManager_LudoWar.Instance.invitationID.Length == 0 || !GameManager_LudoWar.Instance.invitationID.Equals(sender)))
        {

        }
        else
        {
            GameManager_LudoWar.Instance.invitationID = "";
        }
    }

    public void join()
    {
        //PhotonNetwork.JoinRoom(roomname);commented because photon
    }

    //public void DebugReturn(DebugLevel level, string message)
    //{

    //}commented because photon

    //public void OnChatStateChange(ChatState state)
    //{

    //}commented because photon


    //public override void OnDisconnectedFromPhoton()
    //{
    //    Debug.Log("Disconnected from photon");

    //}commented because photon

    //public void DisconnecteFromPhoton()
    //{
    //    PhotonNetwork.Disconnect();
    //}commented because photon

    public void switchUser()
    {
        GameManager_LudoWar.Instance.playfabManager.destroy();
        GameManager_LudoWar.Instance.facebookManager.destroy();
        GameManager_LudoWar.Instance.connectionLost.destroy();
        //GameManager_LudoWar.Instance.adsScript.destroy();
        GameManager_LudoWar.Instance.avatarMy = null;
        GameManager_LudoWar.Instance.logged = false;
        GameManager_LudoWar.Instance.resetAllData();
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("LoginSplash");
    }

    public void OnDisconnected()
    {
        Debug.Log("Chat disconnected - Reconnect");
        //connectToChat();commented because photon
    }



    public void OnGetMessages(string channelName, string[] senders, object[] messages)
    {

    }

    public void OnUnsubscribed(string[] channels)
    {

    }


    public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
    {
        Debug.Log("STATUS UPDATE CHAT!");
        Debug.Log("Status change for: " + user + " to: " + status);

        bool foundFriend = false;
        for (int i = 0; i < GameManager_LudoWar.Instance.friendsStatuses.Count; i++)
        {
            string[] friend = GameManager_LudoWar.Instance.friendsStatuses[i];
            if (friend[0].Equals(user))
            {
                GameManager_LudoWar.Instance.friendsStatuses[i][1] = "" + status;
                foundFriend = true;
                break;
            }
        }

        if (!foundFriend)
        {
            GameManager_LudoWar.Instance.friendsStatuses.Add(new string[] { user, "" + status });
        }

        if (GameManager_LudoWar.Instance.facebookFriendsMenu != null)
            GameManager_LudoWar.Instance.facebookFriendsMenu.updateFriendStatus(status, user);
    }

    //public override void OnConnectedToMaster()
    //{
    //    isInMaster = true;

    //    PhotonNetwork.playerName = PlayerPrefs.GetString("N") + "|" + PlayerPrefs.GetString("PID");

    //    PhotonNetwork.JoinLobby();

    //}commented because photon

    //public override void OnJoinedLobby()
    //{

    //    isInLobby = true;
    //}commented because photon

    public void JoinRoomAndStartGame()
    {
        //ExitGames.Client.Photon.Hashtable expectedCustomRoomProperties = new ExitGames.Client.Photon.Hashtable() {
        //    {"m", GameManager_LudoWar.Instance.mode.ToString() +  GameManager_LudoWar.Instance.type.ToString() + GameManager_LudoWar.Instance.payoutCoins.ToString()}
        // };commented because photon

        //StartCoroutine(TryToJoinRandomRoom(expectedCustomRoomProperties));commented because photon

        //PhotonNetwork.JoinRandomRoom(expectedCustomRoomProperties, 0);
    }

    //public IEnumerator TryToJoinRandomRoom(ExitGames.Client.Photon.Hashtable roomOptions)
    //{
    //    while (true)
    //    {

    //        if (isInLobby && isInMaster)
    //        {
    //            Debug.Log("Joinging Random");
    //            //PhotonNetwork.JoinRandomRoom(roomOptions, 0);commented because photon
    //            break;
    //        }
    //        else
    //        {
    //            yield return new WaitForSeconds(0.2f);
    //        }
    //    }
    //}commented because photon


    public void OnPhotonRandomJoinFailed()
    {
        //RoomOptions roomOptions = new RoomOptions();commented because photon
        //roomOptions.CustomRoomPropertiesForLobby = new String[] { "m", "v" };commented because photon



        // GameManager_LudoWar.Instance.dialogPlayer.SetActive(true);
        string BotMoves = generateBotMoves();

        //roomOptions.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable() {
        //    { "m", GameManager_LudoWar.Instance.mode.ToString() +  GameManager_LudoWar.Instance.type.ToString() + GameManager_LudoWar.Instance.payoutCoins.ToString()},
        //    {"bt", BotMoves},
        //    {"fp", UnityEngine.Random.Range(0, GameManager_LudoWar.Instance.requiredPlayers)}
        // };

        Debug.Log("Create Room: " + GameManager_LudoWar.Instance.mode.ToString() + GameManager_LudoWar.Instance.type.ToString() + GameManager_LudoWar.Instance.payoutCoins.ToString());
        //roomOptions.MaxPlayers = (byte)GameManager_LudoWar.Instance.requiredPlayers;
        //roomOptions.IsVisible = true;

        //StartCoroutine(TryToCreateGameAfterFailedToJoinRandom(roomOptions));

    }

    public string generateBotMoves()
    {
        GameManager_LudoWar.Instance.isPlayingWithComputer = true;
        if (GameManager_LudoWar.Instance.isLocalMultiplayer)
        {
            GameManager_LudoWar.Instance.payoutCoins = 0;
        }
        // Generate BOT moves
        string BotMoves = "";
        int BotCount = 100;
        int count = 0;
        int step = 0;
        // Generate dice values
        for (int i = 0; i < BotCount; i++)
        {
            if (i == 3 || i == 6 || i == 14 || i == 21 || i == 25 || i == 26 || i == 30 || i == 36 || i == 37 || i == 40 || i == 44 || i == 45 || i == 49 || i == 55 || i == 56)
            {
                step = 6;
            }
            else
            {
                step = UnityEngine.Random.Range(1, 7);
                if (step == 6)
                {
                    if (count == 2)
                    {
                        step = UnityEngine.Random.Range(1, 6);
                        count = 0;
                    }
                    count++;
                }
                else
                {
                    count = 0;
                }
            }
            BotMoves += (step).ToString();
            if (i < BotCount - 1)
            {
                BotMoves += ",";
            }
        }

        BotMoves += ";";

        // Generate delays
        float minValue = GameManager_LudoWar.Instance.playerTime / 10;
        if (minValue < 1.5f) minValue = 1.5f;
        for (int i = 0; i < BotCount; i++)
        {
            BotMoves += (UnityEngine.Random.Range(minValue, GameManager_LudoWar.Instance.playerTime / 8)).ToString();
            if (i < BotCount - 1)
            {
                BotMoves += ",";
            }
        }
        Debug.Log("BotMoves   " + BotMoves);
        return BotMoves;
    }

    public void extractBotMoves(string data)
    {
        GameManager_LudoWar.Instance.botDiceValues = new List<int>();
        GameManager_LudoWar.Instance.botDelays = new List<float>();
        string[] d1 = data.Split(';');


        string[] diceValues = d1[0].Split(',');
        for (int i = 0; i < diceValues.Length; i++)
        {
            GameManager_LudoWar.Instance.botDiceValues.Add(int.Parse(diceValues[i]));
        }

        string[] delays = d1[1].Split(',');
        for (int i = 0; i < delays.Length; i++)
        {
            GameManager_LudoWar.Instance.botDelays.Add(float.Parse(delays[i]));
        }
    }

    public void OnLeftLobby()
    {
        isInLobby = false;
        isInMaster = false;
    }

    //public IEnumerator TryToCreateGameAfterFailedToJoinRandom(RoomOptions roomOptions)
    //{
    //    while (true)
    //    {
    //        if (isInLobby && isInMaster)
    //        {
    //            PhotonNetwork.CreateRoom(null, roomOptions, TypedLobby.Default);


    //            break;
    //        }
    //        else
    //        {
    //            yield return new WaitForSeconds(0.05f);
    //        }
    //    }
    //}


    //public override void OnJoinedRoom()
    //{

    //    Debug.Log("OnJoinedRoom");


    //    if (PhotonNetwork.room.CustomProperties.ContainsKey("bt"))
    //    {
    //        extractBotMoves(PhotonNetwork.room.CustomProperties["bt"].ToString());
    //    }

    //    if (PhotonNetwork.room.CustomProperties.ContainsKey("fp"))
    //    {
    //        GameManager_LudoWar.Instance.firstPlayerInGame = int.Parse(PhotonNetwork.room.CustomProperties["fp"].ToString());
    //    }
    //    else
    //    {
    //        GameManager_LudoWar.Instance.firstPlayerInGame = 0;
    //    }

    //    GameManager_LudoWar.Instance.avatarOpponent = null;

    //    Debug.Log("Players in room " + PhotonNetwork.room.PlayerCount);

    //    GameManager_LudoWar.Instance.currentPlayersCount = 1;

    //    GameManager_LudoWar.Instance.controlAvatars.setCancelButton();
    //    if (PhotonNetwork.room.PlayerCount == 1)
    //    {
    //        GameManager_LudoWar.Instance.roomOwner = true;
    //        WaitForNewPlayer();
    //    }
    //    else if (PhotonNetwork.room.PlayerCount >= GameManager_LudoWar.Instance.requiredPlayers)
    //    {
    //        PhotonNetwork.room.IsOpen = false;
    //        PhotonNetwork.room.IsVisible = false;
    //    }

    //    if (!roomOwner)
    //    {
    //        GameManager_LudoWar.Instance.backButtonMatchPlayers.SetActive(false);

    //        for (int i = 0; i < PhotonNetwork.otherPlayers.Length; i++)
    //        {

    //            int ii = i;
    //            int index = GetFirstFreeSlot();


    //            string otherID = PhotonNetwork.otherPlayers[ii].NickName;

    //            /*
    //            PlayFabClientAPI.GetUserData(getdatarequest, (result) =>
    //            {
    //                Dictionary<string, UserDataRecord> data = result.Data;

    //                if (data.ContainsKey("LoggedType"))
    //                {
    //                    if (data["LoggedType"].Value.Equals("Facebook"))
    //                    {
    //                        bool fbAvatar = true;
    //                        int avatarIndex = 0;
    //                        if (!data[MyPlayerData.AvatarIndexKey].Value.Equals("fb"))
    //                        {
    //                            fbAvatar = false;
    //                            avatarIndex = int.Parse(data[MyPlayerData.AvatarIndexKey].Value.ToString());
    //                        }
    //                        getOpponentData(data, index, fbAvatar, avatarIndex, otherID);
    //                    }
    //                    else
    //                    {
    //                        if (data.ContainsKey("PlayerName"))
    //                        {
    //                            GameManager_LudoWar.Instance.opponentsNames[index] = data["PlayerName"].Value;
    //                            //GameManager_LudoWar.Instance.controlAvatars.PlayerJoined(index);
    //                            bool fbAvatar = true;
    //                            int avatarIndex = 0;
    //                            if (!data[MyPlayerData.AvatarIndexKey].Value.Equals("fb"))
    //                            {
    //                                fbAvatar = false;
    //                                avatarIndex = int.Parse(data[MyPlayerData.AvatarIndexKey].Value.ToString());
    //                            }
    //                            getOpponentData(data, index, fbAvatar, avatarIndex, otherID);
    //                        }
    //                        else
    //                        {
    //                            Debug.Log("ERROR");
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    Debug.Log("ERROR");
    //                }

    //            }, (error) =>
    //            {
    //                Debug.Log("Get user data error: " + error.ErrorMessage);
    //            }, null);
    //        }*/
    //            string name = otherID.Split('|')[0].ToString();
    //            string otherId = otherID.Split('|')[1].ToString();
    //            getOpponentData(name, otherId, index);

    //        }
    //    }
    //}commented because photon




    public void CreatePrivateRoom()
    {
        GameManager_LudoWar.Instance.JoinedByID = false;
        //RoomOptions roomOptions = new RoomOptions();commented because photon
        //roomOptions.MaxPlayers = 4;commented because photon


        string roomName = "";
        for (int i = 0; i < 8; i++)
        {
            roomName = roomName + UnityEngine.Random.Range(0, 10);
        }

        //roomOptions.CustomRoomPropertiesForLobby = new String[] { "pc" };
        //roomOptions.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable() {
        //    { "pc", GameManager_LudoWar.Instance.payoutCoins}
        // };
        //Debug.Log("Private room name: " + roomName);
        //PhotonNetwork.CreateRoom(roomName, roomOptions, TypedLobby.Default);commented because photon
    }

    //public override void OnCreatedRoom()
    //{
    //    Debug.Log("OnCreatedRoom");
    //    roomOwner = true;
    //    GameManager_LudoWar.Instance.roomOwner = true;
    //    GameManager_LudoWar.Instance.currentPlayersCount = 1;
    //    GameManager_LudoWar.Instance.controlAvatars.updateRoomID(PhotonNetwork.room.Name);
    //}commented because photon

    //public override void OnLeftRoom()
    //{
    //    Debug.Log("OnLeftRoom called");
    //    roomOwner = false;
    //    GameManager_LudoWar.Instance.roomOwner = false;
    //    GameManager_LudoWar.Instance.resetAllData();
    //}commented because photon

    public int GetFirstFreeSlot()
    {
        int index = 0;
        for (int i = 0; i < GameManager_LudoWar.Instance.opponentsIDs.Count; i++)
        {
            if (GameManager_LudoWar.Instance.opponentsIDs[i] == null)
            {
                index = i;
                break;
            }
        }
        return index;
    }

    //public override void OnPhotonCreateRoomFailed(object[] codeAndMsg)
    //{
    //    Debug.Log("Failed to create room");
    //    CreatePrivateRoom();
    //}commented because photon

    //public override void OnPhotonJoinRoomFailed(object[] codeAndMsg)
    //{
    //    Debug.Log("Failed to join room");

    //    if (GameManager_LudoWar.Instance.type == MyGameType.Private)
    //    {
    //        if (GameManager_LudoWar.Instance.controlAvatars != null)
    //        {
    //            GameManager_LudoWar.Instance.controlAvatars.ShowJoinFailed(codeAndMsg[1].ToString());
    //        }
    //    }
    //    else
    //    {
    //        GameManager_LudoWar.Instance.facebookManager.startRandomGame();
    //    }
    //}commented because photon

    private void GetPlayerDataRequest(string playerID)
    {

    }

    //public override void OnPhotonPlayerConnected(PhotonPlayer newPlayer)commented because photon
    //{
    //    CancelInvoke("StartGameWithBots");

    //    Debug.Log("  New Player  " + newPlayer.NickName);
    //    //Debug.Log(PhotonNetwork.room.PlayerCount);
    //    //if (PhotonNetwork.room.PlayerCount >= GameManager_LudoWar.Instance.requiredPlayers)
    //    //{
    //    //    PhotonNetwork.room.IsOpen = false;
    //    //    PhotonNetwork.room.IsVisible = false;
    //    //}

    //    //if (PhotonNetwork.room.PlayerCount > 1)
    //    //{
    //    //    GameManager_LudoWar.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
    //    //}
    //    //else
    //    //{
    //    //    GameManager_LudoWar.Instance.controlAvatars.startButtonPrivate.GetComponent<Button>().interactable = true;
    //    //}

    //    int index = GetFirstFreeSlot();


    //    /*
    //    PlayFabClientAPI.GetUserData(getdatarequest, (result) =>
    //    {
    //        Dictionary<string, UserDataRecord> data = result.Data;

    //        if (data.ContainsKey("LoggedType"))
    //        {
    //            if (data["LoggedType"].Value.Equals("Facebook"))
    //            {
    //                bool fbAvatar = true;
    //                int avatarIndex = 0;
    //                if (!data[MyPlayerData.AvatarIndexKey].Value.Equals("fb"))
    //                {
    //                    fbAvatar = false;
    //                    avatarIndex = int.Parse(data[MyPlayerData.AvatarIndexKey].Value.ToString());
    //                }
    //                getOpponentData(data, index, fbAvatar, avatarIndex, newPlayer.NickName);
    //            }
    //            else
    //            {
    //                if (data.ContainsKey("PlayerName"))
    //                {
    //                    GameManager_LudoWar.Instance.opponentsNames[index] = data["PlayerName"].Value;
    //                    //GameManager_LudoWar.Instance.controlAvatars.PlayerJoined(index);
    //                    bool fbAvatar = true;
    //                    int avatarIndex = 0;
    //                    if (!data[MyPlayerData.AvatarIndexKey].Value.Equals("fb"))
    //                    {
    //                        fbAvatar = false;
    //                        avatarIndex = int.Parse(data[MyPlayerData.AvatarIndexKey].Value.ToString());
    //                    }
    //                    getOpponentData(data, index, fbAvatar, avatarIndex, newPlayer.NickName);
    //                }
    //                else
    //                {
    //                    Debug.Log("ERROR");
    //                }
    //            }
    //        }
    //        else
    //        {
    //            Debug.Log("ERROR");
    //        }

    //    }, (error) =>
    //    {
    //        Debug.Log("Get user data error: " + error.ErrorMessage);
    //    }, null);
    //    */

    //    getOpponentData(newPlayer.NickName.Split('|')[0].ToString(), newPlayer.NickName.Split('|')[1].ToString(), index);

    //}commented because photon

    private void getOpponentData(string playername, string id, int index)
    {

        GameManager_LudoWar.Instance.opponentsNames[index] = playername;

        GameManager_LudoWar.Instance.opponentsIDs[index] = id;

        string picurl = StaticStrings.baseURL + "storage/Profile/pp" + id + ".jpg";
        if (picurl.Length > 10)
            StartCoroutine(loadImageOpponent(picurl, index, id));

    }

    public IEnumerator loadImageOpponent(string url, int index, string id)
    {
        Debug.Log(url);
        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
        {
            yield return www.SendWebRequest();

            if (www.isHttpError || www.isNetworkError || www.isNetworkError)
            {
                Debug.Log(www.error.ToString());
         StartCoroutine(       loadImageOpponent("https://xp.io/storage/11gJNQrl.png", index,id));
            }
            else
            {
                Texture2D tex = ((DownloadHandlerTexture)www.downloadHandler).texture;
                Sprite Pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);

                GameManager_LudoWar.Instance.opponentsAvatars[index] = Pic;
                GameManager_LudoWar.Instance.controlAvatars.PlayerJoined(index, id);
            }
        }
    }

   
    
}
