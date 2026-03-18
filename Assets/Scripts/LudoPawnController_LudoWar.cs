using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
public class LudoPawnController_LudoWar : MonoBehaviour
{
    public int moveSteps = 1;
    public List<Transform> real_paths = new List<Transform>(); 
    public Transform[] paths; 
    public List<Transform> goal_paths = new List<Transform>(); 
    public Transform path_quick;
    public int currentPath = 0;

    public bool IsFinished =>  currentPath >= 56;
    public int turnId = 0;
    public bool isMinePawn;
    public GameObject particle_arrive;
    public GameObject particle_capture;
    public GameObject particle_caputre_instance;
    [Space(10.0f)]
    public LudoRoundController RoundController;
    public Vector3 initPosition;
    float tweenScaleDuration = 0.1f;
    float tweenInitiialize = 0.2f;
    public bool IntelBotmove = false;
    public bool isBot = false;
    float tweenPositionDuration = 0.2f;
    public bool is6p = true;
    public Vector3 tokenScale = new Vector3(1.3f, 1.11f, 1.11f);
    public Vector3 tokenScale_init = new Vector3(1.2f, 1.0f, 1.0f);
    [Header("Arrow")]
    public Transform myArrowPath;
    public Animation pawnAnim;
    public GameObject[] MyPawns;
    public bool isOnBoard = false;
    public Vector3 homePosition;

    public TweenPosition tweenPosition;
    public TweenScale tweenScale;

    public int GlobalCurrentPosition => isOnBoard?paths[currentPath].GetSiblingIndex():-1;

    private void Awake()
    {
        initPosition = transform.localPosition;
        
        if (GameManager.Instance._Wifi == WIFI.offline)
        {
            GameManager.Instance.isQuickLudoMode = false;
            isMinePawn = true;
        }
        for (int i = paths.Length - 6; i < paths.Length; i++)
        {
            goal_paths.Add(paths[i]);
        }

        pawnAnim = GetComponent<Animation>();
        Init_Paths();

        tweenPosition = GetComponent<TweenPosition>();
        tweenScale = GetComponent<TweenScale>();
    }
    
    private void Init_Paths()
    {
        real_paths.Clear();
        if(GameManager.Instance._GameMode == GameMode.quick)
        {
            for (int i = 0; i < paths.Length - 6; i++)
            {
                real_paths.Add(paths[i]);
            }
        }
        else
        {
            for (int i = 0; i < paths.Length; i++)
            {
                real_paths.Add(paths[i]);
            }
        }
    }
    private void ResetPosition()
    {
        particle_arrive = Resources.Load("particle_arrive") as GameObject;
        particle_capture = Resources.Load("particle_capture") as GameObject;
        particle_caputre_instance = Instantiate(particle_capture, Vector3.zero, Quaternion.identity) as GameObject;
        particle_caputre_instance.transform.parent = transform;
        particle_caputre_instance.transform.localPosition = Vector3.zero;
        RoundController = GameObject.Find("LudoRoundController").GetComponent<LudoRoundController>();
        GetComponent<UIEventTrigger>().onClick.Add(new EventDelegate(StartMove));

        GetComponent<TweenScale>().duration = tweenScaleDuration;
        GetComponent<TweenPosition>().duration = tweenPositionDuration;
        Invoke("Now", 1.2f);
    }
    void Start()
    {
            ResetPosition();
            tokenScale = new Vector3(1.3f, 1.11f, 1.11f);
            tokenScale_init = new Vector3(1.16f, 1.06f, 1.0f);
            transform.localScale = tokenScale;

            RoundController.DelegateGoingBackGround += () =>
            {
                // StopCoroutine(_moveCoroutine);
                // StopCoroutine(_moveCoroutine);
                // DirectMove();
            };
    }

    private void Now()
    {
        if (isBot)
        {
            GetComponent<UIEventTrigger>().onClick.Remove(new EventDelegate(StartMove));

            tweenScale.duration = tweenScaleDuration;
            tweenPosition.duration = tweenPositionDuration;
        }
    }
    public void InitStartMove()
    {
            isOnBoard = true;
            tweenPosition.from = initPosition;
            tweenPosition.to = real_paths[0].localPosition;
            tweenPosition.duration = 0.45f;
            tweenPosition.ResetToBeginning();
            tweenPosition.PlayForward();
            
            this.GetComponent<UISprite>().depth = real_paths[0].GetComponent<LudoPathController>().PawnDepth;
            
            real_paths[0].GetComponent<LudoPathController>().Pawns.Add(this);
            transform.localPosition = real_paths[0].localPosition;
            currentPath = 0;
            if (TestManager.Instance.isTestingPlayerWinning)
            {
                currentPath = TestManager.Instance.startingPointForPlayerWinning;
            }
            real_paths[0].GetComponent<LudoPathController>().CheckPawns();
            
            GetComponent<BoxCollider>().enabled = false;


            if (TestManager.Instance.isTestingPlayerWinning)
            {
                if(isMinePawn)
                 currentPath = TestManager.Instance.startingPointForPlayerWinning;
            }
    }


    
    public void StartMove()
    {
        if (RoundController.TurnId == turnId && RoundController.MoveSteps == 6 && RoundController.startedPawn == false)
        {
            RoundController.startedPawn = true;
            RoundController.SetStartPawn();
            Debug.Log("Move-Start");
            isOnBoard = true;
            if (GameManager.Instance._Wifi == WIFI.online || GameManager.Instance._Wifi == WIFI.privateRoom || GameManager.Instance._Wifi == WIFI.jackpot)
            {
                if (turnId == 0)
                {
                    var pawnsMoved = RoundController.PlayerControllers[turnId].PawnsMoved.ToList();
                    var pawnToMove = pawnsMoved.FirstOrDefault(pawn => pawn == this);

                    if (pawnToMove != null)
                    {
                        var pawnIndex = pawnsMoved.IndexOf(pawnToMove);
                        RoundController.Move_StartToken_Event(pawnIndex);
                    }
                }
                else
                    return;
            }
            
            RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.token_start;
            RoundController.GetComponent<UIPlaySound>().Play();
            GameManager.Instance.Vibrating();
             transform.localScale = tokenScale;
            //RoundController.PlayerControllers[turnId].ControlPawnsArray(gameObject);
            
            tweenPosition.from = initPosition;
            tweenPosition.to = real_paths[0].localPosition;
            tweenPosition.duration = 0.2f;
            tweenPosition.ResetToBeginning();
            tweenPosition.PlayForward();
            
            real_paths[0].GetComponent<LudoPathController>().Pawns.Add(this);
            this.GetComponent<UISprite>().depth = real_paths[0].GetComponent<LudoPathController>().PawnDepth;
            currentPath = 0;
            GetComponent<BoxCollider>().enabled = false;
            real_paths[0].GetComponent<LudoPathController>().CheckPawns();
            RoundController.Initialize_Dices("Log 1");
        }
    }
    public void OnlineStartMove()
    {
        print("Online Move Start");
        if (RoundController.TurnId == turnId) // && RoundController.MoveSteps == 6
        {
            RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.token_start;
            RoundController.GetComponent<UIPlaySound>().Play();
            GameManager.Instance.Vibrating();
             transform.localScale = tokenScale;
            RoundController.PlayerControllers[turnId].ControlPawnsArray(gameObject);
            
            tweenPosition.from = initPosition;
            tweenPosition.to = real_paths[0].localPosition;
            tweenPosition.duration = 0.2f;
            tweenPosition.ResetToBeginning();
            tweenPosition.PlayForward();
            
            real_paths[0].GetComponent<LudoPathController>().Pawns.Add(this);
            this.GetComponent<UISprite>().depth = real_paths[0].GetComponent<LudoPathController>().PawnDepth;
            currentPath = 0;
            GetComponent<BoxCollider>().enabled = false;
            real_paths[0].GetComponent<LudoPathController>().CheckPawns();
            RoundController.Initialize_Dices("Log 2");
            isOnBoard = true;
        }
    }
    public bool IsMovePossible()
    {
        var finalPaths = currentPath + RoundController.MoveSteps;

        return finalPaths < real_paths.Count;
    }
    public void Move()
    {
        if(RoundController.isFromBackGround)
            return;
        
        print("Log Move");
        GameManager.Instance.botMoved = true;
        moveSteps = RoundController.MoveSteps;
        RoundController.TurnOff();
        if (GameManager.Instance.isBotIntialized)
        {
            GameManager.Instance.isBotIntialized = false;
            if (isOnBoard == false)
            {
                moveSteps = 0;
            }
        }
        StartCoroutine(OnMove(moveSteps));        
    }

    public void InitializeAnim()
    {
        pawnAnim.Play();
    }

    public void StopAnim()
    {
        pawnAnim.Stop();
        tokenScale = new Vector3(1.3f, 1.11f, 1.11f);
    }

    public void DirectMove()
    {
        // StopCoroutine(_moveCoroutine);
        if (currentPath == -1)
        {
            isOnBoard = false;
            GetComponent<BoxCollider>().enabled = true;
            transform.localPosition = homePosition;
            return;
        }
        var finalPath = currentPath;
        if (finalPath < real_paths.Count)
        {
            transform.localPosition = real_paths[finalPath].localPosition;
            real_paths[finalPath].GetComponent<LudoPathController>().Pawns.Add(this);
            GetComponent<UISprite>().depth = real_paths[finalPath].GetComponent<LudoPathController>().PawnDepth;
            real_paths[finalPath].GetComponent<LudoPathController>().CheckPawns();
            isOnBoard = true;
            RoundController.CheckForWin();
        }
    }
    public void DirectMove_Completed()
    {
        currentPath = real_paths.Count - 1;
        int finalPath = currentPath;
        if (finalPath < real_paths.Count)
        {
            transform.localPosition = real_paths[finalPath].localPosition;
            real_paths[finalPath].GetComponent<LudoPathController>().Pawns.Add(this);
            this.GetComponent<UISprite>().depth = real_paths[finalPath].GetComponent<LudoPathController>().PawnDepth;
            real_paths[finalPath].GetComponent<LudoPathController>().CheckPawns();
            if ((finalPath == real_paths.Count - 1) && (real_paths[real_paths.Count - 1].parent.gameObject.name == "Center"))
            {
                real_paths[finalPath].GetComponent<LudoPathController>().OnFinalPath();
            }
        }
    }
    private bool isCoroutineEnded;
    public IEnumerator KillingAnimation(GameObject obj)
    {
        isCoroutineEnded = false;
        var startPath = obj.GetComponent<LudoPawnController_LudoWar>().currentPath;
        var finalPath = 0;
        var objPawnController = obj.GetComponent<LudoPawnController_LudoWar>();
        
        if (startPath != finalPath)
        {
            for (int i = startPath; i >= finalPath; i--)
            {
                objPawnController.tweenPosition.from = objPawnController.real_paths[i].localPosition;
                objPawnController.tweenPosition.to = i > 0 ? objPawnController.real_paths[i - 1].localPosition : objPawnController.real_paths[0].localPosition;
                
                objPawnController.tweenPosition.duration = tweenPositionDuration;
                objPawnController.tweenPosition.ResetToBeginning();
                objPawnController.tweenPosition.PlayForward();
                
                objPawnController.tweenScale.from = tokenScale;
                objPawnController.tweenScale.to = new Vector3(1.5f, 1.5f, 1.0f);
                objPawnController.tweenScale.duration = 0.01f;
                objPawnController.tweenScale.ResetToBeginning();
                objPawnController.tweenScale.PlayForward();
                yield return new WaitForSeconds(0.01f);
                objPawnController.tweenScale.from = new Vector3(1.5f, 1.5f, 1.0f);
                objPawnController.tweenScale.to = tokenScale;
                objPawnController.tweenScale.ResetToBeginning();
                objPawnController.tweenScale.PlayForward();
                //yield return new WaitForSeconds(tweenPositionDuration);
                yield return new WaitForSeconds(0.01f);
                objPawnController.transform.localRotation = objPawnController.real_paths[i].localRotation;
            }
            
            objPawnController.tweenPosition.to = objPawnController.real_paths[0].localPosition;
            objPawnController.tweenPosition.to = objPawnController.homePosition;
        }
        
        objPawnController.currentPath = -1;
        objPawnController.real_paths[0].GetComponent<LudoPathController>().CheckPawns();
        
        isCoroutineEnded = true;
    }

    public LudoPathController GetCurrentPathController()
    {
        return real_paths[currentPath].GetComponent<LudoPathController>();
    }

    IEnumerator OnMove(int steps = 0)
    {
        print("Log OnMove");
        var startPath = currentPath + 1;
        var finalPath = startPath + steps - 1;
        var currentPawnPath = 0;

        if (finalPath < real_paths.Count)
        {
            for (var i = startPath; i < startPath + steps; i++)
            {
                if (RoundController.isFromBackGround)
                {
                    yield break;
                }
                
                currentPath++;
                RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.token_walk;
                RoundController.GetComponent<UIPlaySound>().Play();
                
                tweenPosition.from = transform.localPosition;
                tweenPosition.to = real_paths[i].localPosition;
                tweenPosition.duration = tweenPositionDuration;
                tweenPosition.ResetToBeginning();
                tweenPosition.PlayForward();
                
                tweenScale.from = tokenScale;
                tweenScale.to = new Vector3(1.5f, 1.5f, 1.0f);
                tweenScale.duration = tweenScaleDuration;
                tweenScale.ResetToBeginning();
                tweenScale.PlayForward();
                yield return new WaitForSeconds(tweenScaleDuration);
                
                tweenScale.from = new Vector3(1.5f, 1.5f, 1.0f);
                tweenScale.to = tokenScale;
                tweenScale.ResetToBeginning();
                tweenScale.PlayForward();
                
                yield return new WaitForSeconds(tweenScaleDuration);
                transform.localRotation = real_paths[i].localRotation;
            }

            var pathCurrent = real_paths[finalPath].GetComponent<LudoPathController>();
            var pathCurrentPawns = pathCurrent.Pawns;

            if (pathCurrent.IsStarPos == false)
            {
                if (pathCurrentPawns.Count == 1)
                {
                    var otherPlayerPawns = pathCurrentPawns.Where(pawn => pawn.turnId != turnId).ToList();

                    if (otherPlayerPawns.Count > 0)
                    {
                        var currentPlayerController = RoundController.PlayerControllers[turnId];
                        currentPlayerController.isCaptureToken = true;
                        
                        _killedPawn = true; 
                        
                        RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.token_cut;
                        RoundController.GetComponent<UIPlaySound>().Play();
                        RoundController.PlayerControllers[turnId].captured_opponent++;
                        
                        GameManager.Instance.Vibrating();

                        otherPlayerPawns.ForEach(pawn=>
                        {
                            var otherPlayerPlayerController = RoundController.PlayerControllers[pawn.turnId];
                            
                            particle_caputre_instance.SetActive(true);
                            StartCoroutine(ResetParticle());
                            
                            otherPlayerPlayerController.captured_mine++;
                            otherPlayerPlayerController.Score -= currentPawnPath;
                            otherPlayerPlayerController.lbScore.text = otherPlayerPlayerController.Score.ToString();
                            pawn.GetComponent<BoxCollider>().enabled = true;

                            pathCurrent.Pawns.Remove(pawn);
                            pawn.isOnBoard = false;
                            RoundController.isRepeatTurn = true;
                            StartCoroutine(KillingAnimation(pawn.gameObject));
                            
                            print($"Pawn Turn Id is {pawn.turnId}");

                            var playerControllers = RoundController.PlayerControllers;
                            var currentPlayerIndex = -1;

                            for (var index = 0; index < playerControllers.Count; index++)
                            {
                                var player = playerControllers[index];
                                if (player.PawnsMoved.Contains(pawn))
                                {
                                    currentPlayerIndex = index;
                                }
                            }

                            if (GameManager.Instance._Wifi == WIFI.online)
                            {
                                print($"Player Id is {GameManager.Instance.Users[currentPlayerIndex].userid}");
                                RoundController.SetPawnData(GameManager.Instance.Users[currentPlayerIndex].userid);
                            }
                        });
                    }
                }
            }
            else
            {
                RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.star_path;
                RoundController.GetComponent<UIPlaySound>().Play();
            }

            real_paths[finalPath].GetComponent<LudoPathController>().Pawns.Add(this);
            
            GetComponent<UISprite>().depth = real_paths[finalPath].GetComponent<LudoPathController>().PawnDepth;
            real_paths[finalPath].GetComponent<LudoPathController>().CheckPawns();
            
            if ((finalPath == real_paths.Count - 1) && (real_paths[real_paths.Count - 1].parent.gameObject.name == "Center"))
            {
                // Pawn Finished the game.

                RoundController.isRepeatTurn = true;
                RoundController.GetComponent<UIPlaySound>().audioClip = RoundController.token_finish;
                RoundController.GetComponent<UIPlaySound>().Play();
               
                GameManager.Instance.Vibrating();
                
                var particleArriveInstance = Instantiate(particle_arrive, Vector3.zero, Quaternion.identity) as GameObject;
                particleArriveInstance.transform.parent = transform;
                particleArriveInstance.transform.localPosition = Vector3.zero;
                
                RoundController.PlayerControllers[turnId].Score += 100;
                RoundController.PlayerControllers[turnId].lbScore.text = RoundController.PlayerControllers[turnId].Score.ToString();
            }
        }

        if (_killedPawn)
        {
            _killedPawn = false;
        }

        if (RoundController.isFromBackGround)
        {
            yield return new WaitForSeconds(2f);
        }
        RoundController.CheckForWin();
        RoundController.Initialize_Dices("From Kill");
    }

    private bool _killedPawn;
    

    public IEnumerator ResetParticle()
    {
        yield return new WaitForSeconds(3.0f);
        particle_caputre_instance.SetActive(false);
    }
    private bool YesHome = false;
    public bool CheckHomePossibilty()
    {
        YesHome = false;
        return YesHome;
    }

}
