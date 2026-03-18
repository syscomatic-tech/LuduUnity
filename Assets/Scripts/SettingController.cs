using System;
using AssemblyCSharp;
using SocketIO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    public MenuManager menuManager;    
    public GameObject PrivacyPolicyPanel;    
    public GameObject LanguagePanel;
    public GameObject MyProfilePanel;
    public ToggleController musicToggle;
    public ToggleController soundToggle;
    public ToggleController vibratToggle;
    public ToggleController notifiToggle;
    private Animation RightToLeftAnim;
    private Animation LeftToRightAnim;
    public UILabel lbRefer;
    public Text referralcode; 
    public UILabel TtScore;
    SocketIOComponent socket;
    public Image OnMusic, OffMusic;//, OnSound, OffSound;
    public GameObject soundOnButton;
    public GameObject soundOffButton;
    public Toggle sound;
    public Toggle music;
    public Toggle vibrate;

    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        Debug.Log("SettingsControllerscript attached to : " + this.gameObject.name);
        socket.On("REQ_JACKPOT_MYINFO_RESULT", OnGetMyJackpotInfoResult);
        referralcode.text = GameManager.Instance.Referral_code;
        Debug.Log("referral code is : " + referralcode.text.ToString() + "\n" + "referral code string = " + GameManager.Instance.Referral_code);
        //menuManager = transform.parent.GetComponent<MenuManager>();
        print("GameManager.Instance.settingData.music : " + GameManager.Instance.settingData.music);
        
        lbRefer.text = GameManager.Instance.Referral_code.ToString();
    }

    private void OnEnable()
    {
        Invoke("GetJackpotInfo", 1.0f);
    }
    public void OnExit()
    {        
        Invoke("Return", 0.4f);
    }
    void Return()
    {
        gameObject.SetActive(false);
        menuManager.On_Home();
    }

    public void OnChangeValue_Slider(UISlider slider)
    {
        GameObject on = slider.transform.Find("On").gameObject;
        if (slider.value == 0)
        {
            on.GetComponent<UISprite>().enabled = true;
        }
        else
        {
            on.GetComponent<UISprite>().enabled = false;
        }
    }

    public void On_Language()
    {
        LanguagePanel.SetActive(true);
        gameObject.SetActive(false);
    }    
    public void On_PrivacyPolicy()
    {
        PrivacyPolicyPanel.SetActive(true);
        gameObject.SetActive(false);
    }
    public void Off_PrivacyPolicy()
    {
        PrivacyPolicyPanel.GetComponent<UIPopup>().Close();
        Invoke("Return2", 0.4f);
    }
    
    public void LogOut()
    {
        // PlayerPrefs.DeleteKey("LoginType");
        // PlayerPrefs.DeleteKey("KYC_VERFIY");
        // if(PlayerPrefs.HasKey("UserID"))
        //     PlayerPrefs.DeleteKey("UserID");
        // if (PlayerPrefs.HasKey("UserPhone"))
        //     PlayerPrefs.DeleteKey("UserPhone");
        PlayerPrefs.DeleteAll();

        GameManager.Instance.GoogleLogined = false;
        GameManager.Instance.EndGame = false;
        GameManager.Instance.isLogin = false;
        GameManager.Instance.AvatarURL = "";

        menuManager.LoginPanel.GetComponent<LoginManager>().LogOut();
        FindObjectOfType<SigninSampleScript>().OnSignOut();
        gameObject.SetActive(false);
        SceneManager.LoadScene("MenuScene");
    }
    
    public void Share_Refferal()
    {

        string str = "Hi 😃 ! Let's play Ludo game. If you apply this refer code referral person will get 1% of total amount you load into app. Your referral code is "
                    + GameManager.Instance.Referral_code +" Download App Now :- "+ GameManager.Instance.WebsiteURL;
        
#if UNITY_ANDROID
        //Reference of AndroidJavaClass class for intent
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        //Reference of AndroidJavaObject class for intent
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");
        //call setAction method of the Intent object created
        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
        //set the type of sharing that is happening
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");
        //add data to be passed to the other activity i.e., the data to be sent
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_SUBJECT"), "Referral Code");
        //intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TITLE"), "Text Sharing ");
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), str);
        //get the current activity
        AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");
        //start the activity by sending the intent data
        AndroidJavaObject jChooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share Via");
        currentActivity.Call("startActivity", jChooser);
#endif
    }

    public AudioSource BackgroundMusic;
    //public AudioSource ButtonClickSound;


    public void ToggleVibrate()
    {
        if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 1)
        {
            PlayerPrefs.SetInt(StaticStrings.VibrationsKey, 0);
            GameManager.Instance.settingData.vibration = true;
            print("Vibration on : " + PlayerPrefs.GetInt(StaticStrings.VibrationsKey));
        }
        else if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 0)
        {
            PlayerPrefs.SetInt(StaticStrings.VibrationsKey, 1);
            GameManager.Instance.settingData.vibration = false;
            print("Vibration off : " + PlayerPrefs.GetInt(StaticStrings.VibrationsKey));
        }
        
    }


    private void OffSound()
    {
        if (PlayerPrefs.GetString("Sound") == "False")
        {
            GameManager.Instance.settingData.sound = false;
            PlayerPrefs.SetString("Sound", "False");
            PlayerPrefs.SetInt(StaticStrings.SoundsKey, 1);
        }
    }
    public void TurnOFF_Sound()
    {
        GameManager.Instance.WriteSettingData();
    }
    public void TurnON_Sound()
    {
    }

    public void TurnOFF_Music()
    {
        if (PlayerPrefs.GetString("Music") == "True")
        {
            GameManager.Instance.settingData.music = false;
            PlayerPrefs.SetString("Music", "False");
            PlayerPrefs.SetInt(StaticStrings.SoundsKey, 1);
            BackgroundMusic.Stop();
            
            OnMusic.enabled = false;
            OffMusic.enabled = true;
            // GameManager_LudoWar.Instance.initMenuScript.BackgroundSound.Stop();
        }
        else if (PlayerPrefs.GetString("Music") == "False")
        {
            GameManager.Instance.settingData.music = true;
            PlayerPrefs.SetString("Music", "True");
            GameManager.Instance.WriteSettingData();
            BackgroundMusic.Play();
            // GameManager_LudoWar.Instance.initMenuScript.BackgroundSound.Play();
            PlayerPrefs.SetInt(StaticStrings.SoundsKey, 0);
            
            OnMusic.enabled = true;
            OffMusic.enabled = false;
        }

        
        GameManager.Instance.WriteSettingData();        
        
    }
    public void TurnON_Music()
    {
        PlayerPrefs.SetString("Music", "True");
        GameManager.Instance.settingData.music = true;
        
    }


    //public void GetJackpotInfo()
    //{
    //    Dictionary<string, string> data = new Dictionary<string, string>();
    //    data.Add("userid", GameManager.Instance.UserID);
    //    JSONObject jdata = new JSONObject(data);
    //    socket.Emit("REQ_CHECK_JACKPOTINFO", jdata);
    //}

    public GameObject myJackpotInfoItem;
    public Transform myJackpotTrans;
    
    private void OnGetMyJackpotInfoResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            print("------------ JackpotMyInfo Result -------------" + evt.data.ToString());
            int count = int.Parse(evt.data.GetField("length").ToString());
            int sum = 0;

            for (int i = 0; i < count; i++)
            {
                int jackpot_id = int.Parse(Global.JsonToString(evt.data.GetField("myJackpot")[i]["jackpotid"].ToString(), "\""));
                int score = int.Parse(evt.data.GetField("myJackpot")[i]["score"].ToString());
                ////sum += score;

                //print("jackpot_id => " + jackpot_id);

                GameObject Temp = Instantiate(myJackpotInfoItem, myJackpotTrans);
                Temp.transform.Find("id").GetComponent<UILabel>().text = "Jackpot - " + jackpot_id;
                Temp.transform.Find("score").GetComponent<UILabel>().text = "" + score;
            }

            //TtScore.text = sum.ToString();
        }
        else
        {

        }

        myJackpotTrans.GetComponent<UIGrid>().enabled = true;
    }

    
    public void closeSettingScreen()
    {
        for (int i = 0; i < myJackpotTrans.childCount; i++)
        {
            Destroy(myJackpotTrans.GetChild(i).gameObject);
        }
    }

    public void OnClick_MyBalance()
    {
        if (MyProfilePanel.activeSelf == false)
            MyProfilePanel.SetActive(true);
    }
}
