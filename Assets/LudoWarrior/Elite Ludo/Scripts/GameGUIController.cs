using System;
using System.Collections;
using System.Collections.Generic;
using AssemblyCSharp;
//using Facebook.Unity;
//using Photon commented because photon

using UnityEngine;
using SimpleJSON;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.PlayerLoop;
using UnityEngine.EventSystems;
//using AssemblyCSharp;

public class GameGUIController : MonoBehaviour//changed from PunBehaviour to Mono
{
    public GameObject PrizeTopBar;

    public GameObject TIPButtonObject;
    public GameObject TIPObject;
    public GameObject firstPrizeObject;
    public GameObject SecondPrizeObject;
    public GameObject firstPrizeText;
    public GameObject secondPrizeText;
    public GameObject dropdownBtn;

    //public AudioSource WinSound;
    //public AudioSource myTurnSource;
    //public AudioSource oppoTurnSource;
   // public AudioSource LoseSound;
    private bool AllPlayersReady = false;
    // LUDO
    public MultiDimensionalGameObject[] PlayersPawns;
    public GameObject[] PlayersDices;
    public GameObject[] HomeLockObjects;


    [System.Serializable]
    public class MultiDimensionalGameObject
    {
        public GameObject[] objectsArray;
    }

    public GameObject ludoBoard;
    public GameObject[] diceBackgrounds;
    public MultiDimensionalGameObject[] playersPawnsColors;
    public MultiDimensionalGameObject[] playersPawnsMultiple;
    private Color colorRed = new Color(250.0f / 255.0f, 12.0f / 255, 12.0f / 255);
    private Color colorBlue = new Color(0, 86.0f / 255, 255.0f / 255);
    private Color colorYellow = new Color(255.0f / 255.0f, 163.0f / 255, 0);
    private Color colorGreen = new Color(8.0f / 255, 174.0f / 255, 30.0f / 255);


    // END LUDO

    public GameObject GameFinishWindow;
    public GameObject ScreenShotController;
    public GameObject invitiationDialog;
    public GameObject addedFriendWindow;
    //public PhotonView photonView;commented because photon
    public GameObject PlayerInfoWindow;
    public GameObject ChatWindow;
    public GameObject ChatButton;
    private bool SecondPlayerOnDiagonal = true;

    private List<string> PlayersIDs;
    public GameObject[] Players;
    public GameObject[] PlayersTimers;
    public GameObject[] PlayersChatBubbles;
    public GameObject[] PlayersChatBubblesText;
    public GameObject[] PlayersChatBubblesImage;
    private GameObject[] ActivePlayers;
    public GameObject[] PlayersAvatarsButton;

    private List<Sprite> avatars;
    private List<string> names;

    public List<PlayerObject> playerObjects;
    private int myIndex;
    private string myId;


    private Color[] borderColors = new Color[4] { Color.yellow, Color.green, Color.red, Color.blue };

    private int currentPlayerIndex;

    private int ActivePlayersInRoom;

    private Sprite[] emojiSprites;

    private string CurrentPlayerID;
    public string url;

    private List<PlayerObject> playersFinished = new List<PlayerObject>();


    private bool iFinished = false;
    private bool FinishWindowActive = false;

    private int firstPlacePrize;
    private int secondPlacePrize;

    private int requiredToStart = 0;

    //public Font f;

    //pumpkin
    public static bool didPassNplayModeOn = false;

    [Header("TurnBasedAnimation")]
    [SerializeField]
    List<GameObject> AvatarBordersAnimObject, HomeCourtMarkAnimObjects;

    [SerializeField]
    GameObject pauseMenu;
   
    int passNplayIndex = 0;
    // Use this for initialization
    /*void Start()
    {
        if (GameObject.Find("Player1") != null)
        {

            GameManager_LudoWar.Instance.avatarMy = GameObject.Find("Player1").transform.GetChild(1).GetChild(1).GetChild(1).GetChild(0).GetComponent<Image>().sprite;
        }
        requiredToStart = GameManager_LudoWar.Instance.requiredPlayers;
        GameManager_LudoWar.Instance.dropdownButton = dropdownBtn;
        //photonView = GetComponent<PhotonView>(); commented because photon
        if (GameManager_LudoWar.Instance.type == MyGameType.Private)
        {
            requiredToStart = 2;
        }
        Text[] fonts = FindObjectsOfType<Text>();
        //for (int i = 0; i < fonts.Length; i++)
        //    fonts[i].font = f;
        //PhotonNetwork.RaiseEvent((int)EnumPhoton.ReadyToPlay, 0, true, null); commented because photon


        int rotation = UnityEngine.Random.Range(0, 4);


        currentPlayerIndex = 0;
        emojiSprites = GameObject.Find("StaticGameVariablesContainer").GetComponent<StaticGameVariablesController>().emoji;
        myId = GameManager_LudoWar.Instance.playfabManager.PlayFabId;

        if (GameManager_LudoWar.Instance.isLocalMultiplayer && GameManager_LudoWar.Instance.isPlayingWithComputer)
        {
            
            PrizeTopBar.SetActive(false);
            requiredToStart = 0;
            PlayerPrefs.SetInt("EN", 0);
            Proceed();
            

        }
        




        //if (PhotonNetwork.isMasterClient)
        //{

        //    photonView.RPC("SyncNames", PhotonTargets.OthersBuffered, GameManager_LudoWar.Instance.opponentsNames[0], GameManager_LudoWar.Instance.opponentsNames[1], GameManager_LudoWar.Instance.opponentsNames[2], GameManager_LudoWar.Instance.opponentsAvatarsIndex[0], GameManager_LudoWar.Instance.opponentsAvatarsIndex[1], GameManager_LudoWar.Instance.opponentsAvatarsIndex[2]);
            Proceed();
        //}commented because photon





    }*/


    //[PunRPC]commented because photon
    public void SyncNames(string name1,string name2,string name3,int b1, int b2, int b3)
    {
        //if (!PhotonNetwork.isMasterClient)
        //{
            if (GameManager_LudoWar.Instance.opponentsIDs[0] != null &&  GameManager_LudoWar.Instance.opponentsIDs[0].Contains("BOT"))
            {       GameManager_LudoWar.Instance.opponentsNames[0] = name1;
                GameManager_LudoWar.Instance.opponentsAvatars[0] = FindObjectOfType<StaticGameVariablesController>().avatars[b1];
            }
            if (GameManager_LudoWar.Instance.opponentsIDs[1] != null &&  GameManager_LudoWar.Instance.opponentsIDs[1].Contains("BOT"))
            {
                GameManager_LudoWar.Instance.opponentsNames[1] = name2;
                GameManager_LudoWar.Instance.opponentsAvatars[1] = FindObjectOfType<StaticGameVariablesController>().avatars[b2];
            }
            if (GameManager_LudoWar.Instance.opponentsIDs[2] != null &&  GameManager_LudoWar.Instance.opponentsIDs[2].Contains("BOT"))
            {
                GameManager_LudoWar.Instance.opponentsNames[2] = name3;
                GameManager_LudoWar.Instance.opponentsAvatars[2] = FindObjectOfType<StaticGameVariablesController>().avatars[b3];
            }
            Proceed();
        //}commented because photon
    }

    private void Proceed()
    {
        names = GameManager_LudoWar.Instance.opponentsNames;
        names.Insert(0, GameManager_LudoWar.Instance.nameMy);
        playerObjects = new List<PlayerObject>();
        avatars = GameManager_LudoWar.Instance.opponentsAvatars;
        avatars.Insert(0, GameManager_LudoWar.Instance.avatarMy);
        


        PlayersIDs = new List<string>();
        for (int i = 0; i < GameManager_LudoWar.Instance.opponentsIDs.Count; i++)
        {
            if (GameManager_LudoWar.Instance.opponentsIDs[i] != null)
            {
                PlayersIDs.Add(GameManager_LudoWar.Instance.opponentsIDs[i]);
            }
        }

        PlayersIDs.Insert(0, GameManager_LudoWar.Instance.playfabManager.PlayFabId);

        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            playerObjects.Add(new PlayerObject(names[i], PlayersIDs[i], avatars[i]));
         //   Debug.Log("  " + names[i].ToString() + " " + PlayersIDs[i] + "  " + avatars[i]);
        }

        // Bubble sort
        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            for (int j = 0; j < PlayersIDs.Count - 1; j++)
            {
                if (string.Compare(playerObjects[j].id, playerObjects[j + 1].id) == 1)
                {
                    // swaap ids
                    PlayerObject temp = playerObjects[j + 1];
                    playerObjects[j + 1] = playerObjects[j];
                    playerObjects[j] = temp;
                }
            }
        }

        for (int i = 0; i < PlayersIDs.Count; i++)
        {
            Debug.Log(playerObjects[i].id);
        }

        ActivePlayersInRoom = PlayersIDs.Count;

        if (PlayersIDs.Count == 2)
        {
            if (SecondPlayerOnDiagonal)
            {
                Players[1].SetActive(false);
                Players[3].SetActive(false);
                ActivePlayers = new GameObject[2];
                ActivePlayers[0] = Players[0];
                ActivePlayers[1] = Players[2];

                // LUDO
                for (int i = 0; i < PlayersPawns[1].objectsArray.Length; i++)
                {
                    PlayersPawns[1].objectsArray[i].SetActive(false);
                }


                for (int i = 0; i < PlayersPawns[3].objectsArray.Length; i++)
                {
                    PlayersPawns[3].objectsArray[i].SetActive(false);
                }

                // END LUDO
            }
            else
            {

                // LUDO
                for (int i = 0; i < PlayersPawns[21].objectsArray.Length; i++)
                {
                    PlayersPawns[2].objectsArray[i].SetActive(false);
                }

                for (int i = 0; i < PlayersPawns[3].objectsArray.Length; i++)
                {
                    PlayersPawns[3].objectsArray[i].SetActive(false);
                }

                // END LUDO
                Players[2].SetActive(false);
                Players[3].SetActive(false);
                ActivePlayers = new GameObject[2];
                ActivePlayers[0] = Players[0];
                ActivePlayers[1] = Players[1];
            }
        }
        else
        {
            ActivePlayers = Players;
        }

        StartCoroutine(JoinFees());

        int startPos = 0;
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id == GameManager_LudoWar.Instance.playfabManager.PlayFabId)
            {
                startPos = i;
                break;
            }
        }
        int index = 0;
        bool addedMe = false;
        myIndex = startPos;
        GameManager_LudoWar.Instance.myPlayerIndex = myIndex;
        for (int i = startPos; ;)
        {
            if (i == startPos && addedMe) break;

            if (PlayersIDs.Count == 2 && SecondPlayerOnDiagonal)
            {
                if (addedMe)
                {
                    playerObjects[i].timer = PlayersTimers[2];
                    playerObjects[i].ChatBubble = PlayersChatBubbles[2];
                    playerObjects[i].ChatBubbleText = PlayersChatBubblesText[2];
                    playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[2];
                    string id = playerObjects[i].id;
                    PlayersAvatarsButton[2].GetComponent<Button>().onClick.RemoveAllListeners();
                    PlayersAvatarsButton[2].GetComponent<Button>().onClick.AddListener(() => ButtonClick(id));

                    // LUDO
                    playerObjects[i].dice = PlayersDices[2];
                    playerObjects[i].pawns = PlayersPawns[2].objectsArray;

                    for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                    {
                        playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                    }
                    playerObjects[i].homeLockObjects = HomeLockObjects[2];

                    // END LUDO
                }
                else
                {
                    GameManager_LudoWar.Instance.myPlayerIndex = i;
                    playerObjects[i].timer = PlayersTimers[index];
                    playerObjects[i].ChatBubble = PlayersChatBubbles[index];
                    playerObjects[i].ChatBubbleText = PlayersChatBubblesText[index];
                    playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[index];
                    string id = playerObjects[i].id;

                    // LUDO
                    playerObjects[i].dice = PlayersDices[index];
                    playerObjects[i].pawns = PlayersPawns[index].objectsArray;

                    for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                    {
                        playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                    }
                    playerObjects[i].homeLockObjects = HomeLockObjects[index];
                    // END LUDO
                }
            }
            else
            {

                playerObjects[i].timer = PlayersTimers[index];
                playerObjects[i].ChatBubble = PlayersChatBubbles[index];
                playerObjects[i].ChatBubbleText = PlayersChatBubblesText[index];
                playerObjects[i].ChatbubbleImage = PlayersChatBubblesImage[index];

                // LUDO
                playerObjects[i].dice = PlayersDices[index];
                playerObjects[i].pawns = PlayersPawns[index].objectsArray;

                for (int k = 0; k < playerObjects[i].pawns.Length; k++)
                {
                    playerObjects[i].pawns[k].GetComponent<LudoPawnController>().setPlayerIndex(i);
                }
                playerObjects[i].homeLockObjects = HomeLockObjects[index];
                // END LUDO

                string id = playerObjects[i].id;
                if (index != 0)
                {
                    PlayersAvatarsButton[index].GetComponent<Button>().onClick.RemoveAllListeners();
                    PlayersAvatarsButton[index].GetComponent<Button>().onClick.AddListener(() => ButtonClick(id));
                }

            }




            playerObjects[i].AvatarObject = ActivePlayers[index];
            ActivePlayers[index].GetComponent<PlayerAvatarController>().Name.GetComponent<Text>().text = playerObjects[i].name;
            if (playerObjects[i].avatar != null)
            {
                ActivePlayers[index].GetComponent<PlayerAvatarController>().Avatar.GetComponent<Image>().sprite = playerObjects[i].avatar;
            }

            index++;

            if (i < PlayersIDs.Count - 1)
            {
                i++;
            }
            else
            {
                i = 0;
            }

            addedMe = true;
        }

        currentPlayerIndex = GameManager_LudoWar.Instance.firstPlayerInGame;
        GameManager_LudoWar.Instance.currentPlayer = playerObjects[currentPlayerIndex];






        GameManager_LudoWar.Instance.playerObjects = playerObjects;

 
        int payoutCommision = 100 - (int)PlayerPrefs.GetFloat("Comm");
        Debug.Log("Payout Commision is : " + payoutCommision);
        if (ActivePlayersInRoom == 2)
        {
            firstPlacePrize = 2 * (payoutCommision * GameManager_LudoWar.Instance.payoutCoins / 100);
            secondPlacePrize = 0;
        }
        else if (ActivePlayersInRoom == 3)
        {
            firstPlacePrize = 2 * (payoutCommision * GameManager_LudoWar.Instance.payoutCoins / 100);
            secondPlacePrize = GameManager_LudoWar.Instance.payoutCoins;
        }
        else if (ActivePlayersInRoom == 4)
        {
            firstPlacePrize = 3 * (payoutCommision * GameManager_LudoWar.Instance.payoutCoins / 100);
            secondPlacePrize = GameManager_LudoWar.Instance.payoutCoins;
        }
        else
        {
            firstPlacePrize = GameManager_LudoWar.Instance.payoutCoins;
        }

        firstPrizeText.GetComponent<Text>().text = firstPlacePrize + " INR";
        secondPrizeText.GetComponent<Text>().text = secondPlacePrize + " INR";

        if (secondPlacePrize == 0)
        {
            SecondPrizeObject.SetActive(false);
            //  firstPrizeObject.GetComponent<RectTransform>().anchoredPosition = SecondPrizeObject.GetComponent<RectTransform>().anchoredPosition;
        }


        // LUDO

        // Enable home locks

        if (GameManager_LudoWar.Instance.mode == MyGameMode.Quick || GameManager_LudoWar.Instance.mode == MyGameMode.Master)
        {
            for (int i = 0; i < GameManager_LudoWar.Instance.playerObjects.Count; i++)
            {
                GameManager_LudoWar.Instance.playerObjects[i].homeLockObjects.SetActive(true);
            }
            GameManager_LudoWar.Instance.needToKillOpponentToEnterHome = true;
        }
        else
        {
            GameManager_LudoWar.Instance.needToKillOpponentToEnterHome = false;
        }
        //GameManager_LudoWar.Instance.needToKillOpponentToEnterHome = false;

        // END LUDO

        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT"))
            {
                GameManager_LudoWar.Instance.readyPlayersCount++;
            }
        }

        GameManager_LudoWar.Instance.playerObjects = playerObjects;

        // Check if all players are still in room - if not deactivate
        for (int i = 0; i < playerObjects.Count; i++)
        {
            bool contains = false;
            if (!playerObjects[i].id.Contains("_BOT"))
            {
                //for (int j = 0; j < PhotonNetwork.playerList.Length; j++)
                //{
                //    if (PhotonNetwork.playerList[j].NickName.Split('|')[1].Equals(playerObjects[i].id))
                //    {
                //        contains = true;
                //        break;
                //    }
                //}//commented because photon

                if (!contains)
                {
                    GameManager_LudoWar.Instance.readyPlayersCount++;
                    Debug.Log("Ready players: " + GameManager_LudoWar.Instance.readyPlayersCount);
                    //      setPlayerDisconnected(i);
                }
            }
        }

        CheckPlayersIfShouldFinishGame();

        StartCoroutine(waitForPlayersToStart());
    }



    IEnumerator updateUserGame(WWW www)
    {
        yield return www;
        /*
         // check for errors
         if (www.error == null)
         {
            Debug.Log("WWW Result!: " + www.text);// contains all the data sent from the server
         }
         else{
            Debug.Log("WWW Failed!: " + www.text);// contains all the data sent from the server
         }
        */
    }

    private IEnumerator JoinFees()
    {

        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("bidamount", PlayerPrefs.GetInt("EN", 0).ToString());
        Debug.Log("Bud amount" + PlayerPrefs.GetInt("EN", 0));
        string url = StaticStrings.baseURL + "api/join/game";
        Debug.Log(url);
        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text); // there ?

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                Debug.Log(handshake.error.ToString());
            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "Coin Updated")
                {
                    Debug.Log("Entry Charged !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));

                }
            }
        }
    }

    private IEnumerator waitForPlayersToStart()
    {
        
        yield return new WaitForSeconds(0.1f);


        if (GameManager_LudoWar.Instance.readyPlayersCount < requiredToStart)
        {
            StartCoroutine(waitForPlayersToStart());
        }
        else
        {
            AllPlayersReady = true;
            SetTurn();

            // if (myIndex == 0)
            // {
            //     SetMyTurn();
            //     playerObjects[0].dice.GetComponent<GameDiceController>().DisableDiceShadow();
            // }
            // else
            // {
            //     SetOpponentTurn();
            //     playerObjects[currentPlayerIndex].dice.GetComponent<GameDiceController>().DisableDiceShadow();
            // }

        }


    }

    public int GetCurrentPlayerIndex()
    {
        return currentPlayerIndex;
    }

    public void TIPButton()
    {
        if (TIPObject.activeSelf)
        {
            TIPObject.SetActive(false);
        }
        else
        {
            TIPObject.SetActive(true);
        }
    }

    public void FacebookShare()
    {
        if (PlayerPrefs.GetString("LoggedType").Equals("Facebook"))
        {

            Uri myUri = new Uri("https://ludoone.com/ludo.apk");
#if UNITY_IPHONE
            myUri = new Uri("https://itunes.apple.com/us/app/apple-store/id" + StaticStrings.ITunesAppID);
#endif

        /*    FB.ShareLink(
                myUri,
                StaticStrings.facebookShareLinkTitle,
                callback: ShareCallback
            );*/
        }
    }
    /*
    private void ShareCallback(IShareResult result)
    {
        if (result.Cancelled || !String.IsNullOrEmpty(result.Error))
        {
            Debug.Log("ShareLink Error: " + result.Error);
        }
        else if (!String.IsNullOrEmpty(result.PostId))
        {
            // Print post identifier of the shared content
            Debug.Log(result.PostId);
        }
        else
        {
            // Share succeeded without postID
            GameManager_LudoWar.Instance.playfabManager.addCoinsRequest(StaticStrings.rewardCoinsForShareViaFacebook);
            Debug.Log("ShareLink success!");
        }
    }
    */
    public void StopAndFinishGame()
    {
        StopTimers();
        //SetFinishGame(PhotonNetwork.player.NickName.Split('|')[1], true);commented because photon
        ShowGameFinishWindow();
    }

    public void ShareScreenShot()
    {

#if UNITY_ANDROID
        string text = StaticStrings.ShareScreenShotText;
        text = text + " " + "https://mydreamludo.com/" + StaticStrings.AndroidPackageName;
        ScreenShotController.GetComponent<NativeShare>().ShareScreenshotWithText(text);
#elif UNITY_IOS
        string text = StaticStrings.ShareScreenShotText;
        text = text + " " + "https://itunes.apple.com/us/app/apple-store/id" + StaticStrings.ITunesAppID;
        ScreenShotController.GetComponent<NativeShare>().ShareScreenshotWithText(text);
#endif


    }

    public void ShowGameFinishWindow()
    {
        if (!FinishWindowActive)
        {

            //AdsManager.Instance.adsScript.ShowAd(AdLocation.GameFinishWindow);
            FinishWindowActive = true;

            List<PlayerObject> otherPlayers = new List<PlayerObject>();

            for (int i = 0; i < playerObjects.Count; i++)
            {
                PlayerAvatarController controller = playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>();
                if (controller.Active && !controller.finished)
                {
                    otherPlayers.Add(playerObjects[i]);
                }
            }
            // GameManager_LudoWar.Instance.initMenuScript.PlayBackgroundMusic();

            GameFinishWindow.GetComponent<GameFinishWindowController>().showWindow(playersFinished, otherPlayers, firstPlacePrize, secondPlacePrize,playerObjects);
        }
    }

    private void ButtonClick(string id)
    {

        int index = 0;

        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id == id)
            {
                index = i;
                break;
            }
        }

        CurrentPlayerID = id;

        if (playerObjects[index].AvatarObject.GetComponent<PlayerAvatarController>().Active)
        {
            PlayerInfoWindow.GetComponent<PlayerInfoController>().ShowPlayerInfo(playerObjects[index].avatar, playerObjects[index].name, playerObjects[index].data);
        }

    }

    public void AddFriendButtonClick()
    {
        if (!CurrentPlayerID.Contains("_BOT"))
        {
            /*
            AddFriendRequest request = new AddFriendRequest()
            {
                FriendPlayFabId = CurrentPlayerID,
            };

            PlayFabClientAPI.AddFriend(request, (result) =>
            {
                PhotonNetwork.RaiseEvent((int)EnumPhoton.AddFriend, PhotonNetwork.playerName + ";" + GameManager_LudoWar.Instance.nameMy + ";" + CurrentPlayerID, true, null);
                addedFriendWindow.SetActive(true);
                Debug.Log("Added friend successfully");
            }, (error) =>
            {
                addedFriendWindow.SetActive(true);
                Debug.Log("Error adding friend: " + error.Error);
            }, null);
        }
        else
        {
            Debug.Log("Add Friend - It's bot!");
            addedFriendWindow.SetActive(true);
        }*/
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (pauseMenu.activeSelf)
        {
            if (!EventSystem.current.currentSelectedGameObject)
            {
                pauseMenu.gameObject.SetActive(false);
                restartTimer();
            }
        }
    }

    public void FinishedGame()
    {
        //if (GameManager_LudoWar.Instance.currentPlayer.id == PhotonNetwork.player.NickName.Split('|')[1])
        //{
        //    SetFinishGame(GameManager_LudoWar.Instance.currentPlayer.id, true);
        //}
        //else
        //{
        //    SetFinishGame(GameManager_LudoWar.Instance.currentPlayer.id, false);
        //}

        // SetFinishGame(PhotonNetwork.player.NickName, true);
    }
    private string Wintype = "twoplayerwin";

    private void SetFinishGame(string id, bool me)
    {
        Debug.Log("id====" + id + "me=====" + me);
        if (!me || !iFinished)
        {
            Debug.Log("SET FINISH" + me);
            ActivePlayersInRoom--;

            int index = GetPlayerPosition(id);


            if (index == -1)
                index = 0;
            playersFinished.Add(playerObjects[index]);


            PlayerAvatarController controller = playerObjects[index].AvatarObject.GetComponent<PlayerAvatarController>();
            controller.Name.GetComponent<Text>().text = "";
            controller.Active = false;
            controller.finished = true;

            playerObjects[index].dice.SetActive(false);

            int position = playersFinished.Count;
            if (position == 1)
            {
                controller.Crown.SetActive(true);
            }

            if (me)
            {
                //PhotonNetwork.BackgroundTimeout = StaticStrings.photonDisconnectTimeoutLong;commented because photon
                iFinished = true;
                if (ActivePlayersInRoom >= 0)
                {
                    //PhotonNetwork.RaiseEvent((int)EnumPhoton.FinishedGame, PhotonNetwork.player.NickName.Split('|')[1], true, null);commented because photon
                    Debug.Log("set finish call finish turn");
                    SendFinishTurn();
                }


                Debug.Log("--pos->"+ position);

                if (position == 1)
                {
                    // WinSound.Play();
                    GameAudioManager.current.WinGameSound();
                    Debug.Log("-type-->" + GameManager_LudoWar.Instance.type);
                    if (GameManager_LudoWar.Instance.type == MyGameType.TwoPlayer)
                    {
                        //    data.Add(MyPlayerData.TwoPlayerWinsKey, (GameManager_LudoWar.Instance.myPlayerData.GetTwoPlayerWins() + 1).ToString());
                        //    url = StaticStrings.baseURL+"update-games-win.php?playfab_id="+GameManager_LudoWar.Instance.playfabManager.PlayFabId+"&avl_coins="+data[MyPlayerData.CoinsKey]+"&total_earning="+data[MyPlayerData.TotalEarningsKey]+"&two_player_wins="+data[MyPlayerData.TwoPlayerWinsKey]+"&four_player_wins="+"&win_amount="+firstPlacePrize.ToString();
                        Wintype = "twoplayerwin";
                        StartCoroutine(WinAmount(firstPlacePrize,true));
                   
                    }
                    else if (GameManager_LudoWar.Instance.type == MyGameType.FourPlayer)
                    {
                        //         data.Add(MyPlayerData.FourPlayerWinsKey, (GameManager_LudoWar.Instance.myPlayerData.GetFourPlayerWins() + 1).ToString());
                        //     url = StaticStrings.baseURL+"update-games-win.php?playfab_id="+GameManager_LudoWar.Instance.playfabManager.PlayFabId+"&avl_coins="+data[MyPlayerData.CoinsKey]+"&total_earning="+data[MyPlayerData.TotalEarningsKey]+"&two_player_wins=&four_player_wins="+data[MyPlayerData.FourPlayerWinsKey]+"&win_amount="+firstPlacePrize.ToString();
                        Wintype = "fourplayerwin";
                        StartCoroutine(WinAmount(firstPlacePrize,true));
                    }
                    else if(GameManager_LudoWar.Instance.type == MyGameType.Private)
                    {
                        Wintype = "Private";
                        StartCoroutine(WinAmount(firstPlacePrize,true));
                    }
             //       GameManager_LudoWar.Instance.myPlayerData.UpdateUserData(data);

                    //call api to update game played
                    // string url = "https://ludowire.com/admin/update-games-win.php?playfab_id="+GameManager_LudoWar.Instance.playfabManager.PlayFabId+"&avl_coins="+data[MyPlayerData.CoinsKey]+"&total_earning="+data[MyPlayerData.TotalEarningsKey]+"&two_player_wins="+data[myPlayerData.TwoPlayerWinsKey]+"&four_player_wins="+data[MyPlayerData.FourPlayerWinsKey];
                   
                }
                else if (position == 2 && GameManager_LudoWar.Instance.type == MyGameType.FourPlayer)
                {
                    
                    
                    StartCoroutine(WinAmount(secondPlacePrize,true));
                    //call api to update game played

                }
            }
            else if (GameManager_LudoWar.Instance.currentPlayer.isBot)
            {
                SendFinishTurn();
                GameAudioManager.current.GameLoseSound();
              //  LoseSound.Play();
            }
            controller.setPositionSprite(position);
            CheckPlayersIfShouldFinishGame();
        }
    }
    private IEnumerator WinAmount(int win,bool status)
    {
        string entrycoin = GameManager_LudoWar.Instance.payoutCoins.ToString();
        string wincoin = Mathf.Abs(win - GameManager_LudoWar.Instance.payoutCoins).ToString();
        Debug.Log("total win--->"+win);
        Debug.Log("winamount-->" + (Mathf.Abs(win - GameManager_LudoWar.Instance.payoutCoins)).ToString());
        Debug.Log("entrycoin-->" + GameManager_LudoWar.Instance.payoutCoins.ToString());
        WWWForm form = new WWWForm();
        form.AddField("playerid", PlayerPrefs.GetString("PID", ""));
        form.AddField("entrycoin", entrycoin);
        form.AddField("winamount", wincoin);
        form.AddField("status", "win");
        form.AddField("wintype", Wintype);

        string url = StaticStrings.baseURL + "api/gameplay/status";

        using (UnityWebRequest handshake = UnityWebRequest.Post(url, form))
        {
            yield return handshake.SendWebRequest();
            Debug.Log(handshake.downloadHandler.text);

            if (handshake.isHttpError || handshake.isNetworkError || handshake.isNetworkError)
            {
                print("Error");

            }
            else
            {
                JSONNode jsonNode = JSON.Parse(handshake.downloadHandler.text);
                if (jsonNode["notice"] == "User Win Status Update")
                {
                    Debug.Log("Won Amount added !");
                    PlayerPrefs.SetInt("Coins", int.Parse(jsonNode["totalcoin"].Value));

                }
            }
        }
        }

    public int GetPlayerPosition(string id)
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Equals(id))
            {
                return i;
            }
        }
        return -1;
    }

    public void SendFinishTurn()
    {
        if (!FinishWindowActive && ActivePlayersInRoom > 1)
        {
            if (!GameDiceController.didPassNPlay)
            {

                if (GameManager_LudoWar.Instance.currentPlayer.isBot)
                {
                   
                    BotDelay();
                    
                }
                else
                {
                    //PhotonNetwork.RaiseEvent((int)EnumPhoton.NextPlayerTurn, myIndex, true, null);commented because photon

                    //currentPlayerIndex = (myIndex + 1) % playerObjects.Count;

                    Debug.Log("PLAYER BEFORE: " + currentPlayerIndex);

                    setCurrentPlayerIndex(myIndex);

                    Debug.Log("PLAYER AFTER: " + currentPlayerIndex + " isbot: " + GameManager_LudoWar.Instance.currentPlayer.isBot);

                    SetTurn();
                    //SetOpponentTurn();

                    GameManager_LudoWar.Instance.miniGame.setOpponentTurn();
                }

            }
            else
            {
                if (didPassNplayModeOn)
                {
                    didPassNplayModeOn = false;

                    SetPassNPlayModeTurn();

                    Debug.Log("Not Compuet Mode");
                }
            }
            Debug.Log("Total Players: "+GameManager_LudoWar.Instance.currentPlayersCount);
            MarkedAnimation(currentPlayerIndex);
        }
    }


    //pumpkin
    private void MarkedAnimation(int ind)
    {
        for(int i = 0; i < 4; i++)
        {
            AvatarBordersAnimObject[i].gameObject.SetActive(false);
            HomeCourtMarkAnimObjects[i].gameObject.SetActive(false);
        }
        if (GameManager_LudoWar.Instance.type==MyGameType.TwoPlayer)
        {
            AvatarBordersAnimObject[ind*2].gameObject.SetActive(true);
            HomeCourtMarkAnimObjects[ind*2].gameObject.SetActive(true);
        }
        else
        {
            AvatarBordersAnimObject[ind].gameObject.SetActive(true);
            HomeCourtMarkAnimObjects[ind].gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        //PhotonNetwork.OnEventCall += this.OnEvent;commented because photon
    }


    void OnDestroy()
    {
        //PhotonNetwork.OnEventCall -= this.OnEvent;commented because photon
    }

    private void OnEvent(byte eventcode, object content, int senderid)
    {
        Debug.Log("received event:========> " + eventcode);
        if (eventcode == (int)EnumPhoton.NextPlayerTurn)
        {
            if (playerObjects[(int)content].AvatarObject.GetComponent<PlayerAvatarController>().Active &&
                currentPlayerIndex == (int)content)
            {
                if (!FinishWindowActive)
                {
                    setCurrentPlayerIndex((int)content);

                    SetTurn();
                }
            }
        }
        else if (eventcode == (int)EnumPhoton.SendChatMessage)
        {
            string[] message = ((string)content).Split(';');
          


            string str = message[1];
            string[] name = str.Split('|');
            
            Debug.Log("======playerObjects======" + playerObjects.Count + "===========" + name[0] + "=========="+name[1]);
            for (int i = 0; i < playerObjects.Count; i++)
            {
                if (playerObjects[i].id.Equals(name[1]))
                {
                    Debug.Log("check ==" + playerObjects[i].ChatbubbleImage.gameObject.name);
                    playerObjects[i].ChatBubbleText.SetActive(true);
                    playerObjects[i].ChatbubbleImage.SetActive(false);
                    playerObjects[i].ChatBubbleText.GetComponent<Text>().text = message[0];
                    playerObjects[i].ChatBubble.GetComponent<Animator>().Play("MessageBubbleAnimation");
                }
            }
        }
        else if (eventcode == (int)EnumPhoton.SendChatEmojiMessage)
        {
            string[] message = ((string)content).Split(';');
            Debug.Log("Received message " + message[0] + " from " + message[1]);
            for (int i = 0; i < playerObjects.Count; i++)
            {
                if (playerObjects[i].id.Equals(message[1]))
                {
                    playerObjects[i].ChatBubbleText.SetActive(false);
                    playerObjects[i].ChatbubbleImage.SetActive(true);
                    int index = int.Parse(message[0]);

                    if (index > emojiSprites.Length - 1)
                    {
                        index = emojiSprites.Length;
                    }
                    playerObjects[i].ChatbubbleImage.GetComponent<Image>().sprite = emojiSprites[index];
                    playerObjects[i].ChatBubble.GetComponent<Animator>().Play("MessageBubbleAnimation");
                }
            }
        }
        else if (eventcode == (int)EnumPhoton.AddFriend)
        {
            if (PlayerPrefs.GetInt(StaticStrings.FriendsRequestesKey, 0) == 0)
            {
                string[] data = ((string)content).Split(';');
                //if (PhotonNetwork.playerName.Equals(data[2]))
                //    invitiationDialog.GetComponent<PhotonChatListener2>().showInvitationDialog(data[0], data[1], null);commented because photon
            }
            else
            {
                Debug.Log("Invitations OFF");
            }

        }
        else if (eventcode == (int)EnumPhoton.FinishedGame)
        {
            string message = (string)content;
            SetFinishGame(message, false);

        }
    }



    private void SetMyTurn()
    {
        GameManager_LudoWar.Instance.isMyTurn = true;
        GameAudioManager.current.UserturnSound();
        if (GameManager_LudoWar.Instance.miniGame != null)
            GameManager_LudoWar.Instance.miniGame.setMyTurn();


        StartTimer();
    }

    private void BotTurn()
    {
        //oppoTurnSource.Play();
        //GameManager_LudoWar.Instance.currentPlayer = playerObjects[currentPlayerIndex];
        GameManager_LudoWar.Instance.isMyTurn = false;
        Debug.Log("Bot Turn");
        StartTimer();

        GameManager_LudoWar.Instance.miniGame.BotTurn(true);

        //Invoke("BotDelay", 2.0f);

    }

    private void SetTurn()
    {
        
        Debug.Log("SET TURN CALLED");
        //pumpkin Notes--> controlling shadow
        for (int i = 0; i < playerObjects.Count; i++)
        {
            playerObjects[i].dice.GetComponent<GameDiceController>().EnableDiceShadow();
        }

        playerObjects[currentPlayerIndex].dice.GetComponent<GameDiceController>().DisableDiceShadow();
        Debug.Log("Player Name: "+currentPlayerIndex);

        GameManager_LudoWar.Instance.currentPlayer = playerObjects[currentPlayerIndex];
        
        //pumpkin-->controlling button interactability
        if (playerObjects[currentPlayerIndex].id == myId)
        {
            SetMyTurn();
         
        }
        else if (playerObjects[currentPlayerIndex].isBot)
        {
            BotTurn();
        }
        else
        {
            SetOpponentTurn();
           
        }
    }
    //pumpkin
    private void SetPassNPlayModeTurn()
    {
        
        for (int i = 0; i < playerObjects.Count; i++)
        {
         
            playerObjects[i].dice.GetComponent<GameDiceController>().EnableDiceShadow();
            playerObjects[i].dice.GetComponent<GameDiceController>().DisableShot();

        }
       //currentPlayerIndex = passNplayIndex;


       // if (passNplayIndex >= playerObjects.Count)
       // {
       //     passNplayIndex = 0;
       // }
        setCurrentPlayerIndex(currentPlayerIndex);
        // playerObjects[currentPlayerIndex].timer.gameObject.SetActive(true);


        playerObjects[currentPlayerIndex].dice.GetComponent<GameDiceController>().DisableDiceShadow();
        
        playerObjects[currentPlayerIndex].dice.GetComponent<GameDiceController>().EnableShot();
        GameManager_LudoWar.Instance.currentPlayer = playerObjects[currentPlayerIndex];


    
        
        
      //  passNplayIndex++;

        StartTimer();

    }


    
  

    private void BotDelay()
    {
        if (!FinishWindowActive)
        {
            setCurrentPlayerIndex(currentPlayerIndex);
            SetTurn();
        }

    }

  


    private void setCurrentPlayerIndex(int current)
    {

        while (true)
        {
            current = current + 1;
            currentPlayerIndex = (current) % playerObjects.Count;
            GameManager_LudoWar.Instance.currentPlayer = playerObjects[currentPlayerIndex];
            if (playerObjects[currentPlayerIndex].AvatarObject.GetComponent<PlayerAvatarController>().Active) break;
        }

    }

    private void SetOpponentTurn()
    {
       
        Debug.Log("Opponent turn");
      //  oppoTurnSource.Play();
        GameManager_LudoWar.Instance.isMyTurn = false;
   
        /*if (playerObjects[currentPlayerIndex].id.Contains("_BOT"))
        {
            BotTurn();
        }*/

        StartTimer();
    }

    private void StartTimer()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (i == currentPlayerIndex)
            {
                playerObjects[currentPlayerIndex].timer.SetActive(true);
            }
            else
            {
                playerObjects[i].timer.SetActive(false);
            }
        }
    }

    public void StopTimers()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            playerObjects[i].timer.SetActive(false);
        }
    }

    public void PauseTimers()
    {
        playerObjects[currentPlayerIndex].timer.GetComponent<UpdatePlayerTimer>().Pause();
    }

    public void restartTimer()
    {
        Debug.Log("restart timer index:" + currentPlayerIndex);
        playerObjects[currentPlayerIndex].timer.GetComponent<UpdatePlayerTimer>().restartTimer();
    }

    //public override void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer)
    //{
    //    Debug.Log("Player disconnected: " + otherPlayer.NickName);

    //    for (int i = 0; i < playerObjects.Count; i++)
    //    {
    //        if (playerObjects[i].id.Equals(otherPlayer.NickName.Split('|')[1].ToString()))
    //        {
    //            Debug.Log( " Yes Gone !");
    //            setPlayerDisconnected(i);
    //            break;
    //        }
    //    }

    //    CheckPlayersIfShouldFinishGame();
    //}

    // public void CheckPlayersIfShouldFinishGame()
    // {
    //     if (!FinishWindowActive)
    //     {
    //         if ((ActivePlayersInRoom == 1 && !iFinished) || ActivePlayersInRoom == 1)
    //         {

    //             StopAndFinishGame();
    //         }

    //         if (iFinished && ActivePlayersInRoom == 1 && CheckIfOtherPlayerIsBot())
    //         {
    //             AddBotToListOfWinners();
    //             StopAndFinishGame();
    //         }
    //     }
    // }


    public void CheckPlayersIfShouldFinishGame()
    {
        if (!FinishWindowActive)
        {
            if ((ActivePlayersInRoom == 1 && !iFinished))
            {
                StopAndFinishGame();
                return;
            }

            if (ActivePlayersInRoom == 0)
            {
                StopAndFinishGame();
                return;
            }

            if (iFinished && ActivePlayersInRoom == 1 && CheckIfOtherPlayerIsBot())
            {
                AddBotToListOfWinners();
                StopAndFinishGame();
                return;
            }

            if (ActivePlayersInRoom > 1 && iFinished)
            {
                TIPButtonObject.SetActive(true);
            }



        }
    }
    public void AddBotToListOfWinners()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT") && playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().Active)
            {
                playersFinished.Add(playerObjects[i]);
            }
        }
    }

    public bool CheckIfOtherPlayerIsBot()
    {
        for (int i = 0; i < playerObjects.Count; i++)
        {
            if (playerObjects[i].id.Contains("_BOT") && playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().Active)
            {
                playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().finished = true;
                return true;
            }
        }
        return false;
    }

    public void setPlayerDisconnected(int i)
    {
       
        requiredToStart--;
        if (!FinishWindowActive)
        {
            if (!playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().finished)
                ActivePlayersInRoom--;

            Debug.Log("Active players: " + ActivePlayersInRoom);
            if (currentPlayerIndex == i && ActivePlayersInRoom > 1)
            {

                setCurrentPlayerIndex(currentPlayerIndex);
                if (AllPlayersReady)
                    SetTurn();
            }

            playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().PlayerLeftRoom();

            // LUDO
            playerObjects[i].dice.SetActive(false);
            if (!playerObjects[i].AvatarObject.GetComponent<PlayerAvatarController>().finished)
            {
                for (int j = 0; j < playerObjects[i].pawns.Length; j++)
                {
                    // playerObjects[i].pawns[j].SetActive(false);
                    playerObjects[i].pawns[j].GetComponent<LudoPawnController>().GoToInitPosition(false);
                }
            }
            // END LUDO
        }
    }

    public void LeaveGame(bool finishWindow)
    {
        if (GameDiceController.didPassNPlay)
        {
            GameDiceController.didPassNPlay = false;
        }
        if (GameManager_LudoWar.Instance.isLocalMultiplayer && !GameManager_LudoWar.Instance.isPlayingWithComputer)
        {
            GameManager_LudoWar.Instance.playfabManager.roomOwner = false;
        GameManager_LudoWar.Instance.roomOwner = false;
        // GameManager_LudoWar.Instance.type = MyGameType.TwoPlayer;
        GameManager_LudoWar.Instance.resetAllData();
        //SceneManager.LoadScene("MenuScene 1");
            // SavingWindow.SetActive(true);
        }
        else{
        if (!iFinished || finishWindow)
        {
            PlayerPrefs.SetInt("GamesPlayed", PlayerPrefs.GetInt("GamesPlayed", 1) + 1);
            //SceneManager.LoadScene("MenuScene 1");
                //PhotonNetwork.BackgroundTimeout = StaticStrings.photonDisconnectTimeoutLong;commented because photon

                //GameManager_LudoWar.Instance.cueController.removeOnEventCall();
                //PhotonNetwork.LeaveRoom();commented because photon

                //GameManager_LudoWar.Instance.playfabManager.roomOwner = false;
            GameManager_LudoWar.Instance.roomOwner = false;
            GameManager_LudoWar.Instance.resetAllData();

        }
        else
        {
            ShowGameFinishWindow();
        }
        }
    }

    public void ShowHideChatWindow()
    {
        if (!ChatWindow.activeSelf)
        {
            ChatWindow.SetActive(true);
            ChatButton.GetComponent<Text>().text = "X";
        }
        else
        {
            ChatWindow.SetActive(false);
            ChatButton.GetComponent<Text>().text = "CHAT";
        }
    }

    public void ShowHideDropdown()
    {
        if (!dropdownBtn.activeSelf)
        {
            dropdownBtn.SetActive(true);
            // ChatButton.GetComponent<Text>().text = "X";
        }
        else
        {
            dropdownBtn.SetActive(false);
            // ChatButton.GetComponent<Text>().text = "CHAT";
        }
    }


       


}
