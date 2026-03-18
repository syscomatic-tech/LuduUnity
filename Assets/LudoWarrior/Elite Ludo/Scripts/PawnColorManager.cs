using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PawnColorManager : MonoBehaviour
{
    [SerializeField]
    Transform GameBoard;
    [SerializeField]
    List<Image> DownLeft, UpLeft, UpRight, DownRight, PawnColorImages; // pawmcolor image r g y b
    public static PlayerPawnColor playerPawnColor;

 


    [HideInInspector]
    public enum PlayerPawnColor
    {
        red,
        green,
        yellow,
        blue
    }
   
    // Start is called before the first frame update
    void Start()
    {
        switch (playerPawnColor)
        {
            case PlayerPawnColor.red: GameBoardRotation(0); break;
            case PlayerPawnColor.green: GameBoardRotation(90); break;
            case PlayerPawnColor.yellow: GameBoardRotation(180); break;
            case PlayerPawnColor.blue: GameBoardRotation(270);break;
                
        }
    }

 

    private void GameBoardRotation(float angle)
    {
        GameBoard.rotation = Quaternion.Euler(new Vector3(0,0,angle));
        if (angle == 90)
        {
            PawnColorChange(1);
        }
        else if (angle == 180)
        {
            PawnColorChange(2);
        }
        else if (angle == 270)
        {
            PawnColorChange(3);
        }
        else
        {
            PawnColorChange(0);
        }
    }

    private void PawnColorChange(int typeInd)
    {
        //case1(90) g y b r
        //case2(180) y b r g
        //case3(270) b r g y
        //default(0) r g y b
        switch (typeInd)
        {
            case 1:
                pawnUnitColorChange(DownLeft, PawnColorImages[1]);
                pawnUnitColorChange(UpLeft, PawnColorImages[2]);
                pawnUnitColorChange(UpRight,PawnColorImages[3]);
                pawnUnitColorChange(DownRight,PawnColorImages[0]);
                break;
            case 2:
                pawnUnitColorChange(DownLeft, PawnColorImages[2]);
                pawnUnitColorChange(UpLeft, PawnColorImages[3]);
                pawnUnitColorChange(UpRight, PawnColorImages[0]);
                pawnUnitColorChange(DownRight, PawnColorImages[1]);
                break;
            case 3:
                pawnUnitColorChange(DownLeft, PawnColorImages[3]);
                pawnUnitColorChange(UpLeft, PawnColorImages[0]);
                pawnUnitColorChange(UpRight, PawnColorImages[1]);
                pawnUnitColorChange(DownRight, PawnColorImages[2]);
                break;
           default:
                pawnUnitColorChange(DownLeft, PawnColorImages[0]);
                pawnUnitColorChange(UpLeft, PawnColorImages[1]);
                pawnUnitColorChange(UpRight, PawnColorImages[2]);
                pawnUnitColorChange(DownRight, PawnColorImages[3]);
                break;


        }
    }

    private void pawnUnitColorChange(List<Image> pawns,Image pawnColor)
    {
        foreach(Image pawn in pawns)
        {
            pawn.sprite = pawnColor.sprite;
        }
    }
}
