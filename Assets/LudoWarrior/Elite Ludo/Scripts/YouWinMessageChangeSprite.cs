using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using AssemblyCSharp;

public class YouWinMessageChangeSprite : MonoBehaviour
{

    public Sprite other;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void changeSprite()
    {
        GetComponent<Image>().sprite = other;
    }

    public void loadWinnerScene()
    {
        if (GameManager_LudoWar.Instance.offlineMode)
        {
            GameManager_LudoWar.Instance.playfabManager.roomOwner = false;
            GameManager_LudoWar.Instance.roomOwner = false;
            GameManager_LudoWar.Instance.resetAllData();
            SceneManager.LoadScene("MenuScene");
            //PhotonNetwork.BackgroundTimeout = StaticStrings.photonDisconnectTimeoutLong; ;commented because photon
            // if (GameManager_LudoWar.Instance.offlineMode && StaticStrings.showAdWhenLeaveGame)
            //     AdsManager.Instance.adsScript.ShowAd();

        }
        else
        {
            SceneManager.LoadScene("WinnerScene");
        }

    }
}
