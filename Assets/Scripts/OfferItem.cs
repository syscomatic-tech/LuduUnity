using System;
using UnityEngine;
using UnityEngine.UI;


public class OfferItem : MonoBehaviour
{
    public UILabel extra_amount;
    public UILabel bid_value;
    public Text customValue;
    private int upperLimit = 10000, lowerLimit = 10;
    private int value;

    private void Update()
    {
        if ( /*(int.Parse(customValue.text) < upperLimit && int.Parse(customValue.text) > lowerLimit) &&*/customValue.text != "")
        {
            value = int.Parse(customValue.text);
            GameManager.Instance.deposit_amount = value.ToString();
        }
    }

    public void ClickOnButton()
    {
        // if(int.Parse(customValue.text) < upperLimit && int.Parse(customValue.text) > lowerLimit)
        //     GameManager.Instance.deposit_amount = customValue.text;
        //print("data1 ---- " + GameManager.Instance.deposit_amount + " extra_amount" + bid_value.text);
        GameManager.Instance.Choosemodal.SetActive(true);
    }
    public void AddMoney10()
    {
        GameManager.Instance.deposit_amount = "10";
    }
    public void AddMoney200()
    {
        GameManager.Instance.deposit_amount = "200";
    }

    public void AddMoney30()
    {
        GameManager.Instance.deposit_amount = "30";
    }
    
    public void AddMoney50()
    {
        GameManager.Instance.deposit_amount = "50";
    }
    
    public void AddMoney100()
    {
        GameManager.Instance.deposit_amount = "100";
    }
    
    public void AddMoney300()
    {
        GameManager.Instance.deposit_amount = "300";
    }
    
    public void AddMoney500()
    {
        GameManager.Instance.deposit_amount = "500";
    }
    
    public void AddMoney1000()
    {
        GameManager.Instance.deposit_amount = "1000";
    }
    
    public void AddMoney3000()
    {
        GameManager.Instance.deposit_amount = "3000";
    }
}