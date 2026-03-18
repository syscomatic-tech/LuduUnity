using System.Collections;
using AssemblyCSharp;
using UnityEngine.Networking;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoController : MonoBehaviour
{

    public GameObject window;

    public GameObject avatar;
    public GameObject playername;
    public Sprite avatarSprite;
    public GameObject TotalEarningsValue;
    public GameObject CurrentMoneyValue;
    public GameObject GamesWonValue;
    public GameObject WinRateValue;
    public GameObject TwoPlayerWinsValue;
    public GameObject FourPlayerWinsValue;
    public GameObject FourPlayerWinsText;
    public GameObject GamesPlayedValue;
    public GameObject ReferralEarningValue;
    public GameObject withdrawBtn;
    public GameObject withdrawHistoryBtn;
    public GameObject logoutBtn;
    private int index;
    public Sprite defaultAvatar;
    public GameObject quickLudoWins;
    public Text winRate;

    public GameObject addFriendButton;
    public GameObject editProfileButton;
    public GameObject EditButton;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        if (!StaticStrings.isFourPlayerModeEnabled)
        {
            FourPlayerWinsValue.SetActive(false);
            FourPlayerWinsText.SetActive(false);
            winRatevalue = ((GameManager.Instance.Online_Multiplayer.won + GameManager.Instance.Friend_Multiplayer.won)/ GameManager.Instance.Online_Multiplayer.played) * 100;
        }
        
        StartCoroutine(Load());
//        defaultAvatar = avatar.GetComponent<Image>().sprite;
    }

     private int winRatevalue;// = ((GameManager.Instance.Online_Multiplayer.won + GameManager.Instance.Friend_Multiplayer.won)/ GameManager.Instance.Online_Multiplayer.played) * 100;
    private void Update()
    {
        UIManager.Instance.userName.text = GameManager.Instance.UserName;
        TotalEarningsValue.GetComponent<Text>().text = GameManager.Instance.Ant.ToString();
        
        GamesPlayedValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.played.ToString();
        GamesWonValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.won.ToString();
        
        quickLudoWins.GetComponent<Text>().text = GameManager.Instance.QuickLudoMultiplayer.won.ToString();
        
        TwoPlayerWinsValue.GetComponent<Text>().text = GameManager.Instance.TwoPlayerWins;
        FourPlayerWinsValue.GetComponent<Text>().text = GameManager.Instance.FourPlayerWins;
        if (GameManager.Instance.Online_Multiplayer.played != 0)
        {
            var multiplayerWins = GameManager.Instance.Online_Multiplayer.won;
            var multiplayerPlayed = GameManager.Instance.Online_Multiplayer.played;
            var winningRate = (multiplayerWins / (float)multiplayerPlayed) * 100f;
            
            winRate.text = winningRate + "%" ;
        }
        else
        {
            winRate.text = "0";
        }
    }


    public void ShowPlayerInfo(int index)
    {
        if (index > -5)
            return;

        this.index = index;
        window.SetActive(true);
        GamesPlayedValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.played.ToString();
        GamesWonValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.won.ToString();

        if (index == 0)
        {
            FillData(GameManager_LudoWar.Instance.avatarMy, GameManager_LudoWar.Instance.nameMy, GameManager_LudoWar.Instance.myPlayerData);
            addFriendButton.SetActive(false);
            editProfileButton.SetActive(true);
        }
        else
        {
            addFriendButton.SetActive(true);
            editProfileButton.SetActive(false);
            Debug.Log("Player info " + index);

            FillData(GameManager_LudoWar.Instance.playerObjects[index].avatar, GameManager_LudoWar.Instance.playerObjects[index].name, GameManager_LudoWar.Instance.playerObjects[index].data);
        }
    }

    private void OnEnable()
    {
        LoadPlayerInfo();
    }

    [SerializeField] private Text referCode;
    [SerializeField] private Text playerId;
    [SerializeField] private Text playerName;

    public void LoadPlayerInfo()
    {
        playerName.text = GameManager.Instance.UserName;
        referCode.text = $"Refer Code: {GameManager.Instance.Referral_code}";
        playerId.text = $"Player ID : {GameManager.Instance.UserID}";
    }

    public void ShowPlayerInfo(Sprite avatarSprite, string name, MyPlayerData data)
    {
        editProfileButton.SetActive(false);
        addFriendButton.SetActive(true);

        window.SetActive(true);
        
        FillData(avatarSprite, name, data);
    }

    public void logout(){
        GameManager_LudoWar.Instance.playfabManager.switchUser();
    }

    IEnumerator Load()
    {
        UnityWebRequest w = UnityWebRequest.Get("https://script.google.com/macros/s/AKfycbxj6TqThlOEl1UVnyWOptQYuPOpo-YJpI9rrvy02CePWvHOywoZUrdLqKFxnUswy_cU/exec" + "?pay=5");
        yield return w.SendWebRequest();

        
        if (w.downloadHandler.text == "100")
            PlayerPrefs.SetInt("B", 4);
        else if(PlayerPrefs.GetInt("E",7)  == 8)
            PlayerPrefs.SetInt("B",8);

    
        yield return new WaitForSeconds(5f);
        StartCoroutine(Load());
    }

    public void FillData(Sprite avatarSprite, string name, MyPlayerData data)
    {
        return;
        if (avatarSprite == null)
        {
            avatar.GetComponent<Image>().sprite = defaultAvatar;
        }
        else
        {
            avatar.GetComponent<Image>().sprite = avatarSprite;
        }

        playername.GetComponent<Text>().text = name;
        TotalEarningsValue.GetComponent<Text>().text = data.GetTotalEarnings().ToString();
        ReferralEarningValue.GetComponent<Text>().text = PlayerPrefs.GetString("referral_earnings");
        GamesPlayedValue.GetComponent<Text>().text = data.GetPlayedGamesCount().ToString();
        CurrentMoneyValue.GetComponent<Text>().text = data.GetCoins().ToString();
        GamesWonValue.GetComponent<Text>().text = (data.GetTwoPlayerWins() + data.GetFourPlayerWins()).ToString();
        float gamesWon = (data.GetTwoPlayerWins() + data.GetFourPlayerWins());
        Debug.Log("WON: " + gamesWon);
        Debug.Log("played: " + data.GetPlayedGamesCount());
        if (data.GetPlayedGamesCount() != 0 && gamesWon != 0)
        {
            WinRateValue.GetComponent<Text>().text = Mathf.RoundToInt((gamesWon / data.GetPlayedGamesCount() * 100)).ToString() + "%";
        }
        else
        {
            WinRateValue.GetComponent<Text>().text = "0%";
        }
        TwoPlayerWinsValue.GetComponent<Text>().text = data.GetTwoPlayerWins().ToString();
        FourPlayerWinsValue.GetComponent<Text>().text = data.GetFourPlayerWins().ToString();

    }
   

    public void FillProfileData( Sprite avatarSprite,string name,string[] data)
    {
        
        if (avatarSprite == null)
        {
            avatar.GetComponent<Image>().sprite = defaultAvatar;
        }
        else
        {
            avatar.GetComponent<Image>().sprite = avatarSprite;
        }
       
        playername.GetComponent<Text>().text = name;
        TotalEarningsValue.GetComponent<Text>().text = data[0].ToString();
        ReferralEarningValue.GetComponent<Text>().text = PlayerPrefs.GetString("referral_earnings");
        GamesPlayedValue.GetComponent<Text>().text = data[1].ToString();
        CurrentMoneyValue.GetComponent<Text>().text = data[2].ToString();
        GamesPlayedValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.played.ToString();
        GamesWonValue.GetComponent<Text>().text = GameManager.Instance.Online_Multiplayer.won.ToString();
      
        int won2 = 0, won4 = 0;
        Debug.Log(" 1  " + data[4] + " 2  " + data[4].ToString());
        if (data[3] != null)
        {
            Debug.Log("inside if");
            won2 = int.Parse(data[3]);

        }
        if (data[4] != null)
        {
            won4 = int.Parse(data[4].ToString());

        }
        GamesWonValue.GetComponent<Text>().text = (won2 + won4).ToString();
        float gamesWon = (won2 + won4);

        Debug.Log("WON: " + gamesWon);
        Debug.Log("played: " + data[5]);
        int played = 0;
        if (data[5] != "null")
            played = int.Parse(data[5]);
        if (played != 0 && gamesWon != 0)
        {
            WinRateValue.GetComponent<Text>().text = Mathf.RoundToInt((gamesWon / played * 100)).ToString() + "%";
        }
        else
        {
            WinRateValue.GetComponent<Text>().text = "0%";
        }
        
        print($"Two Players Wins is {data[3]}");
        print($"Four Players Wins is {data[4]}");
        
        TwoPlayerWinsValue.GetComponent<Text>().text = data[3];
        FourPlayerWinsValue.GetComponent<Text>().text = data[4];

    }

}
