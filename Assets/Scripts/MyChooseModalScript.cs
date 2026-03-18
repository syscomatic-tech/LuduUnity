using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyChooseModalScript : MonoBehaviour
{
     
    public UIInput deposit;
    public GameObject MyProfileUI;
    // private void OnEnable()
    // {
    //     TotalWins.text = "₹ " + (GameManager.Instance.Points + GameManager.Instance.Ant);
    //     Winnings.text = "₹ " + GameManager.Instance.Ant;
    //     //  AddedAmount.text = "₹ " + GameManager.Instance.Added_Amount;
    //     AddedAmount.text = "₹ " + GameManager.Instance.Points;
    // }

    

    public void Click_Close()
    {
        if (MyProfileUI.activeSelf)
            MyProfileUI.SetActive(false);

    }
}
