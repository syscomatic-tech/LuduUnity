using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LudoPathController : MonoBehaviour
{
    public List<LudoPawnController_LudoWar> Pawns = new List<LudoPawnController_LudoWar>();
    public int PawnDepth = 2;
    public bool IsStarPos;
    public LudoRoundController RoundController;
    List<float[]> deltaWidth = new List<float[]>();
    float[] reducePawnDeltaX2 = new float[2] {-10, 10};
    float[] reducePawnDeltaX3 = new float[3] { -10, 0, 10 };
    float[] reducePawnDeltaX4 = new float[4] { -10, -3.5f, 3.5f, 10 };
    float[] reducePawnDeltaX5 = new float[5] { -10, -5, 0, 5, 10 };
    float[] reducePawnDeltaX6 = new float[6] { -12, -7.5f, -2.5f, 2.5f, 7.5f, 12 };
    float[] reducePawnDeltaX7 = new float[7] { -12, -8.5f, -4, 0, 4, 8.5f, 12 };
   
    public bool isArrowStartPos = false;

    public int arrowSteps = 1;
    public int arrowID = 10;

    private Collider collider;

    private void Awake()
    {
        collider = GetComponent<Collider>();
    }

    void Start()
    {
        RoundController = GameObject.Find("LudoRoundController").GetComponent<LudoRoundController>();
        deltaWidth.Add(reducePawnDeltaX2);
        deltaWidth.Add(reducePawnDeltaX3);
        deltaWidth.Add(reducePawnDeltaX4);
        deltaWidth.Add(reducePawnDeltaX5);
        deltaWidth.Add(reducePawnDeltaX6);
        deltaWidth.Add(reducePawnDeltaX7);
    }

    private void Update()
    {
        if (GameManager.Instance.Online_Bot_Mode)
        {
            collider.enabled = RoundController.TurnId == 0;
        }
    }

    private const float AdditionalKillDelayMultiplier = 0.022f;
    private const float NormalDelayMultiplier = 0.4f;

    public void OnClick()
    {
        if(GameManager.Instance.isDiceRolled == false)
            return;
        
        // if (GameManager.Instance.isPawnMoved)
        //     return;
        
        if(RoundController.isFromBackGround)
            return;
        
        if (Pawns.Count == 0)
            return;
        
        if(RoundController.MoveSteps == 0)
            return;
        
        if(Pawns.Count(x=>x.isMinePawn) == 0 && GameManager.Instance.Online_Bot_Mode == false && GameManager.Instance._Wifi == WIFI.online)
            return;
        
        var pawn = Pawns.FirstOrDefault(pawn => RoundController.PlayerControllers[pawn.turnId].Paused == false);

        if (pawn != null)
        {
                var playerController = RoundController.PlayerControllers[RoundController.TurnId];
                print("Log Click Offline.");
                var pawnMainIndex = playerController.PawnsMoved.FindIndex(x=>x==pawn);
                GameManager.Instance.isPawnMoved = true;
               
                RoundController.Move_Token_Event(pawnMainIndex);
                
                pawn.Move();
                CheckPawns();
                
                RoundController.PlayerControllers[pawn.turnId].Score += RoundController.MoveSteps;                            
                RoundController.PlayerControllers[pawn.turnId].lbScore.text = "" + RoundController.PlayerControllers[pawn.turnId].Score;
        }
        
        Pawns.Remove(pawn);
        
        if (Pawns.Count == 1)
        {
            var pawnToTest = Pawns[0];
            pawnToTest.transform.localScale = pawnToTest.tokenScale;
            pawnToTest.transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0);
            pawnToTest.GetComponent<UISprite>().depth = PawnDepth;
        }
    }

    
    public  void OnlineClick(LudoPawnController_LudoWar pawnToMove)
    {
        print("Request for Online Click.");
        
        var pawn = Pawns.FirstOrDefault(pawn => pawn == pawnToMove);
        if (pawn != null)
        {
             if (pawn.turnId == RoundController.TurnId && pawn == pawnToMove)
             {
                 print("Log Click Online.");
                
                 GameManager.Instance.isPawnMoved = true;
                 pawn.Move();
                 CheckPawns();
                
                 RoundController.PlayerControllers[pawn.turnId].Score += RoundController.MoveSteps;
                 RoundController.PlayerControllers[pawn.turnId].lbScore.text = "" + RoundController.PlayerControllers[pawn.turnId].Score;
             }
        }

        Pawns.Remove(pawn);
        
        if (Pawns.Count == 1)
        {
            var pawnToTest = Pawns[0];
            pawnToTest.transform.localScale = pawnToTest.tokenScale;
            pawnToTest.transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0);
            pawnToTest.GetComponent<UISprite>().depth = PawnDepth;
        }
    }
    public void CheckPawns()
    {
        StartCoroutine("Check_Pawns");
    }
    IEnumerator Check_Pawns()
    {
        yield return new WaitForSeconds(0.2f);
        if (Pawns.Count > 1)
        {
            int index = Pawns.Count - 2;
            for (int i = 0; i < Pawns.Count; i++)
            {
                Pawns[i].transform.localScale = new Vector3(1.3f, 1.11f, 1.11f);
                Pawns[i].transform.localPosition = new Vector3(transform.localPosition.x + deltaWidth[index][i], transform.localPosition.y, 0);
            }
        }
        else if (Pawns.Count == 1)
        {
            Pawns[0].transform.localScale = Pawns[0].GetComponent<LudoPawnController_LudoWar>().tokenScale;
            Pawns[0].transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0);
            Pawns[0].GetComponent<UISprite>().depth = PawnDepth;
        }
    }
    public void OnFinalPath()
    {
        var check = 1;
        Debug.Log("check point add" + Pawns.Count);
        foreach (var pawnController in Pawns)
        {
            if (check == 1)
            {
                RoundController.CheckForWin();
                RoundController.PlayerControllers[pawnController.turnId].Score += 50;
                check = 2;
            }
            RoundController.PlayerControllers[pawnController.turnId].lbScore.text = RoundController.PlayerControllers[pawnController.turnId].Score.ToString();
        }

        foreach (var pawnController in RoundController.PlayerControllers)
        {
            pawnController.OnDisable_PawnHighlight();
        }
    }
}
