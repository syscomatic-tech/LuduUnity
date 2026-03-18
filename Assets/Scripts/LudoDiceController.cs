using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LudoDiceController : MonoBehaviour
{
    public GameObject diceInit;
    private GameObject diceRoll;
    private GameObject diceValue;
    private LudoRoundController RoundController;
    public bool isTurn = false;
    public bool isRolled = false;
    public int value = 1;
    public List<int> diceHistory = new List<int>();

    public bool isBotDice;

    public bool isMyDice;
    void Awake()
    {
        diceRoll = transform.Find("diceRoll").gameObject;
        diceValue = transform.Find("diceValue").gameObject;
        RoundController = GameObject.Find("LudoRoundController").GetComponent<LudoRoundController>();
        OnDisable_DiceInit();
        Dice_Init();
        diceInit.GetComponent<UIEventTrigger>().onClick.Add(new EventDelegate(Dice_Roll));
    }
    private void Update()
    {
        if (GameManager.Instance._GamePlayType == GamePlayType.five || GameManager.Instance._GamePlayType == GamePlayType.six)
        {
            if (GameObject.Find("UI Root/Camera").GetComponent<GameUIController>().isOpenAnyPanel)
                diceRoll.GetComponent<SpriteRenderer>().enabled = false;
            else
                diceRoll.GetComponent<SpriteRenderer>().enabled = true;
        }
        if(isTurn && !isRolled)
        {
            if (diceRoll.activeSelf)
                return;
        }
    }
    public bool isRolling;
    public void Dice_Roll() 
    {
        if (isRolling)
            return;
        
        if(RoundController.isFromBackGround)
            return;
        
        isRolling = true;
        
        if (isBotDice && !isRolled)
        {
            CancelInvoke("Rool");
            Invoke("Rool", UnityEngine.Random.Range(0.7f, 3.0f));
        }
        else
        {
            Rool();
        }
      
    }
    void Rool()
    {
        if (isTurn && !isRolled)
        {
            if (diceRoll.activeSelf)
                return ;
            diceInit.SetActive(false);
            diceRoll.SetActive(true);
            if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
            {
                if (RoundController.TurnId == 0)
                    RoundController.Roll_Event();
            }
        }
    }
    private bool _isBotInitalized;
    public void Dice_RandomValue()
    {
        if (GameManager.Instance._Wifi != WIFI.jackpot && GameManager.Instance._Wifi != WIFI.online)
        {
            aagain:

            if (!isBotDice && GameManager.Instance._Wifi == WIFI.vsComputer)
            {
                value = Random.Range(1, 7);
                if(TestManager.Instance.isTestingDiceController)
                     value = TestManager.Instance.customDiceValue;
            }

            if (GameManager.Instance._Wifi == WIFI.offline)
            {
                value = Random.Range(1, 7);
                if(TestManager.Instance.isTestingDiceController)
                    value = TestManager.Instance.customDiceValue;
            }
            if (isMyDice &&  GameManager.Instance._Wifi == WIFI.vsComputer)
            {
                if (value == GameManager.Instance.NotAllowedsteps3 || value == GameManager.Instance.NotAllowedsteps4 || value == GameManager.Instance.NotAllowedsteps2)
                {
                    goto aagain;
                }
            }
            //===========
            if (isBotDice)
            {
                print("Roll Bot .....");
                if (GameManager.Instance.BotMoves1 == 100 || GameManager.Instance.BotMoves1 == 0)
                {
                    value = Random.Range(1, 7);
                    if(TestManager.Instance.isTestingDiceController)
                        value = TestManager.Instance.customDiceValue;
                }
                else
                {

                    value = GameManager.Instance.BotMoves1;
                    bool c1 = false, c2 = false;
                    if (GameManager.Instance.BotMoves1 != 100 && GameManager.Instance.BotMoves2 != 100)
                    {
                        GameManager.Instance.BotMoves1 = GameManager.Instance.BotMoves2;
                        GameManager.Instance.BotMoves2 = 100;
                        c1 = true;
                    }
                    else if (c1 != true && GameManager.Instance.BotMoves1 != 100 && GameManager.Instance.BotMoves3 != 100)
                    {
                        GameManager.Instance.BotMoves1 = GameManager.Instance.BotMoves3;
                        GameManager.Instance.BotMoves3 = 100;
                        c2 = true;
                    }
                    else if (!c1 && !c2)
                    {
                        GameManager.Instance.BotMoves1 = 100;
                        GameManager.Instance.BotMoves2 = 100;
                        GameManager.Instance.BotMoves3 = 100;
                    }
                    // diceHistory.Add(value);
                    // if (diceHistory.Count == 2)
                    // {
                    //     if (value == 6 )
                    //     {
                    //         bool isDoubleSix = false;
                    //         for (int i = 0; i < diceHistory.Count; i++)
                    //         {
                    //             if (diceHistory[i] == 6)
                    //                 isDoubleSix = true;
                    //             else
                    //             {
                    //                 isDoubleSix = false;
                    //                 break;
                    //             }
                    //         }
                    //         if (isDoubleSix)
                    //         {
                    //             value = Random.Range(1, 5);
                    //         }
                    //     }
                    //     diceHistory.Clear();
                    // }

                }
                if (value == 6)
                {
                    Debug.Log("DiceHistory count = " + diceHistory.Count);
                    int falseCount = 0;
                    var gmobj = transform.parent.GetComponent<LudoPlayerController>().PawnsMoved;
                    Debug.Log("Bot pawn out");
                    for (var i = 0; i < gmobj.Count; i++)
                    {
                        if (gmobj[i].GetComponent<LudoPawnController_LudoWar>().isOnBoard == false)
                        {
                            falseCount++;
                            Debug.Log("falseCount = " + falseCount);
                        }

                        if (falseCount != 1) 
                            continue;
                        GameManager.Instance.isBotIntialized = true;
                        gmobj[i].GetComponent<LudoPawnController_LudoWar>().InitStartMove();
                        this.transform.parent.GetComponent<LudoPlayerController>().Initialize();

                        // this.transform.parent.GetComponent<LudoPlayerController>().TurnOn();
                        this.transform.parent.GetComponent<LudoPlayerController>().TurnOnForBot();
                        _isBotInitalized = true;
                        falseCount--;
                        diceValue.GetComponent<UISprite>().spriteName = string.Format("Dice{0}", value);
                        diceValue.SetActive(true);
                        value = 0;
                        RoundController.PlayerControllers[RoundController.TurnId].CheckDice();
                        // RoundController.PlayerControllers[RoundController.TurnId].CheckMove();
                        // RoundController.PlayerControllers[RoundController.TurnId].Dice_Init();
                        return;
                    }
                }

            }
            //=========================
            // diceHistory.Add(value);
            //
            // if (diceHistory.Count == 3)
            // {
            //     if (diceHistory[2] == 6)
            //     {
            //         if (value == 6)
            //         {
            //             // Skipping the chance because 3 times six appeared.
            //             RoundController.Initialize_Dices();
            //         }
            //     }
            //     diceHistory.Clear();
            // }
            
            diceHistory.Add(value);
            if (diceHistory.Count == 2)
            {
                if (value == 6)
                {
                    bool isDoubleSix = false;
                    for (int i = 0; i < diceHistory.Count; i++)
                    {
                        if (diceHistory[i] == 6)
                            isDoubleSix = true;
                        else
                        {
                            isDoubleSix = false;
                            break;
                        }
                    }
                    if (isDoubleSix)
                    {
                        value = Random.Range(1, 5);
                        Debug.Log("skipped");
                        //RoundController.Initialize_Dices();
                    }
                }
                diceHistory.Clear();
            }

            
            if (TestManager.Instance.isTestingDiceController)
                value = TestManager.Instance.customDiceValue;
            
            RoundController.MoveSteps = value;
            RoundController.PlayerControllers[RoundController.TurnId].MoveSteps = value;
        }
        
        StartCoroutine(CheckSkip());
        diceValue.GetComponent<UISprite>().spriteName = string.Format("Dice{0}", value);
        diceValue.SetActive(true);
        isRolled = true;
        RoundController.PlayerControllers[RoundController.TurnId].CheckMove();
    }

    public void Dice_Init()
    {
        diceInit.SetActive(true); 
        diceRoll.SetActive(false);
        diceValue.GetComponent<UISprite>().alpha = 1.0f;
        diceValue.SetActive(false);
        isRolled = false;
    }

    private IEnumerator CheckSkip()
    {
        yield return new WaitForSeconds(0.5f);
        int falseCount = 0;
        for (int i = 0; i < this.transform.parent.GetComponent<LudoPlayerController>().PawnsMoved.Count; i++)
        {
            if (this.transform.parent.GetComponent<LudoPlayerController>().PawnsMoved[i].isOnBoard == false)
            {
                falseCount++;
            }
            // Debug.Log("isRolled bool = " + this.transform.parent.name + " --"+ this.isRolled);
            // Debug.Log("Falsecount = " + falseCount);
            // if (isBotDice)
            // {
            //     if (falseCount == 4 && value != 6 && this.isRolling)//&& isRolled == true)
            //     {
            //         falseCount--;
            //         GameManager.Instance.isSkipping = true;
            //     
            //         // RoundController.ResetDice();
            //     }
            // }
            // else
            // {
                if (falseCount == this.transform.parent.GetComponent<LudoPlayerController>().PawnsMoved.Count && isRolled)
                {
                    falseCount--;
                    GameManager.Instance.isSkipping = true;
                
                    // RoundController.ResetDice();
                }    
        }
    }
    public void DiceValue_Disable()
    {
        diceInit.SetActive(false); 
        diceRoll.SetActive(false);
        diceValue.SetActive(true);
        diceValue.GetComponent<UISprite>().alpha = 0.5f;
        isRolled = false;
    }
    
    public void NoneActive_DiceInit_Click()
    {
        diceInit.GetComponent<BoxCollider>().enabled = false;
    }
    public void Active_DiceInit_Click()
    {
        diceInit.GetComponent<BoxCollider>().enabled = true;
    }
    public void OnDisable_DiceInit()
    {
        diceInit.GetComponent<UISprite>().alpha = 0.5f;
    }
    public void OnEnable_DiceInit()
    {
        diceInit.GetComponent<UISprite>().alpha = 1.0f;
        Dice_Init();
    }

}
