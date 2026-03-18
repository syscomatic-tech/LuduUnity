using UnityEngine;

public class LudoDiceRollController : MonoBehaviour
{
        
    public void Finish_RollDice() 
    {
        gameObject.SetActive(false);
        //print("Rolling.....");
        GameManager.Instance.isDiceRolled = true;
        transform.parent.GetComponent<LudoDiceController>().Dice_RandomValue();
    }
    
}
