using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [FormerlySerializedAs("GameConfigurationScreens")] public List<GameObject> gameConfigurationScreens;
    public GameObject homePanel, blackScreen;
    public RoomManager roomManager;

    [FormerlySerializedAs("PlayerNameEditProfileText")] public Text playerNameEditProfileText;
    [FormerlySerializedAs("refralCodeEditProfileText")] [FormerlySerializedAs("referalCodeEditProfileText")] [FormerlySerializedAs("ReferalCodeEditProfileText")] 
    public Text referralCodeEditProfileText;
    [FormerlySerializedAs("UserIdEditProfileText")] public Text userIdEditProfileText;
    [FormerlySerializedAs("GamesWonEditProfileText")] public Text gamesWonEditProfileText;
    [FormerlySerializedAs("GamesPlayedEditProfileText")] public Text gamesPlayedEditProfileText;
    [FormerlySerializedAs("TotalWinningsProfileText")] public Text totalWinningsProfileText;
    
    [FormerlySerializedAs("PlayerNameTextMainMenu")] public Text playerNameTextMainMenu;

    public Text editProfileTwoPlayersWins;
    public Text editProfileFourPlayersWins;
    [SerializeField] public Text editProfilePlayerName;
    public UILabel userName;
    public UILabel totalMoney;
    public GameObject adScrollView;

    public GameObject gameSelectionCanvas;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    private void Start()
    {
        playerNameEditProfileText.text = GameManager.Instance.UserName;
        //playerNameTextMainMenu.text = GameManager.Instance.UserName;
        Invoke(nameof(SetUserName), 5f);
        
    }

    void SetUserName()
    {
        userName.text = GameManager.Instance.UserName;
    }
}
