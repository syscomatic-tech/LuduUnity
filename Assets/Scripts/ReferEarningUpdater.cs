using System;
using System.Collections;
using System.Collections.Generic;
using SocketIO;
using UnityEngine;

public class ReferEarningUpdater : MonoBehaviour
{
   public static ReferEarningUpdater Instance;

   private string _isReferCodeValid;
   private bool _checkingReferCode;
   
   public delegate void ReferCodeResult(string status);

   public ReferCodeResult ReferCodeResultEvent;

   private void Awake()
   {
      if (Instance == null)
      {
         Instance = this;
         DontDestroyOnLoad(gameObject);
      }
      else
      {
         Destroy(gameObject);
      }
   }

   private void Start()
   {
      SocketManager.Instance.GetSocketIOComponent().On("REQ_VALIDATEREFERCODE_RESULT",DelegateReferCodeResult);
   }

   private void DelegateReferCodeResult(SocketIOEvent obj)
   {
      if (_checkingReferCode)
      {
         _checkingReferCode = false;
         _isReferCodeValid = obj.data.GetField("codeStatus").ToString();
         print($"Code Status is {_isReferCodeValid}");
         ReferCodeResultEvent.Invoke(_isReferCodeValid);
      }
   }

   public IEnumerator CheckReferCode(string code)
   {
      if (code == "")
      {
         ReferCodeResultEvent.Invoke("true");
         yield break;
      }
      _checkingReferCode = true;
      _isReferCodeValid = "false";
      ReferCodeValid(code);
      yield return new WaitForSeconds(1f);
   }

   public void ReferCodeValid(string code)
   {
      var data = new Dictionary<string, string>(); 
      data.Add("refercode",code);
      var jdata = new JSONObject(data);
      SocketManager.Instance.GetSocketIOComponent().Emit("REQ_VALIDATEREFERCODE", jdata);
   }

   public void UpdateReferEarnings(float winAmount)
   {
      var data = new Dictionary<string, string>();
      const float referPercentage = 1f;
      var referAmount = (winAmount *referPercentage)/100f;
      
      data.Add("usedrefercode",GameManager.Instance.usedReferCode);
      data.Add("referamount",referAmount.ToString());

      var jsonData = new JSONObject(data);
      
      SocketManager.Instance.GetSocketIOComponent().Emit("REQ_UPDATEREFEARNINGS",jsonData);
   }
}
