using AssemblyCSharp;
using SocketIO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    public GameObject splashPanel, LoginPanel, StartPanel, PhoneLoginPanel, OTP_Panel, InputNamePanel, ProfilePanel, HomePanel, SettingPanel, MultiplayerModePanel,
        PlayWithFriendsPanel, KYCPanel, MYProfilePanel, CreateRoomPanel, JoinRoomLobbyPanel, JoinRoomPanel, ReferralCodePanel, messagePanel, ExitPanel,
        NotifyPanel, HowToPlayPanel, MorePanel, UPIPanel, MyBalance, WithdrawPanel, AddMoneyPanel, ShareReferPanel, ReferPolicyPanel, TransactionPanel, FAQPanel, FAQPopUp,
        NewTicketPanel1, NewTicketPanel2, HelpdeskPanel, RoomLobbyPanel, PlayWithFriend, LivePlayPanel, ResponsibilityPanel, Choosemodal, testnewHomePanel, refreshPanel, waitTimePanel, AdPanel, searchingPlayersPanel;

    public UIInput deposit;
    public RoomManager Roommanager;
    private bool isOpenProfile = false;
    private BrowserOpener browserOpener;
    public UITexture jackpotImg, roomLobbyImg;
    public Text messageText;

    public GameObject backGround;

    public Text searchingText;//searching for opponent text
    private void Awake()
    {
       //SetResponsive();
        browserOpener = GameObject.Find("BrowserOpener").GetComponent<BrowserOpener>();
    }
    private void ResetGameVariables()
    {
        GameManager.Instance.EnableStartGame = false;
    }

    private void SetResponsive()
    {
        int width = Screen.width;
        int height = Screen.height;

#if UNITY_IOS || UNITY_EDITOR
        if ((width == 750 && height == 1334) || (width == 1080 && height == 1920))
        {
            GetComponent<Camera>().orthographicSize = 1f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1698, 0);
        }
        if ((width == 1125 && height == 2436) || (width == 1242 && height == 2688) || (width == 1080 && height == 2340) ||
            (width == 828 && height == 1792) || (width == 1170 && height == 2532) || (width == 1284 && height == 2778))
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
        }
#endif

#if UNITY_ANDROID || UNITY_EDITOR
        //9:16, 9:18, 9:20, 6:13 resolution check
        if ((height * 9 == width * 18))
        {
            GetComponent<Camera>().orthographicSize = 0.9f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1700, 0);
            jackpotImg.GetComponent<Transform>().localPosition = new Vector2(0, -230);
            roomLobbyImg.GetComponent<Transform>().localPosition = new Vector2(0, -230);
        }
        else if (height * 9 == width * 20)
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
            jackpotImg.gameObject.SetActive(false);
            roomLobbyImg.gameObject.SetActive(false);
        }
        else if(height * 6 == width * 13)
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
            jackpotImg.gameObject.SetActive(false);
            roomLobbyImg.gameObject.SetActive(false);
        }
        else
        {
            GetComponent<Camera>().orthographicSize = 1f;
            ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1698, 0);

            jackpotImg.GetComponent<Transform>().localPosition = new Vector2(0, -210);
            roomLobbyImg.GetComponent<Transform>().localPosition = new Vector2(0, -210);
        }
#endif



    }


    void Start()
    {
        ResetGameVariables();
        OnClick_Agree();
        Roommanager = transform.Find("RoomManager").GetComponent<RoomManager>();
        
        if (GameManager.Instance.isLogin == false && GameManager.Instance.isOnApp == false)
        {
            //StartFirstPopup();
            //StartCoroutine(EnableSplash());
        }
        
        if ((GameManager.Instance.isLogin == false && GameManager.Instance.isOnApp ) || 
            (GameManager.Instance.isLogin  && GameManager.Instance.GoogleLogined  && GameManager.Instance.EndGame == false))
        {
            Debug.Log("Login 1");
            LoginPanel.SetActive(true); // Mark
            StartPanel.SetActive(true);
        }
        
        if (GameManager.Instance.EndGame)
        {
            GameManager.Instance.isOfflineMode = false;
            testnewHomePanel.SetActive(true);
            // AdPanel.SetActive(true);
            //HomePanel.SetActive(true);
            ProfilePanel.SetActive(true);
            LoginPanel.SetActive(false);
            StartPanel.SetActive(false);
            GameManager.Instance.EndGame = false;
        }
        
        //SettingPanel.SetActive(false);
        MultiplayerModePanel.SetActive(false);
        
        
        GameManager.Instance.ReadSettingData();

        if (PlayerPrefs.HasKey("Music") == false && PlayerPrefs.HasKey("Sound") == false)
        {
            SettingPanel.GetComponent<SettingController>().TurnON_Music();
            SettingPanel.GetComponent<SettingController>().TurnON_Sound();
        }
        else
        {
            if(PlayerPrefs.GetString("Music") == "True")
                SettingPanel.GetComponent<SettingController>().TurnON_Music();
            else
                SettingPanel.GetComponent<SettingController>().TurnOFF_Music();
        
            if (PlayerPrefs.GetString("Sound") == "True")
                SettingPanel.GetComponent<SettingController>().TurnON_Sound();
            else
                SettingPanel.GetComponent<SettingController>().TurnOFF_Sound();
        }

        GameManager.Instance.isOnApp = true;
        ProfilePanel.SetActive(true);
       
    }

    private void Update()
    {
        if (ExitPanel.activeInHierarchy && Input.GetKeyDown(KeyCode.Escape))
        {
            ExitPanel.SetActive(false);
            print("false set active close");
            ExitPanel.SetActive(true);
            return;
        }
        

        if (!ExitPanel.activeInHierarchy && Input.GetKeyDown(KeyCode.Escape))
        {
            ExitPanel.SetActive(true);
            print("true set active close");
            return;
        }
    }
    private void StartFirstPopup()
    {        
        if (PlayerPrefs.HasKey("FirstUser") == true)
        {
            StartCoroutine(EnableSplash());
            ResponsibilityPanel.SetActive(false);
        }            
        else
        {
            PlayerPrefs.SetString("FirstUser", "true");
            ResponsibilityPanel.SetActive(true);
        }
    }

    public void ClickedOnJackpotMode()
    {
       On_MessagePanel("Coming Soon ! ");
    }

    public void OnClick_Agree()
    {
        ResponsibilityPanel.SetActive(false);
        if (GameManager.Instance.isLogin == false)
        {
            StartCoroutine(EnableSplash());
        }
    }

    IEnumerator EnableSplash()
    {
        splashPanel.SetActive(true);
        yield return new WaitForSeconds(3.0f);
        splashPanel.SetActive(false);
        LoginPanel.SetActive(true);
        StartPanel.SetActive(true);
    }
  
    public void On_ReferralCode()
    {        
        ProfilePanel.SetActive(true);
        ReferralCodePanel.SetActive(true);
    }

    public void On_RegisterInput()
    {
        StartPanel.SetActive(false);
    }

    public void On_PhoneInput()
    {
        PhoneLoginPanel.SetActive(true);
    }

    public void Off_PhoneInput()
    {
        PhoneLoginPanel.SetActive(false);
    }

    public void On_NotifyPanel()
    {
        NotifyPanel.SetActive(true);
    }

    public void Off_NotifyPanel()
    {
        NotifyPanel.SetActive(false);
    }

    public void On_HowToPlay()
    {
        HowToPlayPanel.SetActive(true);
    }

    public void Off_HowToPlay()
    {
        HowToPlayPanel.SetActive(false);
    }

    public void On_StartPanel()
    {
        StartPanel.SetActive(true);
    }

    public void Off_StartPanel()
    {
        StartPanel.SetActive(false);
    }

    public void On_NamePanel()
    {
        InputNamePanel.SetActive(true);
    }

    public void Off_NamePanel()
    {
        InputNamePanel.SetActive(false);
    }

    public void On_OTPPanel()
    {
        OTP_Panel.SetActive(true);
    }

    public void Off_OTPPanel()
    {
        OTP_Panel.SetActive(false);
    }

    public void On_LoginInput()
    {
        StartPanel.SetActive(false);
    }

    public void On_GetTournaments()
    {
        testnewHomePanel.SetActive(false);
    }
    public void On_Home_2()
    {
        RoomManager.Instance.isSinglePlayerMode = false;
        GetComponent<UICamera>().enabled = true;
        testnewHomePanel.SetActive(true);
    }
    public void On_Home()
    {
        ProfilePanel.SetActive(true);
        testnewHomePanel.SetActive(true);
        LoginPanel.SetActive(false);
        //HomePanel.SetActive(true);
        backGround.SetActive(false);
        if (AddMoneyPanel.activeSelf)
            AddMoneyPanel.SetActive(false);
    }
    public void On_Settings()
    {        
      //  HomePanel.SetActive(false);
        SettingPanel.SetActive(true);
    }
    public void On_MultiplayerModes()
    {
        testnewHomePanel.SetActive(false);
        //HomePanel.SetActive(false);
        MultiplayerModePanel.SetActive(true);
    }
    public void On_GameRules()
    {
        //SettingPanel.SetActive(false);
        
    }
    public void Off_GameRules()
    {        
        Invoke("Return_settings", 0.4f);
    }
    void Return_settings()
    {
        On_Settings();
    }
    void Return()
    {
        On_Home();
    }
    public void On_PlayWithFriends()
    {
        testnewHomePanel.SetActive(false);
        HomePanel.SetActive(false);
        PlayWithFriendsPanel.SetActive(true);
        Debug.Log("homepanell closed");
    }
    public void Off_PlayWithFriends()
    {
        PlayWithFriendsPanel.GetComponent<UIPopup>().Close();
        Invoke("Return", 0.4f);
    }
    public void On_MyProfile()
    {
        Debug.Log("homepanell closed");
        isOpenProfile = false;
        testnewHomePanel.SetActive(false);
        HomePanel.SetActive(false);        
        //SettingPanel.SetActive(false); 
        MultiplayerModePanel.SetActive(false); 
        PlayWithFriendsPanel.SetActive(false); 
        CreateRoomPanel.SetActive(false); JoinRoomLobbyPanel.SetActive(false); JoinRoomPanel.SetActive(false);
        MYProfilePanel.SetActive(true);
    }
    public void On_MyProfile_Setting()
    {
        isOpenProfile = true;
        //SettingPanel.SetActive(false);
        MYProfilePanel.SetActive(true);
    }

    public void On_KYCPanel()
    {
        GameManager.Instance.KYC = true;
        KYCPanel.SetActive(true);
    }
    public void Off_KYCPanel()
    {
        GameManager.Instance.KYC = false;
        Debug.Log("333333333333333333333333333333");
        testnewHomePanel.SetActive(true);
        HomePanel.SetActive(true);
        KYCPanel.SetActive(false);
        if (MYProfilePanel.activeSelf)
            MYProfilePanel.SetActive(false);
    }
    ToggleGroup group;
    public void On_MessagePanel(string message)
    {
        //print("The name of parent is " + UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.transform.parent.gameObject.name);
        if(EventSystem.current!= null)
        {
            // if(EventSystem.current.currentSelectedGameObject.transform.parent.gameObject != null)
            // {
            //     print("Messagepanel working 3");
            //  group =  EventSystem.current.currentSelectedGameObject.transform.parent.gameObject.GetComponent<ToggleGroup>();
            //  print("Messagepanel working 4");
            // group.allowSwitchOff = true;
            // }
        }
        if (message.Contains("You already joined") == false)
        {
            //EventSystem.current.currentSelectedGameObject.GetComponent<Toggle>().isOn = false;
        }
        refreshPanel.SetActive(true);
        messagePanel.SetActive(true);
        messageText.text = message;
        StartCoroutine(MessagePanel(message));
    }

    IEnumerator MessagePanel(string message)
    {        
        yield return new WaitForSeconds(3.0f);
        messageText.text = "";
        messagePanel.SetActive(false);
        refreshPanel.SetActive(false);
        if(group!= null)
            group.allowSwitchOff = false;
    }

    public void OnClick_PP(string url)
    {
        string pp = "https://ludomagic.in/privacy-policy.html";
        browserOpener.OnButtonClicked(pp);
    }

    public void OnClickTC(string url)
    {
        string tc = "https://ludomagic.in/term-condtions.html";
        browserOpener.OnButtonClicked(tc);
    }

    public void Go_To_ChooseModal(GameObject panel){        
        // GameManager.Instance.deposit_amount = deposit.value;        
        // panel.SetActive(true);
    }


    public void On_Panel(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void Off_Panel(GameObject panel)
    {
        
        // panel.SetActive(false);
        StartCoroutine(paneloff(panel));
    }

    IEnumerator paneloff(GameObject panel)
    {
        yield return new WaitForSeconds(0.5f);
        panel.SetActive(false);
    }

    public void Off_MyProfile()
    {
        if(!isOpenProfile)
            On_Home();
        else
            On_Settings();
    }
    

    public void Vibrate()
    {
        if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 1)
        {
            Debug.Log("Vibrate");
            Debug.Log("Vibrate status : " + PlayerPrefs.GetInt(StaticStrings.VibrationsKey));
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
        else
        {
            Debug.Log("Vibrations OFF");
        }
    }

}
