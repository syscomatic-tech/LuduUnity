using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class LudoPlayerController : MonoBehaviour
{
    [Header("AI")] public bool isAUTO = false;
    [Header("Ignore")] public bool isIgnored = false;
    public UIToggle AutoModeToggle;
    [Space(15.0f)] public float limitTime = 0.0f;
    public bool isChecked = false;
    bool buffAuto = false;
    private LudoRoundController RoundController;
    public LudoRoundController roundController;
    public LudoDiceController DiceController;
    public GameObject diceController;
    public GameObject UserProfilePanel;
    public UILabel NickNameLabel;
    public UITexture Photo;
    public UISprite Timer;
    public Transform Chat;
    public int TurnId = 0;
    public int MoveSteps = 0;
    public int Score;
    public UILabel lbScore;
    public UILabel rankLabel;
    [Range(10, 40)] public float speed = 20.0f;
    public bool Paused = true;
    public int captured_opponent = 0;
    public int captured_mine = 0;
    private float bot_thinkTime = 0.05f;
    int x = 0;
    public bool isCaptureToken = false;
    private bool m_bClickedpawn = false;
    public GameObject arrowPath;
    public int timeChance;
    public GameObject TurnMark;
    public Transform Pawns;
    public List<LudoPawnController_LudoWar> PawnsMoved = new List<LudoPawnController_LudoWar>();

    public int remainTime;
    public DateTime pausedTime;
    public TimeSpan ts;

    void Awake()
    {
        // For Testing.
        if (TestManager.Instance.isTestingTimer)
            speed = 0.5f;

        bot_thinkTime = 0.95f;
        RoundController = GameObject.Find("LudoRoundController").GetComponent<LudoRoundController>();
        UserProfilePanel = GameObject.Find("UI Root/Camera/UserProfilePanel").gameObject;
        Chat = transform.Find("Chat");
        Timer = transform.Find("Timer").GetChild(0).GetComponent<UISprite>();
        Timer.enabled = false;
        if (Timer.GetComponent<AudioSource>() != null) Timer.GetComponent<AudioSource>().Stop();
        NickNameLabel.modifier = UILabel.Modifier.ToUppercase;

        if (GameManager.Instance._Wifi == WIFI.jackpot)
        {
            for (int i = 0; i < Pawns.childCount; i++)
            {
                // PawnsStatic.Add(Pawns.GetChild(i).gameObject); 
            }
        }
        else
        {
            for (int i = 0; i < Pawns.childCount; i++)
            {
                PawnsMoved.Add(Pawns.GetChild(i).GetComponent<LudoPawnController_LudoWar>());
            }
        }

        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom ||
            GameManager.Instance._Wifi == WIFI.jackpot)
        {
            if (AutoModeToggle != null)
                AutoModeToggle.gameObject.SetActive(false);
        }
    }

    private float fillamount;

    public void PausedTime()
    {
        fillamount = Timer.fillAmount;
        pausedTime = DateTime.Now;
        remainTime = GameManager.Instance.Timer;
    }

    public void ResumedTime()
    {
        Debug.Log("Resumed time called");
        DateTime now = DateTime.Now;
        ts = now - pausedTime;
        Debug.Log("ts = " + ts);
        //int temp = int.Parse(ts.ToString());
        time = time + (float)ts.TotalSeconds;
        Debug.Log("GameManager.Instance.Timer : " + GameManager.Instance.Timer);
        GameManager.Instance.Timer = GameManager.Instance.Timer - (int)ts.TotalSeconds;
        Debug.Log("GameManager.Instance.Timer : " + GameManager.Instance.Timer);
        if ((int)ts.TotalSeconds >= remainTime)
        {
            // GameManager.Instance.Timer = GameManager.Instance.Timer - (int)ts.TotalSeconds;
            // Debug.Log("GameManager.Instance.Timer : " + GameManager.Instance.Timer);
        }
        else
        {
            int re = (int)ts.TotalSeconds;
            Timer.fillAmount = Timer.fillAmount - (re / speed);
        }
    }

    private void OnEnable()
    {
        Pawns.gameObject.SetActive(true);
    }


    private void Start()
    {
        if (GameManager.Instance.isQuickLudoMode == false && GameManager.Instance.isOfflineMode == false)
        {
            MovePawnsTo();
        }


        if (GameManager.Instance._Wifi != WIFI.jackpot)
            //  MovePawnsTo();//Pawns will start from outside 

            Invoke("OP", 1.0f);
        StartCoroutine(UpdateCoroutine());

        GameManager.Instance.timercheck = false;

    }

    void OP()
    {
        if (isAUTO)
        {
            DiceController.isBotDice = true;
            for (int i = 0; i < PawnsMoved.Count; i++)
            {
                PawnsMoved[i].GetComponent<LudoPawnController_LudoWar>().isBot = true;
            }
        }
        else
        {
            DiceController.isBotDice = false;
        }
    }

    private void MovePawnsTo()
    {
        for (int i = 0; i < PawnsMoved.Count; i++)
        {
            PawnsMoved[i].GetComponent<LudoPawnController_LudoWar>().InitStartMove();
        }
    }

    public void Initialize()
    {
        Timer.fillAmount = 1.0f;
        time = 0;
        Timer.enabled = false;
        DiceController.isTurn = false;
        Timer.GetComponent<AudioSource>().Stop();
        TurnMark.GetComponent<UISprite>().alpha = 1.0f;
        TurnMark.GetComponent<TweenAlpha>().enabled = false;
        Paused = true;
        OnDisable_PawnHighlight();
    }

    public GameObject backmode;

    public void ShowOut()
    {
        isIgnored = true;
        print("rfwet asas   " + isIgnored);
        //backmode.SetActive(true);
    }

    public void HidenOut()
    {
        isIgnored = false;
        print(" asas   " + isIgnored);
        backmode.SetActive(false);
    }

    public void TurnOn()
    {
        // print("TurnId" + TurnId);
        BotIntel.Instance.GetSteps();
        if (TurnId == 0)
            GameManager.Instance.Vibrating();

        // print(GameManager.Instance.Online_Bot_Mode);
        DiceController.isRolling = false;
        Timer.enabled = true;
        Timer.fillAmount = 1.0f;
        time = 0;
        DiceController.isTurn = true;
        MoveSteps = 0;
        TurnMark.GetComponent<TweenAlpha>().from = 1.0f;
        TurnMark.GetComponent<TweenAlpha>().to = 0.5f;
        TurnMark.GetComponent<TweenAlpha>().duration = 0.3f;
        TurnMark.GetComponent<TweenAlpha>().enabled = true;

        Paused = false;
        Invoke("initChecked", 0.1f);
        DiceController.isRolled = false;
        DiceController.OnEnable_DiceInit();
        GameManager.Instance.Pawnmoved = false;
        GameManager.Instance.isDiceRolled = false;
    }

    public void TurnOnForBot()
    {
        if (TurnId == 0)
            GameManager.Instance.Vibrating();

        DiceController.isRolling = false;
        Timer.enabled = true;
        Timer.fillAmount = 1.0f;
        time = 0;
        DiceController.isTurn = true;
        MoveSteps = 0;
        Paused = false;
        Invoke("initChecked", 0.1f);
        DiceController.isRolled = false;
        DiceController.OnEnable_DiceInit();
        GameManager.Instance.Pawnmoved = false;
    }

    void initChecked()
    {
        isChecked = false;
    }

    public void TurnOff()
    {
        Initialize();
        DiceController.OnDisable_DiceInit();
    }

    public void Dice_Init()
    {
        DiceController.DiceValue_Disable();
        DiceController.isRolling = false;
        MoveSteps = 0;
    }

    float time = 0;

    IEnumerator UpdateCoroutine()
    {
        yield return new WaitForSeconds(1.3f);
        Debug.Log("Update coroutine  started");
        time = 0;
        while (true)
        {
            bot_thinkTime = 3f;
            limitTime = isAUTO ? bot_thinkTime : 0.0f;

            //    print(limitTime);
            if (!Paused)
            {
                UpdateClock();
            }

            yield return null;
        }
    }

    private void UpdateClock()
    {
        if (GameManager.Instance.isSkipping)
        {
            GameManager.Instance.isSkipping = false;
            GameManager.Instance.Timer = 0;
            GameManager.Instance.timercheck = false;
            //TurnOff();
            Debug.Log("Timer Log 5");
            // RoundController.Initialize_Dices();
            return;
        }

        Timer.fillAmount -= 1 / speed * Time.deltaTime;
        time += Time.deltaTime;
        float value = speed - time;
        GameManager.Instance.Timer = (int)value;

        if (!isChecked)
        {
            if (Timer.fillAmount > 0 && Timer.fillAmount < 0.5f)
            {
                if (x == 0)
                {
                    if (Timer.GetComponent<AudioSource>() != null)
                    {
                        if (GameManager.Instance.settingData.sound == true)
                            Timer.GetComponent<AudioSource>().Play();
                    }
                    x++;
                }
            }
            else
            {
                x = 0;
                Timer.GetComponent<AudioSource>().Stop();
            }

            if (Timer.fillAmount <= limitTime)
            {
                if (Timer.enabled)
                {
                    if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance.isQuickLudoMode || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
                    {
                            if (GameManager.Instance.timercheck == false)
                            {
                                DiceController.Dice_Roll();
                                timeChance++;
                                TimerCheck();
                                 // RoundController.Initialize_Dices("Log 13");
                                GameManager.Instance.timercheck = true;
                            }
                         
                    }
                    else if (GameManager.Instance._Wifi == WIFI.offline) //localmultiplayer
                    {
                        if (TurnId == 0)
                        {
                            if (GameManager.Instance.timercheck == false)
                            {
                                timeChance++;
                                TimerCheck();
                                RoundController.Initialize_Dices("Log 3");
                                GameManager.Instance.timercheck = true;

                                //if (DiceController.isRolled)
                                //    RoundController.OnNext_Turn();
                            }


                            //DiceController.Dice_Roll();
                        }
                        else
                        {
                            if (GameManager.Instance.timercheck == false)
                            {
                                timeChance++;
                                TimerCheck();
                                RoundController.Initialize_Dices("Log 4");
                                GameManager.Instance.timercheck = true;
                            }
                        }
                    }

                    if (GameManager.Instance.Online_Bot_Mode && TurnId != 0)
                    {
                        // if (GameManager.Instance.timercheck == false)
                        // {
                        //     timeChance++;
                        //     TimerCheck();
                        //     print("TimeChance : >>>>>  " + timeChance);
                        //     RoundController.Initialize_Dices();
                        //     GameManager.Instance.timercheck = true;
                        //
                        // }
                        // Debug.Log("Bot chance");
                        DiceController.Dice_Roll();

                    }

                    if (GameManager.Instance.Online_Bot_Mode && TurnId == 0)
                    {
                        if (GameManager.Instance.timercheck == false)
                        {
                            Debug.Log("Auto Turn from Player.");

                            DiceController.Dice_Roll();
                            timeChance++;
                            // RoundController.Initialize_Dices();
                            GameManager.Instance.timercheck = true;

                            Invoke(nameof(TimerCheck), 0.5f);
                        }
                    }
                }

                if (!DiceController.isRolled) return;
                if (isIgnored)
                {
                    isChecked = true;
                    CheckDice();
                }

                if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
                {
                    if (TurnId == 0)
                    {
                        isChecked = true;
                        CheckDice();
                    }
                }
                else
                {
                    isChecked = true;
                    CheckDice();
                }
            }
        }
    }

    public void TimerCheck1()
    {
        Debug.Log("wrong timercheck function called");
        switch (timeChance)
        {
            case 1:
                this.transform.Find("ChancePanel").Find("panel").Find("1").GetChild(0).gameObject.SetActive(true);
                break;
            case 2:
                this.transform.Find("ChancePanel").Find("panel").Find("2").GetChild(0).gameObject.SetActive(true);
                break;
            case 3:
                this.transform.Find("ChancePanel").Find("panel").Find("3").GetChild(0).gameObject.SetActive(true);
                break;
        }
    }

    public void TimerCheck()
    {
        switch (timeChance)
        {
            case 1:
                this.transform.Find("ChancePanel").Find("panel").Find("1").GetChild(0).gameObject.SetActive(true);
                break;
            case 2:
                this.transform.Find("ChancePanel").Find("panel").Find("2").GetChild(0).gameObject.SetActive(true);
                break;
            case 3:
                this.transform.Find("ChancePanel").Find("panel").Find("3").GetChild(0).gameObject.SetActive(true);
                Debug.Log("Game left?");
                break;
        }
        StartCoroutine(TimeChanceMessage());
    }

    public IEnumerator TimeChanceMessage()
    {
        if (timeChance == 3 && GameManager.Instance.UserName == NickNameLabel.text)
        {
            GameManager.Instance.giveUp = true;
            
            // print("Leaving the game.");
            RoundController.LeaveGame();
            RoundController.Leave();
            // //UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");            
            //
            if (GameManager.Instance._Wifi == WIFI.offline)
            {
                StartCoroutine(RoundController.GoMenu());
            }
            //RoundController.playTime = 2;
        }
        
        this.transform.Find("ChancePanel").gameObject.SetActive(true);
        yield return new WaitForSeconds(2.0f);
        this.transform.Find("ChancePanel").gameObject.SetActive(false);
        GameManager.Instance.timercheck = false;
        Debug.Log("TimeChanceMessage Coroutine started");
    }

    public void Click_ChanceBtn()
    {
        this.transform.Find("ChancePanel").gameObject.SetActive(true);
    }

    public void Click_CloseChanceBtn()
    {
        this.transform.Find("ChancePanel").gameObject.SetActive(false);
    }

    public void CheckDice()
    {
       // BotIntel.Instance.StopRandomMove();
        StartCoroutine(CheckBoard());
    }

    IEnumerator CheckBoard()
    {
        print("Check Board.");
        yield return new WaitForSeconds(0.25f);

        if (DiceController.value == 6)
        {
            print("Loggggg 1");
                    var intel = PawnsMoved.Count(pawn => pawn.IntelBotmove) > 0;

                    var pawnsToMove = PawnsMoved
                        .Where(pawn => pawn.IsMovePossible() && pawn.isOnBoard).ToList();
                    var pawnToStartMove = PawnsMoved
                        .FirstOrDefault(pawn => pawn.isOnBoard == false && pawn.IsFinished == false);

                    var pawnToMove = pawnsToMove
                        .FirstOrDefault(pawn => (pawn.isBot && pawn.IntelBotmove) || intel == false);

                   

                    if (pawnToMove != null)
                    {
                        print("Loggggg 2");

                        if (isIgnored)
                        {
                            pawnToMove.GetCurrentPathController().OnlineClick(pawnToMove);
                            print("Loggggg 3");

                        }
                        else
                        {
                            print("Loggggg 4");

                            pawnToMove.GetCurrentPathController().OnClick();
                        }
                        // pawnToMove.GetCurrentPathController().OnClick();
                    }
                    else
                    {
                        print("Loggggg 5");
                        if (pawnsToMove.Count > 0)
                        {
                            print("Loggggg 9");
                            pawnsToMove[0].GetCurrentPathController().OnClick();
                        }
                        else
                        {
                            if (pawnToStartMove != null)
                            {
                                pawnToStartMove.StartMove();
                            }
                            else
                            {
                                RoundController.Initialize_Dices("Log 8");
                            }
                        }
                    }
        }
        else if (DiceController.value < 6)
        {
                var intelMove = PawnsMoved.Count(pawn=>pawn.IntelBotmove) > 0;

                var pawnsToMove = PawnsMoved
                    .Where(pawn => pawn.IsMovePossible() && pawn.isOnBoard).ToList();
                var pawnToMove = pawnsToMove
                    .FirstOrDefault(pawn=>(pawn.isBot && pawn.IntelBotmove) || intelMove == false);

                if (pawnToMove != null)
                {
                    if (isIgnored)
                    {
                        pawnToMove.GetCurrentPathController().OnlineClick(pawnToMove);
                    }
                    else
                    {
                        pawnToMove.GetCurrentPathController().OnClick();
                    }
                }
                else
                {
                    if (pawnsToMove.Count > 0)
                    {
                        // pawnsToMove[0].GetCurrentPathController().OnClick();
                    }
                    else
                    {
                        if (RoundController.TurnId != 0)
                        {
                            RoundController.Invoke(nameof(RoundController.Initialize_Dices),0.5f);
                        }
                    }
                }
        }
    }

    public void CheckMove()
    {
        StartCoroutine(CheckingMove());
    }

    private int GetOnBoardPawnCount()
    {
        var pawnCurrentPathList = new List<int>();
        if (pawnCurrentPathList == null) throw new ArgumentNullException(nameof(pawnCurrentPathList));
        var finalCount = 0;

        foreach (var pawn in PawnsMoved)
        {
            if (DiceController.value == 6)
            {
                if (pawn.currentPath == -1 || pawn.isOnBoard == false)
                {
                    pawnCurrentPathList.Add(pawn.currentPath);
                    finalCount++;
                    continue;
                }
            }
            
            if ((pawn.isOnBoard && pawn.IsMovePossible() && pawn.IsFinished == false && pawnCurrentPathList.Contains(pawn.currentPath) == false))
            {
                pawnCurrentPathList.Add(pawn.currentPath);
                finalCount++;
            }
        }

        print($"Final Count is {finalCount}");
        return finalCount;
    }

    IEnumerator CheckingMove()
    {
        print("Checking Move");
        yield return new WaitForSeconds(0.25f);

        if (GetOnBoardPawnCount() == 1)
        {
            var pawnToStartMove = PawnsMoved.FirstOrDefault(pawn => pawn.isOnBoard == false && pawn.IsFinished == false);
            var pawnToMove = PawnsMoved.FirstOrDefault(pawn => pawn.isOnBoard && pawn.IsFinished == false && pawn.IsMovePossible());
            
            if (DiceController.value == 6)
            {
                print("Player Controller Log 1");
                if (pawnToStartMove != null)
                {                
                    print("Player Controller Log 2");
                    pawnToStartMove.StartMove();
                }
                else
                {
                        print("Player Controller Log 3");
                        pawnToMove!.GetCurrentPathController().OnClick();
                }
            }
            else
            {
                print("Player Controller Log 4");
                // Moving Automatically because there's only one pawn on the ground.
                pawnToMove!.GetCurrentPathController().OnClick();
            }
            yield break;
        }

        if (DiceController.value == 6)
        {
            var isPawnAvailable = false;
            
            var pawnToInitialize =
                PawnsMoved.Where(pawn => pawn.IsFinished == false && pawn.IsMovePossible());
            
            var pawnsToMove = PawnsMoved
                .Where(pawn => pawn.IsMovePossible() && pawn.isOnBoard).ToList();
            
            if (pawnsToMove.Count == 0)
            {
                if (PawnsMoved[0].isOnBoard == false)
                {
                    PawnsMoved[0].StartMove();
                    print("All pawns are on the board.");
                    yield break;
                }
            }
            
            foreach (var pawn in pawnToInitialize)
            {
                print("Player Controller Log 4");

                    OnCheck_PawnHighlight(pawn.gameObject);
                    pawn.InitializeAnim();
                    isPawnAvailable = true;
            }

            if (isPawnAvailable == false) 
            {
                print("Player Controller Log 5");

                RoundController.isFinalPath = true;
                RoundController.Initialize_Dices("Log 8");
            }
        }
        else if (DiceController.value < 6)
        {
            var isPawnAvailable = false;

            var pawnToInitialize =
                PawnsMoved.Where(pawn => pawn.isOnBoard && pawn.IsFinished == false && pawn.IsMovePossible()).ToList();

            foreach (var pawn in pawnToInitialize)
            {
                    isPawnAvailable = true;
                    OnCheck_PawnHighlight(pawn.gameObject);
                    pawn.InitializeAnim();
            }

            if (isPawnAvailable == false)
            {
                if (GameManager.Instance._Wifi == WIFI.online )
                {
                    RoundController.Initialize_Dices("Log 9");
                }
                else
                {
                    // To Avoid Double Initialization in Bot Mode.

                    if (GameManager.Instance.Online_Bot_Mode)
                    {
                        if (RoundController.TurnId == 0)
                        {
                            RoundController.Initialize_Dices("Log 10");
                        }
                    }

                    if (GameManager.Instance._Wifi == WIFI.offline)
                    {
                        RoundController.Initialize_Dices("Log 10");
                    }
                }
            }
            
        }
}

    public bool isCheckInit()
    {
        bool isChecked = false;

        if (DiceController.isRolled == false && GameManager.Instance.timercheck == false && GameManager.Instance.EndGame == false)
            return false;

        if (DiceController.isRolled == false && DiceController.isTurn == true)
            isChecked = true;
        return isChecked;
    }
    void OnCheck_PawnHighlight(GameObject obj)
    {
        if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
        {
            if (RoundController.TurnId != TurnId)
                return;
        }
        
        obj.transform.GetChild(0).gameObject.SetActive(true);
    }
    IEnumerator StartPawnActiveAnim(GameObject obj)
    {
        while (true)
        {
            obj.GetComponent<TweenScale>().from = new Vector3(1.2f, 1.2f, 1.0f);
            obj.GetComponent<TweenScale>().to = new Vector3(1.5f, 1.5f, 1.0f);
            obj.GetComponent<TweenScale>().duration = 0.1f;
            obj.GetComponent<TweenScale>().ResetToBeginning();
            obj.GetComponent<TweenScale>().PlayForward();
            yield return new WaitForSeconds(0.1f);
            obj.GetComponent<TweenScale>().from = new Vector3(1.5f, 1.5f, 1.0f);
            obj.GetComponent<TweenScale>().to = new Vector3(1.2f, 1.2f, 1.0f); 
            obj.GetComponent<TweenScale>().ResetToBeginning();
            obj.GetComponent<TweenScale>().PlayForward();            
            yield return new WaitForSeconds(0.1f);

            if (m_bClickedpawn)
                break;
        }
    }

    public void OnDisable_PawnHighlight()
    {
        m_bClickedpawn = true;
        for (int i = 0; i < Pawns.childCount; i++)
        {
            disablePawn(Pawns.GetChild(i).gameObject);
            Pawns.GetChild(i).GetComponent<LudoPawnController_LudoWar>().StopAnim();
            Pawns.GetChild(i).GetComponent<LudoPawnController_LudoWar>().pawnAnim.Stop();
            Pawns.GetChild(i).GetComponent<Transform>().localScale = new Vector3(1.3f, 1.11f, 1.11f) ;
        }        
    }
    void disablePawn(GameObject obj)
    {
        obj.transform.GetChild(0).gameObject.SetActive(false);
    }
    public void ControlPawnsArray(GameObject obj)
    {
        if(PawnsMoved.Contains(obj.GetComponent<LudoPawnController_LudoWar>()) == false)
            PawnsMoved.Add(obj.GetComponent<LudoPawnController_LudoWar>());
    }

    public void OnValueChange_AutoToggle()
    {
        isAUTO = AutoModeToggle.value;
        RoundController.ChangeAutoStatus(isAUTO);
    }
    
    public void Stopplay()
    {
        Paused = true;
        buffAuto = isAUTO;
        if (isAUTO)
        {
            isAUTO = false;
        }
        Initialize();
    }
    public void ResumePlay()
    {
        Paused = false;
        isAUTO = buffAuto;
    }
    public void OnClick_UserDetail()
    {
        //if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance.Online_Bot_Mode)
        //{
        //    for (int i = 0; i < RoundController.UserDetails.Count; i++)
        //    {
        //        if (RoundController.UserDetails[i].username == NickNameLabel.text)
        //        {
        //            if (RoundController.UserDetails[i].userid == "")
        //            {
        //                string randomnum1 = "" + Random.Range(100000, 1000000);
        //                string randomnum2 = "" + Random.Range(100000, 1000000);
        //                string randomnum = randomnum1 + randomnum2;
        //                RoundController.UserDetails[i].userid = randomnum;
        //                RoundController.UserDetails[i].points = Random.Range(5000, 20000);
        //                RoundController.UserDetails[i].level = Random.Range(3, 10);
        //                RoundController.UserDetails[i].online_multiplayer.played = Random.Range(50, 200);
        //                RoundController.UserDetails[i].online_multiplayer.won = Random.Range(25, 100);
        //                RoundController.UserDetails[i].friend_multiplayer.played = Random.Range(50, 200);
        //                RoundController.UserDetails[i].friend_multiplayer.won = Random.Range(25, 100);
        //                RoundController.UserDetails[i].tokens_captured.mine = Random.Range(30, 100);
        //                RoundController.UserDetails[i].tokens_captured.opponents = Random.Range(30, 100);
        //                RoundController.UserDetails[i].won_streaks.current = 250;
        //                RoundController.UserDetails[i].won_streaks.best = 1000;
        //            }
        //            UserProfilePanel.SetActive(true);
        //            UserProfilePanel.GetComponent<UserProfiler>().SetUI(RoundController.UserDetails[i], Photo.mainTexture);
        //            break;
        //        }
        //    }
        //}
    }
}
