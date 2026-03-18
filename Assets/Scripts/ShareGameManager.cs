using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ShareGameManager : MonoBehaviour
{
    public Text referralCode;

    private void Start()
    {
        referralCode.text = GameManager.Instance.Referral_code;
    }
}
