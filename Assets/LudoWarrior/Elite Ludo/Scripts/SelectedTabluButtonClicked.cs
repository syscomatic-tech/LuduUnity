using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SelectedTabluButtonClicked : MonoBehaviour
{

    public int tableNumber;
    public int fee;

    // Use this for initialization

    void Start()
    {
        Debug.Log("start");
        gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        gameObject.GetComponent<Button>().onClick.AddListener(startGame);
    }

    // Update is called once per frame
    void Update()
    {

    }



    public void startGame()
    {

        GameManager_LudoWar.Instance.GameScene = "GameScene";
        GameManager_LudoWar.Instance.requiredPlayers = tableNumber;

        Debug.Log("Fee: " + fee + "  Coins: " + GameManager_LudoWar.Instance.myPlayerData.GetCoins());
        if (GameManager_LudoWar.Instance.myPlayerData.GetCoins() >= fee)
        {

            if (GameManager_LudoWar.Instance.inviteFriendActivated)
            {
                GameManager_LudoWar.Instance.tableNumber = tableNumber;
                GameManager_LudoWar.Instance.payoutCoins = fee;
                GameManager_LudoWar.Instance.initMenuScript.backToMenuFromTableSelect();
                GameManager_LudoWar.Instance.playfabManager.challengeFriend(GameManager_LudoWar.Instance.challengedFriendID, "" + fee + ";" + tableNumber);

            }
            else if (GameManager_LudoWar.Instance.offlineMode)
            {
                GameManager_LudoWar.Instance.payoutCoins = fee;
                if (!GameManager_LudoWar.Instance.gameSceneStarted)
                {
                    SceneManager.LoadScene(GameManager_LudoWar.Instance.GameScene);
                    GameManager_LudoWar.Instance.gameSceneStarted = true;
                }
            }
            else
            {
                GameManager_LudoWar.Instance.tableNumber = tableNumber;
                GameManager_LudoWar.Instance.payoutCoins = fee;
                GameManager_LudoWar.Instance.facebookManager.startRandomGame();
            }

        }
        else
        {
            GameManager_LudoWar.Instance.dialog.SetActive(true);
        }

    }


}
