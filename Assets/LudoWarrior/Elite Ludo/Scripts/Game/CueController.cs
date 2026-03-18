using UnityEngine;
using System.Collections;
using AssemblyCSharp;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

public class CueController : MonoBehaviour
{


    [HideInInspector]
    public bool isServer;

    public GameObject youWonMessage;
    private bool canShowControllers = true;
    public GameObject prizeText;
    private AudioSource[] audioSources;
    public GameObject audioController;
    public GameObject invitiationDialog;
    public GameObject chatButton;
    public GameControllerScript gameControllerScript;


    void Start()
    {

        gameControllerScript = GameObject.Find("GameController").GetComponent<GameControllerScript>();

        if (GameManager_LudoWar.Instance.offlineMode)
        {
            chatButton.SetActive(false);
        }


        if (!GameManager_LudoWar.Instance.offlineMode)
            GameManager_LudoWar.Instance.playfabManager.addCoinsRequest(-GameManager_LudoWar.Instance.payoutCoins);


        GameManager_LudoWar.Instance.audioSources = audioController.GetComponents<AudioSource>();
        audioSources = GetComponents<AudioSource>();

        GameManager_LudoWar.Instance.iWon = false;
        GameManager_LudoWar.Instance.iLost = false;
        GameManager_LudoWar.Instance.iDraw = false;


        setPrizeText();


        GameManager_LudoWar.Instance.cueController = this;

        isServer = false;

        if (GameManager_LudoWar.Instance.roomOwner)
        {
            isServer = true;
        }

    }


    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            //PhotonNetwork.RaiseEvent(151, 1, true, null);
            //PhotonNetwork.SendOutgoingCommands();commented because photon
            Debug.Log("Application pause");
        }
        else
        {
            //PhotonNetwork.RaiseEvent(152, 1, true, null);
            //PhotonNetwork.SendOutgoingCommands();commented because photon
            Debug.Log("Application resume");
        }
    }



    private void setPrizeText()
    {
        int prizeCoins = GameManager_LudoWar.Instance.payoutCoins * 2;

        if (prizeCoins >= 1000)
        {
            if (prizeCoins >= 1000000)
            {
                if (prizeCoins % 1000000.0f == 0)
                {
                    prizeText.GetComponent<Text>().text = (prizeCoins / 1000000.0f).ToString("0") + "M";

                }
                else
                {
                    prizeText.GetComponent<Text>().text = (prizeCoins / 1000000.0f).ToString("0.0") + "M";

                }

            }
            else
            {
                if (prizeCoins % 1000.0f == 0)
                {
                    prizeText.GetComponent<Text>().text = (prizeCoins / 1000.0f).ToString("0") + "k";
                }
                else
                {
                    prizeText.GetComponent<Text>().text = (prizeCoins / 1000.0f).ToString("0.0") + "k";
                }

            }
        }
        else
        {
            prizeText.GetComponent<Text>().text = prizeCoins + "";
        }

        if (GameManager_LudoWar.Instance.offlineMode)
        {
            prizeText.GetComponent<Text>().text = "Practice";
        }
    }




    void Awake()
    {
        //PhotonNetwork.OnEventCall += this.OnEvent;commented because photon
    }

    public void removeOnEventCall()
    {
        //PhotonNetwork.OnEventCall -= this.OnEvent;commented because photon
    }


    void Update()
    {

    }

    void FixedUpdate()
    {

    }


    void OnDestroy()
    {
        //PhotonNetwork.OnEventCall -= this.OnEvent;commented because photon
    }

    // Multiplayer data received
    private void OnEvent(byte eventcode, object content, int senderid)
    {

        // if (!isServer && eventcode == 0)
        // {

        // }
        // else if (eventcode == 19)
        // { // Opponent Won!
        //     HideAllControllers();
        //     GameManager_LudoWar.Instance.audioSources[3].Play();
        //     youWonMessage.SetActive(true);
        //     youWonMessage.GetComponent<YouWinMessageChangeSprite>().changeSprite();
        //     youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //     GameManager_LudoWar.Instance.iWon = false;
        // }
        // else if (eventcode == 20)
        // { // You won!
        //     HideAllControllers();
        //     GameManager_LudoWar.Instance.audioSources[3].Play();
        //     youWonMessage.SetActive(true);
        //     youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //     GameManager_LudoWar.Instance.iWon = true;
        // }
        // else if (eventcode == 21)
        // { // You draw!
        //     HideAllControllers();
        //     GameManager_LudoWar.Instance.audioSources[3].Play();
        //     youWonMessage.SetActive(true);
        //     youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //     GameManager_LudoWar.Instance.iDraw = true;
        // }
        // else if (eventcode == 192)
        // { // Invitiation received
        //     invitiationDialog.GetComponent<PhotonChatListener2>().showInvitationDialog(null, null, null);
        // }
        // else if (eventcode == 151)
        // { // Opponent paused game
        //     // if (isServer)
        //     //     ShotPowerIndicator.anim.Play("ShotPowerAnimation");
        //     GameManager_LudoWar.Instance.opponentActive = false;
        //     GameManager_LudoWar.Instance.stopTimer = true;
        //     GameManager_LudoWar.Instance.gameControllerScript.showMessage(StaticStrings.waitingForOpponent + " " + StaticStrings.photonDisconnectTimeout);
        // }
        // else if (eventcode == 152)
        // { // Opponent resumed game
        //     // if (canShowControllers && isServer && !shotMyTurnDone)
        //     //     ShotPowerIndicator.anim.Play("MakeVisible");
        //     GameManager_LudoWar.Instance.opponentActive = true;

        //     // if ((isServer && !shotMyTurnDone) || !isServer)
        //     GameManager_LudoWar.Instance.stopTimer = false;
        //     // GameManager_LudoWar.Instance.gameControllerScript.hideBubble();

        // }
        // else if (eventcode == 9)
        // { // My turn - show cue and lines

        //     setMyTurn();
        // }

    }

    public void setOpponentTurn()
    {
        isServer = false;
        gameControllerScript.resetTimers(2, true);
        GameManager_LudoWar.Instance.miniGame.setOpponentTurn();
    }

    public void setMyTurn()
    {
        GameManager_LudoWar.Instance.myTurnDone = false;
        isServer = true;
        gameControllerScript.resetTimers(1, true);
        GameManager_LudoWar.Instance.miniGame.setMyTurn();
    }

    public void checkShot()
    {
        if (GameManager_LudoWar.Instance.iWon)
        {
            IWon();
        }
        else if (GameManager_LudoWar.Instance.iLost)
        {
            ILost();
        }
    }


    public void IWon()
    {
        GameManager_LudoWar.Instance.iWon = true;
        HideAllControllers();
        GameManager_LudoWar.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //if (!GameManager_LudoWar.Instance.offlineMode)
            //PhotonNetwork.RaiseEvent(19, null, true, null);commented because photon
    }

    public void Draw()
    {
        GameManager_LudoWar.Instance.iDraw = true;
        HideAllControllers();
        GameManager_LudoWar.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //if (!GameManager_LudoWar.Instance.offlineMode)
        //    PhotonNetwork.RaiseEvent(21, null, true, null);commented because photon
    }

    public void ILost()
    {
        GameManager_LudoWar.Instance.iWon = false;
        HideAllControllers();
        GameManager_LudoWar.Instance.audioSources[3].Play();
        youWonMessage.SetActive(true);
        youWonMessage.GetComponent<YouWinMessageChangeSprite>().changeSprite();
        youWonMessage.GetComponent<Animator>().Play("YouWinMessageAnimation");
        //if (!GameManager_LudoWar.Instance.offlineMode)
        //    PhotonNetwork.RaiseEvent(20, null, true, null);commented because photon
    }

    public void setTurnOffline(bool showTurnMessage)
    {

    }





    private void ShowAllControllers()
    {
        if (canShowControllers)
        {
            Debug.Log("Showing controllers");
        }
    }

    public void HideAllControllers()
    {

    }

    public void stopTimer()
    {
        GameManager_LudoWar.Instance.stopTimer = true;
    }

}
