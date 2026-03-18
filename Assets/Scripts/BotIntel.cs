/*using System.Linq;
using UnityEngine;

public class BotIntel : MonoBehaviour
{
    [SerializeField] private LudoRoundController roundController;
    public GameObject[] Pawns;
    #region BotIntel

    public static BotIntel Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GetSteps()
    {
        GameManager.Instance.BotMoves1 = 100;
        GameManager.Instance.BotMoves2 = 100;
        GameManager.Instance.BotMoves3 = 100;

        var allPawns = Pawns.Select(pawn => pawn.GetComponent<LudoPawnController_LudoWar>()).ToList();
        var playerPawns = allPawns.Where(pawn => pawn.isMinePawn).ToList();
        var botPawns = allPawns.Where(pawn => pawn.isBot && pawn.turnId == roundController.TurnId).ToList();

        foreach (var pawn in botPawns)
        {
            pawn.IntelBotmove = false;
        }
        
        foreach (var botPawn in botPawns)
        {
            if (botPawn.isOnBoard == false)
            {
                GameManager.Instance.BotMoves1 = 6;
                botPawn.IntelBotmove = true;
                return;
            }

            foreach (var distance in playerPawns.Select(playerPawn => (playerPawn.GlobalCurrentPosition - botPawn.GlobalCurrentPosition)).Where(distance => distance is > 0 and < 7))
            {
                if (botPawn.currentPath < 50)
                {
                    GameManager.Instance.BotMoves1 = distance;
                    botPawn.IntelBotmove = true;
                    return;
                }
            }
        }
        // print(GameManager.Instance.BotMoves1 + "    " + GameManager.Instance.BotMoves2 + "   " + GameManager.Instance.BotMoves3);
    }

    #endregion




    #region

    public void NotAllowedSteps()
    {
        for (int p = 0; p < 4; p++)
        {
            if (Pawns[p].GetComponent<LudoPawnController_LudoWar>().isMinePawn)
            {

                int homesteps = Pawns[p].GetComponent<LudoPawnController_LudoWar>().paths.Length - Pawns[p].GetComponent<LudoPawnController_LudoWar>().currentPath;
                    if (homesteps <= 6 && p == 0)
                     {
                         GameManager.Instance.NotAllowedsteps1 = homesteps;
                     }
                     if (homesteps <= 6 && p == 1)
                     {
                         GameManager.Instance.NotAllowedsteps2 = homesteps;
                     }
                if (homesteps <= 6 && p == 2)
                {
                    GameManager.Instance.NotAllowedsteps3 = homesteps;
                }
                if (homesteps <= 6 && p == 3)
                {
                    GameManager.Instance.NotAllowedsteps4 = homesteps;
                }
            }
        }
    }

    #endregion 

}*/
using UnityEngine;

public class BotIntel : MonoBehaviour
{

    public GameObject[] Pawns;

    [SerializeField] private LudoRoundController RoundController;
    #region BotIntel
    public int[] key = {8, 13, 21, 26, 34, 39, 47};
    public int[] keys = {0, 8, 13, 21, 26, 34, 39, 47};
    
    public static BotIntel Instance;

     private void Awake()
     {
         if (Instance == null)
         {
             Instance = this;
         }
         else
         {
             Destroy(gameObject);
         }
     }

     public void StopRandomMove()
     {
         CancelInvoke(nameof(moveRandom));
     }

    public void GetSteps()
    {        
        GameManager.Instance.BotMoves1 = 100;
        GameManager.Instance.BotMoves2 = 100;
        GameManager.Instance.BotMoves3 = 100;

        bool diceCStatus = true;
        
        bool Yes = false;
        
        CancelInvoke(nameof(moveRandom));
        Invoke(nameof(moveRandom),5f);

        for (int r = 4; r < 16; r++)
        {
            Pawns[r].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
        }

        print("Vishant bot random -  "+GameManager.Instance.BotRandom);

        // checking while we are reach on range of wining
        for (int r = 4; r < 16; r++)
        {
            if (Pawns[r].activeInHierarchy &&  Pawns[r].GetComponent<LudoPawnController_LudoWar>().isBot)
            {
                Yes = Pawns[r].GetComponent<LudoPawnController_LudoWar>().CheckHomePossibilty();
                print("bot cover home range---  "+ Yes);
                if (Yes)
                    break;
            }
        }
        // checking while we are reach on range of wining


        if(GameManager.Instance.BotRandom == 3){            
            
            bool breakstatus = false;
            bool trytoCover = false;
            bool coverStop = false;

            for (int y = 4; y < 16; y++)
            {
                if ( trytoCover )
                {
                    break;
                }
                // bot condition type started here 3

                
                for (int i = 0; i < 4; i++)
                {
                    if ( Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath != 0 )
                    {
                        int reqStepsTokill = 0;
                        // kill diffrence loop start
                        for (int r = 4; r < 16; r++)
                        {
                            if ( Pawns[i].activeInHierarchy && Pawns[r].GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                if ( Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath >= 26 )
                                {
                                    reqStepsTokill = (Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath - 26) - Pawns[r].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                }else{
                                    reqStepsTokill = (Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath + 26) - Pawns[r].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                }
                                
                                print("req =     "+reqStepsTokill);
                                if (reqStepsTokill > 0)
                                {

                                    if (reqStepsTokill < 5 && Pawns[r].GetComponent<LudoPawnController_LudoWar>().currentPath != -1)
                                    {
                                        GameManager.Instance.BotMoves1 = reqStepsTokill ;
                                        Pawns[r].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                        GameManager.Instance.BotMoves2 = 100;
                                        GameManager.Instance.BotMoves3 = 100;
                                        print("req = true ======  "+reqStepsTokill);
                                        diceCStatus = false;                                    
                                    }
                                    else
                                    {
                                        GameManager.Instance.BotMoves1 = 100;

                                        GameManager.Instance.BotMoves2 = 100;

                                        GameManager.Instance.BotMoves3 = 100;

                                    }
                                }
                            }
                            
                            print("req start work =     "+GameManager.Instance.BotMoves1);

                            
                            // print("v - current  "+y+"  = "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);                           
                            
                            if (GameManager.Instance.BotMoves1 != 100){                            
                                print("req Loop Break");
                                break;
                            }
                        }                   

                    }

                }
                
                if ( diceCStatus )
                {
                    
                    if (Pawns[y].GetComponent<LudoPawnController_LudoWar>().isBot && y%4 == 0)
                    {
                        
                        // key = {8, 13, 21, 26, 34, 39, 47};
                        for (int k = 1; k < key.Length; k++)
                        {
                            int diffrence = key[k] - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                            // int dice = GameManager.Instance.DiceValue;
                            // print("vipsgrow - "+diffrence+" d - "+GameManager.Instance.DiceValue);     
                            // condition start here                                           
                            if(Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 56){
                                if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < key[k])
                                {
                                    if(Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath > 0  ){

                                        if(Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k] ||
                                        Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k+1] ||
                                        Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k+2]
                                        ){                                        
                                            if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 21 ){                                                                                        
                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            }else{
                                                Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                                int d_f = Diffrence(21, Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath); 
                                                if(d_f <= 5){
                                                    GameManager.Instance.BotMoves1 =d_f;
                                                }else{
                                                    GameManager.Instance.BotMoves1 = Random.Range(4,6);
                                                }
                                                
                                            }
                                        }else{                                    
                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            coverStop = true;
                                        }
                                        
                                    }else{
                                        if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath >= 8 ){
                                            GameManager.Instance.BotMoves1 = diffrence;
                                            GameManager.Instance.breakPoint =Random.Range(4, 6);
                                        }
                                        Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                    }
                                    
                                    
                                }
                                else{

                                    if(Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 0){
                                        if(Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 21){
                                            if(Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath == 13){
                                                Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            }else{
                                                Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                                coverStop=true;
                                            }

                                            
                                        }else{
                                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            coverStop=true;
                                        }
                                        
                                    }


                                    if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k] ){
                                        if( GameManager.Instance.breakPoint == 0 ){                                   
                                            GameManager.Instance.BotMoves1 = 6;
                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                        }else{
                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                            GameManager.Instance.breakPoint = GameManager.Instance.breakPoint - 1;
                                        }
                                    }
                                    else if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < key[k+2] )
                                    {
                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            int d_f = Diffrence(key[k+2], Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);    
                                            if(d_f <= 4 && d_f > 0){
                                                GameManager.Instance.BotMoves1 = d_f;
                                                GameManager.Instance.breakPoint = Random.Range(4, 6);
                                            }                                    
                                        }else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k+2] ){
                                            int d_f = Diffrence(key[k+1], Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath);    
                                            if( d_f <=5 && d_f > 0){
                                                Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                GameManager.Instance.BotMoves1 = d_f;
                                            }else{
                                                if( GameManager.Instance.breakPoint == 0 ){ 
                                                    GameManager.Instance.BotMoves1 = 6;
                                                    Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;                                                                        
                                                }else{
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    GameManager.Instance.breakPoint = GameManager.Instance.breakPoint - 1;
                                                }
                                            }
                                        }else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < key[k+4] ){
                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove=true;
                                            int d_f = Diffrence(key[k+4], Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);    
                                            if(d_f <= 4 ){                                            
                                                GameManager.Instance.breakPoint = Random.Range(4, 8);
                                            }                                    
                                        }else if(Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath >= key[k+4]){
                                            if(Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath >= key[k+5] &&
                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < 51
                                            ) {                                            
                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                GameManager.Instance.BotMoves1=Random.Range(4, 5);
                                                GameManager.Instance.breakPoint = 16;
                                            }else{
                                                if(GameManager.Instance.breakPoint == 0){
                                                    Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    GameManager.Instance.breakPoint = GameManager.Instance.breakPoint - 1;
                                                }
                                                
                                            }
                                        }
                                    else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath > 51 ){
                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                        }
                                    else{
                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                        }
                                
                                }
                            }

                            if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 && 
                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath != 56){

                                // when 9 pawn is killed
                                if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 0 ){
                                    if(Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 0){
                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove =true;
                                        coverStop=true;
                                    }else{
                                        int d_f = Diffrence(26, Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                        if( d_f > 0){
                                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove =true;
                                            coverStop=true;
                                        }else{
                                            d_f = Diffrence(13, Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                            if(d_f > 0){
                                                Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove =true;
                                                coverStop=true;
                                            }else{

                                            }
                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove =true;
                                        }
                                        
                                    }
                                }else{
                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove =true;
                                    // int d_f = Diffrence(34, Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                    // if(d_f > 0){
                                    //     coverStop=true;
                                    // }
                                }
                            }

                            if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 &&    
                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 &&
                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath != 56){
                                if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath < 26 ){
                                    int d_f = Diffrence(26, Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                    if(d_f > 0){
                                        coverStop=true;
                                    }
                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                }else if(Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26){
                                    if(Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath == 21){
                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                    }else{
                                        Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                    }
                                }

                                
                            }

                            breakstatus = true;
                            break;
                            
                        }
                    }
                }
                                    // first condition has been ended
                
                print("vipsgrow - breakpoint"+GameManager.Instance.breakPoint);
                if ( breakstatus )
                {
                    print("vishant - break main loop");
                    break;
                }                               

            }


            if( coverStop ){
                for (int y = 4; y < 16; y++)
                {
                    int dDeff = 0;
                    for (int k = 0; k < key.Length; k++)
                    {
                        if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove )
                        {
                            print("key move =  true");
                            if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 0 
                            && Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < key[k] )
                            {

                                int deff = key[k] - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                if (deff > 6)
                                {
                                    GameManager.Instance.BotMoves1 = Random.Range(1,7);
                                }
                                else{
                                    // random no when i check gap of stops
                                    GameManager.Instance.BotMoves1 = key[k] - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                }
                                print("key move = "+deff);               
                                break;
                            }
                        }
                        // key data is store here                   
                    }
                    // loop end key loop                
                }
            }



        }else{

            if (!Yes)
            {
                for (int r = 0; r < 16; r++)
                {
                    Pawns[r].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                }

                for (int i = 0; i < 4; i++)
                {
                    if ( Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath != 0 )
                    {
                        int reqStepsTokill = 0;
                        // kill diffrence loop start
                        for (int y = 4; y < 16; y++)
                        {
                            if ( Pawns[i].activeInHierarchy && Pawns[y].GetComponent<LudoPawnController_LudoWar>().isBot)
                            {
                                if ( Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath >= 26 )
                                {
                                    reqStepsTokill = (Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath - 26) - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                }else{
                                    reqStepsTokill = (Pawns[i].GetComponent<LudoPawnController_LudoWar>().currentPath + 26) - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                }
                                
                                print("req =     "+reqStepsTokill);
                                if (reqStepsTokill > 0)
                                {

                                    if (reqStepsTokill < 5 && Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != -1)
                                    {
                                        GameManager.Instance.BotMoves1 = reqStepsTokill ;
                                        Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                        GameManager.Instance.BotMoves2 = 100;
                                        GameManager.Instance.BotMoves3 = 100;
                                        print("req = true ======  "+reqStepsTokill);
                                        diceCStatus = false;                                    
                                    }
                                    else
                                    {
                                        GameManager.Instance.BotMoves1 = 100;

                                        GameManager.Instance.BotMoves2 = 100;

                                        GameManager.Instance.BotMoves3 = 100;

                                    }
                                }
                            }
                            
                            print("req start work =     "+GameManager.Instance.BotMoves1);

                            
                            // print("v - current  "+y+"  = "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);                           
                            
                            if (GameManager.Instance.BotMoves1 != 100){                            
                                print("req Loop Break");
                                break;
                            }
                        }
                    }
                }

            }
            
            if ( diceCStatus )
                    {
                        
                            bool breakstatus = false;
                            bool trytoCover = false;
                            bool coverStop = true;

                            
                            for (int y = 4; y < 16; y++)
                            {
                                if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().isBot &&
                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 0 && 
                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 56 )
                                {
                                    bool t_status = false;
                                    // check its not cover
                                    // public int[] keys = {0, 8, 13, 21, 26, 34, 39, 47};
                                    for (int k = 0; k < keys.Length; k++)
                                    {
                                        if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath >= keys[k] )
                                        {
                                            if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != keys[k] )
                                            {
                                                print("Match cover not break path - "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                                t_status = true;
                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;                                            
                                            }else{
                                                print("Match cover ey - "+keys[k]+" // - y "+y+ "p - "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath);
                                                t_status = false;
                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                            }
                                        }
                                        
                                    }

                                    if( t_status) {
                                        trytoCover = true;
                                        break;
                                    }
                                    // check its not cover stop
                                }
                            }



                            
                            // key = {8, 13, 21, 26, 34, 39, 47};
                            for (int y = 4; y < 16; y++)
                            {
                                if ( trytoCover )
                                {
                                    break;
                                }                                

                                // bot condition type started here
                                if(GameManager.Instance.BotRandom == 0){
                                    // first condition has been ended
                                    if (Pawns[y].GetComponent<LudoPawnController_LudoWar>().isBot && y%4 == 0)
                                    {
                                        print("vishant - bot is here in One condition in zero");
                                        
                                        for (int k = 1; k < key.Length; k++)
                                        {
                                            if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k]  )
                                            {
                                                    print("vishant - first is match");
                                                    if ( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == key[k-1] )
                                                    {
                                                        if (key[k] == 26 )
                                                        {
                                                            if ( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath >= key[k-2] )
                                                            {
                                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            }else{                                                                    
                                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                                    Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                                                                                            
                                                            }                                                        
                                                        }else{
                                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                        }                                                    
                                                        print("vishant - move status ====   true");
                                                    }else{
                                                        if ( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath > key[k-1] )
                                                        {
                                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;    
                                                        }else if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 0   ){
                                                            if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26){
                                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                                if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 39 ){
                                                                    coverStop =false;
                                                                    GameManager.Instance.BotMoves1 = 6;
                                                                }
                                                            }else{
                                                                Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            }
                                                            
                                                        }else{
                                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                        }                                                    
                                                        
                                                        print("vishant - move status ====   true   second  ----    ");
                                                    }
                                                break;
                                            }else{

                                                if (Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath  == 56)
                                                {
                                                    if ( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath  == 56)
                                                    {
                                                        if ( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 )
                                                        {
                                                            Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                        }else{
                                                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                        }
                                                        
                                                    }else if (  Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath  == 0 ){
                                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                        if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 &&
                                                            Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 39
                                                        ){
                                                            coverStop =false;
                                                            GameManager.Instance.BotMoves1 = 6;                                                    
                                                        }
                                                        
                                                    }else{
                                                        Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    }
                                                }else{

                                                    if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath != 0  && 
                                                        Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 0){

                                                            // after kill conditions
                                                            if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath != 56 ){                                                            
                                                                if (key[k] == 26 )
                                                                {
                                                                    coverStop =false;
                                                                    GameManager.Instance.BotMoves1 = 6;
                                                                    GameManager.Instance.BotMoves2 = 6;
                                                                    GameManager.Instance.BotMoves3 = 1;
                                                                }else if(key[k] == 39){
                                                                    coverStop =false;
                                                                    GameManager.Instance.BotMoves1 = 6;
                                                                }else{
                                                                    coverStop =true;
                                                                }
                                                                Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            }else if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath != 56  ){
                                                                if (key[k] == 26 )
                                                                {
                                                                    coverStop =false;
                                                                    GameManager.Instance.BotMoves1 = 6;
                                                                    GameManager.Instance.BotMoves2 = 2;                                                                
                                                                }else if(key[k] == 39){
                                                                    coverStop =false;
                                                                    GameManager.Instance.BotMoves1 = 6;
                                                                }else{
                                                                    coverStop =true;
                                                                }


                                                                Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            }else{
                                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                            }
                                                            
                                                            
                                                    }else{
                                                        Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                        Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                        Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                                                    }                                                
                                                }                                            
                                            }                                        
                                            breakstatus = true;
                                            
                                        }
                                    }
                                    // first condition has been ended
                                }else if(GameManager.Instance.BotRandom == 1){
                                    

                                    // second condition has been ended
                                
                                    if (Pawns[y].GetComponent<LudoPawnController_LudoWar>().isBot && y%4 == 0)
                                    {
                                        print("vishant - bot is here in Second condition in zero");
                                        
                                        
                                        
                                        if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 56 ){
                                            
                                            if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 26){
                                                if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 8 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;                                                    
                                                    Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }
                                            
                                            else if(Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 39){
                                                if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 13 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;                                                    
                                                    Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }
                                            
                                            else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < 26 &&
                                            Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 8){

                                                if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 ){
                                                    if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 8 ){
                                                        coverStop = false;
                                                        GameManager.Instance.BotMoves1 = 6;
                                                        // GameManager.Instance.BotMoves2 = 2;
                                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    }else{
                                                        Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    } 
                                                }else{
                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                                
                                            }
                                            
                                            else{
                                                Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                            }

                                        }
                                        
                                        // ####################
                                        // when first bot has been achieve home
                                        // #######################

                                        else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 && Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath != 56 ){

                                            if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 ){
                                                if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 8 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }

                                            else if(Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 39){
                                                if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 21 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;                                                    
                                                    Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }
                                            
                                            else if( Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath < 26 
                                            && Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 8){

                                                if( Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 )
                                                {
                                                    if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 8 ){
                                                        coverStop = false;
                                                        GameManager.Instance.BotMoves1 = 6;
                                                        // GameManager.Instance.BotMoves2 = 2;
                                                        Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    }else{
                                                        Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                    } 
                                                }else{
                                                    Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }
                                            else{
                                                Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                            }

                                        }
                                        
                                        // ####################
                                        // when second bot has been achieve home
                                        // #######################
                                        
                                        else if( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 
                                        && Pawns[y+1].GetComponent<LudoPawnController_LudoWar>().currentPath == 56 
                                        && Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath != 56){

                                            
                                            if( Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 26 ){
                                                if( Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath == 8 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;
                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }

                                            else if(Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().currentPath == 39){
                                                if( Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().currentPath == 13 ){
                                                    coverStop = false;
                                                    GameManager.Instance.BotMoves1 = 6;                                                    
                                                    Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }else{
                                                    Pawns[y+3].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                                }
                                            }
                                            else{
                                                Pawns[y+2].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = true;
                                            }
                                        }else{

                                        }
                                        
                                        
                                        
                                    }

                                    // second condition has been ended
                                }

                                if ( breakstatus )
                                {
                                    print("vishant - break main loop");
                                    break;
                                }                               

                            }


                            // cover stops
                            if( coverStop ){
                                for (int y = 4; y < 16; y++)
                                {
                                    int dDeff = 0;
                                    for (int k = 0; k < key.Length; k++)
                                    {
                                        if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove )
                                        {
                                            print("key move =  true");
                                            if ( Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath != 0 
                                            && Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath < key[k] )
                                            {
                                                                                
                                                int deff = key[k] - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                                if (deff > 6)
                                                {
                                                    GameManager.Instance.BotMoves1 = Random.Range(1,7);
                                                }
                                                else{
                                                    // random no when i check gap of stops
                                                    GameManager.Instance.BotMoves1 = key[k] - Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath;
                                                }
                                                print("key move = "+deff);               
                                                break;
                                            }
                                        }
                                        // key data is store here                                    
                                    }
                                    // loop end key loop                                
                                }
                            }
                            

                        
                        
                    }

        }

        for (int y = 4; y < 16; y++)
        {               
            print("vip - current = "+y+" \n path = "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().currentPath+" sta - "+Pawns[y].GetComponent<LudoPawnController_LudoWar>().IntelBotmove);                            
        }




        if (GameManager.Instance._GamePlayType  == GamePlayType.four)
        {
            print("player count -- 4");
            if (GameManager.Instance.BotMoves1 == 100 && GameManager.Instance.BotMoves2 == 100 && GameManager.Instance.BotMoves3 == 100)
            {
                for (int r = 0; r < 16; r++)
                {
                    Pawns[r].GetComponent<LudoPawnController_LudoWar>().IntelBotmove = false;
                }

                for (int r = 4; r < 16; r++)
                {
                    if (Pawns[r].activeInHierarchy &&  Pawns[r].GetComponent<LudoPawnController_LudoWar>().isBot)
                    {
                        Yes = Pawns[r].GetComponent<LudoPawnController_LudoWar>().CheckHomePossibilty();
                        if (Yes)
                            break;
                    }
                }
            }
        }

    }


    public int Diffrence(int value, int value2){
        int diffrence = value - value2;
        return diffrence;
    }

    

    #endregion

    private void moveRandom()
    {
        for (int i = 0; i < Pawns.Length; i++)
        {
            var pawn = Pawns[i].GetComponent<LudoPawnController_LudoWar>();
            pawn.IntelBotmove = false;
        }
        
        for (int i = 0; i<Pawns.Length; i++)
        {
            var pawn = Pawns[i].GetComponent<LudoPawnController_LudoWar>();
            if (pawn.isBot && pawn.currentPath < 50 && pawn.isOnBoard)
            {
                pawn.IntelBotmove = true;
                pawn.GetCurrentPathController().OnClick();
                return;
            }
        }
        
        // Invoke(nameof(ResetAll),1f);
        // RoundController.Initialize_Dices();
    }

    private void ResetAll()
    {
        for (int i = 0; i < Pawns.Length; i++)
        {
            var pawn = Pawns[i].GetComponent<LudoPawnController_LudoWar>();
            pawn.IntelBotmove = false;
        }
    }

    #region

    public void NotAllowedSteps()
    {
        for (int p = 0; p < 4; p++)
        {
            if (Pawns[p].GetComponent<LudoPawnController_LudoWar>().isMinePawn)
            {

                int homesteps = Pawns[p].GetComponent<LudoPawnController_LudoWar>().real_paths.Count - 
                Pawns[p].GetComponent<LudoPawnController_LudoWar>().currentPath;
           
                if (homesteps <= 6 && p == 2)
                {
                    GameManager.Instance.NotAllowedsteps3 = homesteps;
                }
                if (homesteps <= 6 && p == 3)
                {
                    GameManager.Instance.NotAllowedsteps4 = homesteps;
                }
            }
        }
    }

    #endregion 

}
