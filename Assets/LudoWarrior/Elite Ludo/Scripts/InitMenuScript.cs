using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
//using ExitGames.Client.Photon.Chat;commented because photon
using UnityEngine.SceneManagement;

using SimpleJSON;
using UnityEngine.Networking;
using System.Collections.Generic;
//using Garlic.Plugins.Webview;
//using Garlic.Plugins.Webview.Utils;
#if UNITY_ANDROID || UNITY_IOS
using UnityEngine.Advertisements;
#endif
using AssemblyCSharp;

public class InitMenuScript : MonoBehaviour
{
    public GameObject botNotice;
    public GameObject botTimer;
    public GameObject rateWindow;
    public GameObject FacebookLinkReward;
    public GameObject rewardDialogText;
    public GameObject FacebookLinkButton;
    public GameObject playerName;
    public GameObject videoRewardText;
    public GameObject playerAvatar;
    public GameObject fbFriendsMenu;
    public GameObject matchPlayer;
    public GameObject backButtonMatchPlayers;
    public GameObject MatchPlayersCanvas;
    public GameObject menuCanvas;
    public GameObject tablesCanvas;
    public GameObject gameTitle;
    public GameObject changeDialog;
    public GameObject inputNewName;
    public GameObject tooShortText;
    public GameObject coinsText;
    public GameObject coinsTextShop;
    public GameObject coinsTab;
    public GameObject TheMillButton;
    public GameObject dialog;
    public GameObject termsbtn;
    public GameObject privacyBtn;
    public GameObject dialogNew;
    public GameObject dialogfailedtofindplayers;
    public GameObject dialogPlayers;
    public GameObject easyPlayLoginDialog;
    public GameObject easyPlayWalletDialog;
    public GameObject addCoinsNofitications;
    public GameObject addMoneyView;
    // Use this for initialization
    public List<GameObject> GameConfigurationScreens;
    public GameObject computerGame;
    public GameObject FourPlayerMenuButton;
    public String urlText;
    public String termsUrl;
    public String privacyUrl;
    public AudioSource BackgroundSound;
    public AudioClip BackgroundSfx;
    //public Font f;
    public Sprite DefAvatar;
    public Text coinsInfo;
    public Text NoticeDetails;
    public Text TwoplayerOnline;
    public Text FourplayerOnline;

    public int botEnebal;

    public static InitMenuScript inst;

    [SerializeField]
    List<string> nameList = new List<string>();
    public Sprite[] avatarSprites;

    void Start()
    {
        inst = this;
        StartCoroutine(Details());
        //Text[] fonts = FindObjectsOfType<Text>();
        //for (int i = 0; i < fonts.Length; i++)
        //    fonts[i].font = f;
        // GarlicWebview.Instance.SetCallbackInterface(new GarlicWebviewCallbackReceiver());
        //playerName.GetComponent<Text>().text = PlayerPrefs.GetString("g_name", "JHon");

        // PlayerPrefs.SetInt(StaticStrings.SoundsKey,0);
        // PlayerPrefs.SetInt(StaticStrings.MusicKey,0);
        // PlayerPrefs.Save();
        // if (PlayerPrefs.GetInt(StaticStrings.MusicKey, 0) == 0)
        // {
        //     AudioListener.volume = 1;
        // }
        // else
        // {
        //     AudioListener.volume = 0;
        // }

        FacebookLinkReward.GetComponent<Text>().text = "+ " + StaticStrings.CoinsForLinkToFacebook;

        if (!StaticStrings.isFourPlayerModeEnabled)
        {
            FourPlayerMenuButton.SetActive(false);
        }

        GameManager_LudoWar.Instance.FacebookLinkButton = FacebookLinkButton;
        
        // GameManager_LudoWar.Instance.avatarMy = DefAvatar;
        GameManager_LudoWar.Instance.type = MyGameType.TwoPlayer;
        GameManager_LudoWar.Instance.dialog = dialog;
        if (GameManager_LudoWar.Instance.avatarMy != null)
        {
            playerAvatar.GetComponent<Image>().sprite = GameManager_LudoWar.Instance.avatarMy;

            PanelAvatar.sprite = GameManager_LudoWar.Instance.avatarMy;
        }
        GameManager_LudoWar.Instance.easyLoginDialog = easyPlayLoginDialog;
        GameManager_LudoWar.Instance.easyWalletDialog = easyPlayWalletDialog;
        GameManager_LudoWar.Instance.objectGame = dialogNew;
        GameManager_LudoWar.Instance.dialogPlayer = dialogPlayers;
        GameManager_LudoWar.Instance.dialogFails = dialogfailedtofindplayers;
        videoRewardText.GetComponent<Text>().text = "+" + StaticStrings.rewardForVideoAd;
        GameManager_LudoWar.Instance.tablesCanvas = tablesCanvas;
        // GameManager_LudoWar.Instance.facebookFriendsMenu = fbFriendsMenu.GetComponent<FacebookFriendsMenu>(); ;
        GameManager_LudoWar.Instance.matchPlayerObject = matchPlayer;
        GameManager_LudoWar.Instance.backButtonMatchPlayers = backButtonMatchPlayers;
//        playerName.GetComponent<Text>().text = GameManager_LudoWar.Instance.nameMy;
        GameManager_LudoWar.Instance.MatchPlayersCanvas = MatchPlayersCanvas;
        GameManager_LudoWar.Instance.gameSceneStarted = false;

        //if (PlayerPrefs.GetString("LoggedType").Equals("Facebook"))
        //{
        //    FacebookLinkButton.SetActive(false);
        //}

        if (GameManager_LudoWar.Instance.avatarMy != null)
            playerAvatar.GetComponent<Image>().sprite = GameManager_LudoWar.Instance.avatarMy;

        GameManager_LudoWar.Instance.myAvatarGameObject = playerAvatar;
        GameManager_LudoWar.Instance.myNameGameObject = playerName;

        GameManager_LudoWar.Instance.coinsTextMenu = coinsText;
        GameManager_LudoWar.Instance.coinsTextShop = coinsTextShop;
        GameManager_LudoWar.Instance.initMenuScript = this;

        if (StaticStrings.hideCoinsTabInShop)
        {
            coinsTab.SetActive(false);
        }

#if UNITY_WEBGL
        coinsTab.SetActive(false);
#endif

        rewardDialogText.GetComponent<Text>().text = "1 Video = " + StaticStrings.rewardForVideoAd + " Coins";
//        coinsText.GetComponent<Text>().text = GameManager_LudoWar.Instance.myPlayerData.GetCoins() + "";
        //Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
        //Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;



        //AdsManager.Instance.adsScript.ShowAd(AdLocation.GameStart);

        if (PlayerPrefs.GetInt("GamesPlayed", 1) % 8 == 0 && PlayerPrefs.GetInt("GameRated", 0) == 0)
        {
            // rateWindow.SetActive(true);
            PlayerPrefs.SetInt("GamesPlayed", PlayerPrefs.GetInt("GamesPlayed", 1) + 1);
        }

        //Call Api to get bid values
        /*    string url = StaticStrings.baseURL + "get-bid-values.php";
            WWW www = new WWW(url);
            StartCoroutine(WaitForRequest(www));
            Debug.Log("Full Url to control : " + url);
        */
        // Call Api to get commision value
        //getPayoutCommision();
        if (PlayerPrefs.GetString("pic_url").Length > 12)
            StartCoroutine(LoadPro_pic(PlayerPrefs.GetString("pic_url")));

       
    }
    public Transform CoinList;
    public GameObject LoadingScreen,CoinLister;
    public IEnumerator Details()
    {
     
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        string url = StaticStrings.baseURL + "api/player/details";

    //    print(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();

          
            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString()); LoadingScreen.SetActive(false);
            }
           
            else 
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);

                // Debug.Log("log=======" + handshake.downloadHandler.text);
                LoadingScreen.SetActive(false);
                if (jsonNode["message"] == "All Details Fetched Successfully")
                {
                    int playersTwo = UnityEngine.Random.Range(50, 99);
                    TwoplayerOnline.text = "Online Player - 10" + playersTwo;
                    int playersfour = UnityEngine.Random.Range(50, 99);
                    FourplayerOnline.text = "Online Player - 4" + playersfour;

                    int TotalCoins = 0;
                    string str = jsonNode["playerdata"]["playcoin"].Value;
                   

                    if (str.Equals("null"))
                    {
                        TotalCoins = int.Parse(jsonNode["playerdata"]["totalcoin"].Value.ToString());

                    }
                    else
                    {
                       
                        TotalCoins = int.Parse( jsonNode["playerdata"]["playcoin"].Value);
                    }

                    TotalCoins = jsonNode["playerdata"]["playcoin"].Value == null ? int.Parse(jsonNode["playerdata"]["totalcoin"].Value.ToString())
                       : int.Parse(jsonNode["playerdata"]["playcoin"].Value.ToString());
                    
                    coinsText.GetComponent<Text>().text = TotalCoins.ToString();
                    GameManager_LudoWar.Instance.TotalCoins = TotalCoins;
                    coinsText.GetComponent<Text>().text = TotalCoins.ToString();
                    PlayerPrefs.SetInt("Coins", TotalCoins);
                    int Refercode = jsonNode["playerdata"]["refer_code"];
                    int SignupBonus = jsonNode["gameconfig"]["signup_bonus"];

                    // Debug.Log("This is player refer code" + Refercode);
                    PlayerPrefs.SetInt("ReferCode", Refercode);
                    PlayerPrefs.SetInt("SignupBonus", SignupBonus);
                    PlayerPrefs.SetString("GameName", jsonNode["gameconfig"]["website_name"]);
                    NoticeDetails.GetComponent<Text>().text = jsonNode["gameconfig"]["notification"].ToString();
                    for (int f = 0; f < CoinList.childCount; f++)
                        Destroy(CoinList.GetChild(f).gameObject);
                    for (int s = 0; s < jsonNode["shop_coin"].Count; s++)
                    {
                    GameObject Cl =     Instantiate(CoinLister,CoinList);
                        Cl.GetComponent<BuyItemControl>().SetBuyData(jsonNode["shop_coin"][s]["shop_coin"].Value);
                   
                    }

                    if (jsonNode["gameconfig"]["min_withdraw"].Value.ToString() != "null" && !string.IsNullOrEmpty(jsonNode["gameconfig"]["min_withdraw"].Value.ToString()))
                        PlayerPrefs.SetInt("MW", int.Parse(jsonNode["gameconfig"]["min_withdraw"].Value.ToString()));
                    else
                    {
                        PlayerPrefs.SetInt("MW", 50);
                    }
                    YoutubeLink = jsonNode["gameconfig"]["youtube_link"].Value.ToString();
                    WhatsappLink = jsonNode["gameconfig"]["whatsapp_link"].Value.ToString();
                    //FacebookLink = jsonNode["gameconfig"]["facebook"].Value.ToString();
                    PrivacyPolicyLink = jsonNode["gameconfig"]["website_url"].Value.ToString();
                    ContactUSLink = jsonNode["gameconfig"]["pemail"].Value.ToString();
                    botEnebal = int.Parse( jsonNode["gameconfig"]["bot_status"].Value);
                    if (!string.IsNullOrEmpty(jsonNode["playerdata"]["accountHolder"].Value) && jsonNode["playerdata"]["accountHolder"].Value != "null")
                    {
                        PlayerPrefs.SetString("HN", jsonNode["playerdata"]["accountHolder"].Value);
                        PlayerPrefs.SetString("AN", jsonNode["playerdata"]["accountNumber"].Value);
                        PlayerPrefs.SetString("IFSC", jsonNode["playerdata"]["ifsc"].Value);
                        PlayerPrefs.SetString("Bank", "YES");
                    }
                    else
                    {
                        PlayerPrefs.SetString("Bank", "NO");

                    }
                   
                    if (jsonNode["gameconfig"]["commission"].Value != "null" && !string.IsNullOrEmpty(jsonNode["gameconfig"]["commission"].Value))
                        PlayerPrefs.SetFloat("Comm", float.Parse(jsonNode["gameconfig"]["commission"].Value));
                    int[] bidVals = new int[jsonNode["bidvalues"].Count];
                    for (int i = 0; i < jsonNode["bidvalues"].Count; i++)
                    {
                   
                        bidVals[i] = int.Parse(jsonNode["bidvalues"][i]["bid_value"].Value);
                        StaticStrings.bidValues = bidVals;
                        StaticStrings.bidValuesStrings[i] = bidVals[i].ToString();
                    }

                    if (jsonNode["playerdata"]["photo"].Value.ToString() != "null")
                    {       PlayerPrefs.SetString("pic_name", jsonNode["playerdata"]["photo"].Value.ToString());
                        FindObjectOfType<EditProfileController>().LoadImageProfile();
                    }
                    playerName.GetComponent<Text>().text = PlayerPrefs.GetString("g_name");
                    DataArray[0] = jsonNode["playerdata"]["wincoin"].Value.ToString();
                    DataArray[1] = jsonNode["playerdata"]["GamePlayed"].Value.ToString();
                    DataArray[2] = jsonNode["playerdata"]["totalcoin"].Value.ToString();

                    DataArray[3] = jsonNode["playerdata"]["twoPlayWin"].Value.ToString();
                    DataArray[4] = jsonNode["playerdata"]["FourPlayWin"].Value.ToString();
                    DataArray[5] = DataArray[1];

                    FillProPanel();
                }


            }
        }
        yield return new WaitForSeconds(4f);
        StartCoroutine(Details());
        }




    public string[] DataArray = new string[7];

    public IEnumerator LoadPro_pic(string url)
    {
        using (UnityWebRequest handshake = UnityWebRequestTexture.GetTexture(url))
        {
            yield return handshake.SendWebRequest();

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else 
            {
                // Texture2D tex = DownloadHandlerTexture.GetContent(handshake);
                // Sprite Pic = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                // playerAvatar.GetComponent<Texture>().sprite = Pic;
                // GameManager_LudoWar.Instance.avatarMy = Pic;
                // PanelAvatar.sprite = Pic;
            }
        } }
    public void FillProPanel()
    {
        FindObjectOfType<PlayerInfoController>().FillProfileData(PanelAvatar.sprite, GameManager_LudoWar.Instance.nameMy, DataArray);

    }

    public Image PanelAvatar;
    private string YoutubeLink = "https://www.youtube.com/";
    private string WhatsappLink = "https://wa.me/918619618192";
    private string InstagramLink = "https://www.instagram.com/ludowarriors10/";
    private string PrivacyPolicyLink = "https://ludowarriors.com/privacy-policy/";
    private string TermsAndConditionsLink = "https://ludowarriors.com/terms-and-conditions/";
    private string TelegramLink = "https://t.me/ludowarriors10";
    private string ContactUSLink = "";
    private string Referalcode;

    public void OpenWP()
    {
        Application.OpenURL(GameManager.Instance.whatsappLink);
    }
    public void PrivacyPolicyURL()
    {
        Application.OpenURL(PrivacyPolicyLink + "/privacy-policy");
    }
    public void TermsConditionURL()
    {
        Application.OpenURL(TermsAndConditionsLink);
    }

    public void OpenTelegramLinkOnMainMenu()
    {
        Application.OpenURL(GameManager.Instance.telegramLink);
    }

    public void OpenTelegramLinkOnSocial()
    {
        Application.OpenURL(GameManager.Instance.twitterLink);
    }

    public void OpenInstagramLink()
    {
        Application.OpenURL(GameManager.Instance.instagramLink);
    }
    public void ContactUSMail()
    {
        string email = ContactUSLink;
        string subject = MyEscapeURL("Ludo Game");
        string body = MyEscapeURL("");
        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }

    private string MyEscapeURL(string v)
    {
        throw new NotImplementedException();
    }

    public GameObject ProfilePanel;
    public void OpenWalletTT()
    {
        ProfilePanel.SetActive(true);

        for (int i = 0; i < ProfilePanel.transform.childCount; i++)
        {
            ProfilePanel.transform.GetChild(i).gameObject.SetActive(false);    
        }

        ProfilePanel.transform.GetChild(3).gameObject.SetActive(true);


    }
    
    public void OpenGMail()
    {
        Debug.Log("Check Email");
        string email = "XYStails";
        string subject = MyEscapeURL1("");
        string body = MyEscapeURL1("");
        Debug.Log("Check Email11111"    );
        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }
    
    public void OpenTelegram()
    {
        //Application.OpenURL(FacebookLink);
        OpenMail();
    }
    public void OpenYoutube()
    {
        Application.OpenURL(GameManager.Instance.youtubeLink);
    }
    //public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token)
    //{
    //    Debug.Log("Received Registration Token: " + token.Token);
    //    PlayerPrefs.SetString("fcm_token", token.Token);
    //    callUpdateToken(token.Token);
    //    //   UnityEngine.Debug.Log("Received Registration Token: " + token.Token);
    //}

    //public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e)
    //{
    //    Debug.Log("Received a new message from: " + e.Message.From);
    //    //   UnityEngine.Debug.Log("Received a new message from: " + e.Message.From);
    //}



    public void PlayBackgroundMusic()
    {
        if ((PlayerPrefs.GetInt(StaticStrings.MusicKey, 0) == 0))
        {
            BackgroundSound.Play();
        }
        else
        {
            BackgroundSound.Stop();
        }


    }
    void OnEnable()
    {
        PlayBackgroundMusic();
        SetNoOfPlayers(0);
    }


 

    public void openTermsDialog()
    {
#if UNITY_ANDROID
        //int marginPx = (int)GarlicUtils.DPToPx (40f);
#elif UNITY_IOS
			int marginPx = (int)GarlicUtils.PtToPx(50);
#endif

        //	GarlicWebview.Instance.SetMargins(marginPx, marginPx, marginPx, marginPx);
        // GarlicWebview.Instance.SetFixedRatio(2, 5);
        //	GarlicWebview.Instance.Show(termsUrl);
    }

    public void openPrivacyDialog()
    {
#if UNITY_ANDROID
        //int marginPx = (int)GarlicUtils.DPToPx (40f);
#elif UNITY_IOS
			int marginPx = (int)GarlicUtils.PtToPx(50);
#endif

        //	GarlicWebview.Instance.SetMargins(marginPx, marginPx, marginPx, marginPx);
        // GarlicWebview.Instance.SetFixedRatio(2, 5);
        //	GarlicWebview.Instance.Show(privacyUrl);
    }

    public void QuitApp()
    {
        PlayerPrefs.SetInt("GameRated", 1);
#if UNITY_ANDROID
        Application.OpenURL("market://details?id=" + StaticStrings.AndroidPackageName);
#elif UNITY_IPHONE
        Application.OpenURL("itms-apps://itunes.apple.com/app/id" + StaticStrings.ITunesAppID);
#endif
        //Application.Quit();
    }


    public void LinkToFacebook()
    {
        GameManager_LudoWar.Instance.facebookManager.FBLinkAccount();
    }

    public void ShowGameConfiguration(int index)
    {
        int ind = 0;
        switch (index)
        {
            case 0:
                GameManager_LudoWar.Instance.type = MyGameType.TwoPlayer;
                ind = 0;
                break;
            case 1:
                GameManager_LudoWar.Instance.type = MyGameType.FourPlayer;
                ind = 0;
                break;
            case 2:
                GameManager_LudoWar.Instance.type = MyGameType.Private;
                ind = 1;
                break;
        }
        //edited by pumpkin
        GameConfigurationScreens[ind].SetActive(true);
        //AdsManager.Instance.adsScript.ShowAd(AdLocation.GamePropertiesWindow);
    }
    public Toggle T2, T4;
   

    public void SetNoOfPlayers(int index)
    {
        if (index == 0 && T4.isOn)
            return;
        if (index == 1 && T2.isOn)
            return;
        switch (index)
        {
            case 0:
                if(T2.isOn)
                GameManager_LudoWar.Instance.type = MyGameType.TwoPlayer;
                break;
            case 1:
                if(T4.isOn)
                GameManager_LudoWar.Instance.type = MyGameType.FourPlayer;
                break;

        }
     
    }
    public Toggle T2Pass, T4Pass;
    [SerializeField]
    public List<InputField> passNplayNames = new List<InputField>();
    public void SetNoOfPassNPlayPlayers(int index)
    {
        if (index == 0 && T4Pass.isOn)
            return;
        if (index == 1 && T2Pass.isOn)
            return;
       
        switch (index)
        {
            case 0:
                if (T2Pass.isOn)
                    GameManager_LudoWar.Instance.type = MyGameType.TwoPlayer;
                break;
            case 1:
                if (T4Pass.isOn)
                    GameManager_LudoWar.Instance.type = MyGameType.FourPlayer;
                break;
            

        }
    }
    public void TakeScreenshot()
    {
        ScreenCapture.CaptureScreenshot("TestScreenshot.png");
    }


    // Update is called once per frame
    void Update()
    {

    }


    public void backToMenuFromTableSelect()
    {
        GameManager_LudoWar.Instance.offlineMode = false;
        tablesCanvas.SetActive(false);
        menuCanvas.SetActive(true);
        gameTitle.SetActive(true);
    }

    public void showSelectTableScene(bool challengeFriend)
    {
        if (!challengeFriend)
            GameManager_LudoWar.Instance.inviteFriendActivated = false;

        //AdsManager.Instance.adsScript.ShowAd(AdLocation.GameStart);
        if (GameManager_LudoWar.Instance.offlineMode)
        {
            // TheMillButton.SetActive(false);
        }
        else
        {
            TheMillButton.SetActive(true);
        }
        menuCanvas.SetActive(false);
        tablesCanvas.SetActive(true);
        gameTitle.SetActive(false);
    }

    // public void playOffline()
    // {
    //     //GameManager_LudoWar.Instance.tableNumber = 0;
    //     GameManager_LudoWar.Instance.offlineMode = true;
    //     GameManager_LudoWar.Instance.roomOwner = true;
    //     showSelectTableScene(false);
    //     //SceneManager.LoadScene(GameManager_LudoWar.Instance.GameScene);
    // }

    public void playOffline()
    {
        GameManager.Instance.isOfflineMode = true;
        //GameManager_LudoWar.Instance.tableNumber = 0;
        GameManager_LudoWar.Instance.offlineMode = true;
        GameManager.Instance._Wifi = WIFI.offline;
        GameManager_LudoWar.Instance.roomOwner = true;
        // showSelectTableScene(false);
        //GameManager_LudoWar.Instance.playfabManager.PlayofflineMode();
        PlayofflineMode();
       
      // SceneManager.LoadScene(GameManager_LudoWar.Instance.GameScene);
    }
    public void PassNPlayVsComputer()
    {
        GameManager_LudoWar.Instance.offlineMode = true;
        GameManager.Instance._Wifi = WIFI.vsComputer;
        GameManager_LudoWar.Instance.roomOwner = true;
        // showSelectTableScene(false);
        //GameManager_LudoWar.Instance.playfabManager.PlayofflineMode();
        PlayofflineMode();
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
                
                GameManager_LudoWar.Instance.opponentsAvatars[i] = avatarSprites[UnityEngine.Random.Range(0, avatarSprites.Length - 1)];

                if (!GameDiceController.didPassNPlay)
                {
                    Debug.Log("VS Bot");
                    //StartCoroutine(AddBot(i));
                    GameManager_LudoWar.Instance.opponentsIDs[i] = "_BOT" + i;
                    GameManager_LudoWar.Instance.opponentsNames[i] = "Computer " + (i + 1);
                    for(int j = 0; j < passNplayNames.Count; j++)
                    {
                        GameManager.Instance.playerNames[j] = passNplayNames[j].text;
                        if(GameManager.Instance.playerNames[j] == "")
                        {
                            GameManager.Instance.playerNames[j] = "Player " + (j+1);
                        }
                    }
                }
                else
                {
                    Debug.Log("Pass N Play");
                    GameManager_LudoWar.Instance.opponentsIDs[i] = "_PassNplay" + i;


                    if (nameList[i + 1] != "")
                    {
                        Debug.Log("inside 4 if");
                        GameManager_LudoWar.Instance.opponentsNames[i] = nameList[i + 1];
                    }
                    else
                    {
                        Debug.Log("inside 4 else");
                        int c = i + 1;
                        GameManager_LudoWar.Instance.opponentsNames[i] = "Player " + (c + 1);
                    }
                }

            }
        }
         LoadGameScene();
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
    public void LoadGameScene()
    {
        GameManager_LudoWar.Instance.GameScene = "GameScene";

        if (!GameManager_LudoWar.Instance.gameSceneStarted)
        {
            SceneManager.LoadScene(GameManager_LudoWar.Instance.GameScene);
            GameManager_LudoWar.Instance.gameSceneStarted = true;
           
        }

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
    public void playPassNPlay()
    {
        List<string> nameLst = new List<string>();
        GameDiceController.didPassNPlay = true;
        if (GameManager_LudoWar.Instance.type == MyGameType.TwoPlayer)
        {
            for (int i = 0; i < 2; i++)
            {
                nameLst.Add(passNplayNames[i].transform.GetChild(2).GetComponent<Text>().text);
            }
            
        }
        else if (GameManager_LudoWar.Instance.type == MyGameType.FourPlayer)
        {
            for (int i = 0; i < 4; i++)
            {
                //nameLst.Add(passNplayNames[i].transform.GetChild(2).GetComponent<Text>().text);
            }
        }


        GameManager_LudoWar.Instance.playfabManager.setNameList(nameLst);
        playOffline();
    }



    public void switchUser()
    {
        PlayerPrefs.DeleteAll();
        // GameManager_LudoWar.Instance.playfabManager.destroy();
        //  GameManager_LudoWar.Instance.facebookManager.destroy();
        // GameManager_LudoWar.Instance.connectionLost.destroy();

        // GameManager_LudoWar.Instance.avatarMy = null;
        // PhotonNetwork.Disconnect();

        // PlayerPrefs.DeleteAll();
        // GameManager_LudoWar.Instance.resetAllData();
        //LocalNotification.ClearNotifications();
        //GameManager_LudoWar.Instance.myPlayerData.GetCoins() = 0;
        SceneManager.LoadScene("LoginSplash");
    }

    public void showChangeDialog()
    {
        changeDialog.SetActive(true);
    }

    public void changeUserName()
    {
       

        string newName = inputNewName.GetComponent<Text>().text;
        if (newName.Equals(StaticStrings.addCoinsHackString))
        {
            GameManager_LudoWar.Instance.playfabManager.addCoinsRequest(1000000);
            changeDialog.SetActive(false);
        }
        else
        {
            if (newName.Length > 0)
            {
                /*
                UpdateUserTitleDisplayNameRequest displayNameRequest = new UpdateUserTitleDisplayNameRequest()
                {
                    //DisplayName = newName
                    DisplayName = GameManager_LudoWar.Instance.playfabManager.PlayFabId
                };

                PlayFabClientAPI.UpdateUserTitleDisplayName(displayNameRequest, (response) =>
                {
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    data.Add("PlayerName", newName);
                    UpdateUserDataRequest userDataRequest = new UpdateUserDataRequest()
                    {
                        Data = data,
                        Permission = UserDataPermission.Public
                    };

                    PlayFabClientAPI.UpdateUserData(userDataRequest, (result1) =>
                    {
                        Debug.Log("Data updated successfull ");
                        Debug.Log("Title Display name updated successfully");
                        PlayerPrefs.SetString("GuestPlayerName", newName);
                        PlayerPrefs.Save();
                        GameManager_LudoWar.Instance.nameMy = newName;
                        playerName.GetComponent<Text>().text = newName;
                    }, (error1) =>
                    {
                        Debug.Log("Data updated error " + error1.ErrorMessage);
                    }, null);

                }, (error) =>
                {
                    Debug.Log("Title Display name updated error: " + error.Error);

                }, null);

                changeDialog.SetActive(false);
            }
            else
            {
                tooShortText.SetActive(true);
            }*/
            }
        }
    }

    public void startQuickGame()
    {
        GameManager_LudoWar.Instance.facebookManager.startRandomGame();
    }

    public void startQuickGameTableNumer(int tableNumer, int fee)
    {
        GameManager_LudoWar.Instance.payoutCoins = fee;
        GameManager_LudoWar.Instance.tableNumber = tableNumer;
        GameManager_LudoWar.Instance.facebookManager.startRandomGame();
    }
    internal void startTimer()
    {
        value = 60;
        InitMenuScript.inst.botTimer.GetComponent<Text>().text = "Waiting for Opponent 60 sec.";
        CancelInvoke("startTimerForOTP");
        InvokeRepeating("startTimerForOTP", 1, 1);

    }

    internal  int value = 60;
    internal void startTimerForOTP()
    {
        value--;
        TimeSpan timeSpanLeft = TimeSpan.FromSeconds(value);
        InitMenuScript.inst.botTimer.GetComponent<Text>().text = "Waiting for Opponent " + timeSpanLeft.ToString(@"ss") + " sec.";
        if (value <= 0)
        {
            InitMenuScript.inst.botNotice.SetActive(true);
            CancelInvoke("startTimerForOTP");

        }

    }

    string MyEscapeURL1(string url)
    {
        return WWW.EscapeURL(url).Replace("+", "%20");
    }
    public void OpenMail()
    {
        Debug.Log("Check Email");
        string email = "Webplustech01@gmail.com";
        string subject = MyEscapeURL1("Contect Us");
        string body = MyEscapeURL1("");
        Debug.Log("Check Email11111"    );
        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }

    public void showFacebookFriends()
    {

        //AdsManager.Instance.adsScript.ShowAd(AdLocation.FacebookFriends);
        GameManager_LudoWar.Instance.playfabManager.GetPlayfabFriends();
    }

    public void setTableNumber()
    {
        GameManager_LudoWar.Instance.tableNumber = Int32.Parse(GameObject.Find("TextTableNumber").GetComponent<Text>().text);
    }


    //     public void ShowRewardedAd()
    //     {
    // #if UNITY_ANDROID || UNITY_IOS
    //         if (Advertisement.IsReady("rewardedVideo"))
    //         {
    //             var options = new ShowOptions { resultCallback = HandleShowResult };
    //             Advertisement.Show("rewardedVideo", options);
    //         }
    // #endif
    //     }


    // #if UNITY_ANDROID || UNITY_IOS
    //     private void HandleShowResult(ShowResult result)
    //     {
    //         switch (result)
    //         {
    //             case ShowResult.Finished:
    //                 Debug.Log("The ad was successfully shown.");
    //                 GameManager_LudoWar.Instance.playfabManager.addCoinsRequest(StaticStrings.rewardForVideoAd);
    //                 //
    //                 // YOUR CODE TO REWARD THE GAMER
    //                 // Give coins etc.
    //                 break;
    //             case ShowResult.Skipped:
    //                 Debug.Log("The ad was skipped before reaching the end.");
    //                 break;
    //             case ShowResult.Failed:
    //                 Debug.LogError("The ad failed to be shown.");
    //                 break;
    //         }
    //     }
    // #endif

    public void OnClickShowWebview()
    {

#if UNITY_ANDROID
        //int marginPx = (int)GarlicUtils.DPToPx (30f);
#elif UNITY_IOS
			int marginPx = (int)GarlicUtils.PtToPx(50);
#endif

        //	GarlicWebview.Instance.SetMargins(marginPx, marginPx, marginPx, marginPx);
        //	GarlicWebview.Instance.SetFixedRatio(2, 5);
        //	GarlicWebview.Instance.Show(urlText);
    }

    //private class GarlicWebviewCallbackReceiver : IGarlicWebviewCallback
    //{
    //    public void onClose()
    //    {
    //        Debug.Log("GarlicWebview: onClose");
    //    }

    //    public void onPageFinished(string url)
    //    {
    //        Debug.Log("GarlicWebview: onPageFinished [" + url + "]");
    //    }

    //    public void onPageStarted(string url)
    //    {
    //        Debug.Log("GarlicWebview: onPageStarted [" + url + "]");
    //    }

    //    public void onReceivedError(string errorMessage)
    //    {
    //        Debug.Log("GarlicWebview: onReceivedError [" + errorMessage + "]");
    //    }

    //    public void onShow()
    //    {
    //        Debug.Log("GarlicWebview: onShow");
    //    }
    //}

    public void PawnColorChoice(int colorInd)
    {
        if(colorInd == 1)
        {
            PawnColorManager.playerPawnColor = PawnColorManager.PlayerPawnColor.green;
        }
        else if (colorInd == 2)
        {
            PawnColorManager.playerPawnColor = PawnColorManager.PlayerPawnColor.yellow;
        }
        else if (colorInd == 3)
        {
            PawnColorManager.playerPawnColor = PawnColorManager.PlayerPawnColor.blue;
        }
        else
        {
            PawnColorManager.playerPawnColor = PawnColorManager.PlayerPawnColor.red;
        }
    }

}
