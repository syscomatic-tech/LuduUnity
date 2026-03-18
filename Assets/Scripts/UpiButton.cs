using System.Collections;
using System.Collections.Generic;
using SocketIO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UpiButton : MonoBehaviour
{
        private const string PluginName = "com.vrdevelopers.unity.MyPlugin";
        static AndroidJavaClass _pluginClass;

        [SerializeField] private InputField currentAmountInputField;
        [SerializeField] private NoticePanel noticePanel;

        private static NoticePanel _noticePanelStatic;
        
        private static string _currentAmount;

        private static AndroidJavaClass PluginClass => _pluginClass;

        public static UpiButton Instance;

        private static SocketIOComponent _socket;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            _currentAmount = currentAmountInputField.text;
            _noticePanelStatic = noticePanel;
        }

        private void Start()
        {
            _socket = SocketManager.Instance.GetSocketIOComponent();
            _socket.On("REQ_ADD_DEPOSITE_RESULT",CallBackWithDrawResult);
             
             _pluginClass  = new AndroidJavaClass(PluginName);
             PluginInstance = PluginClass.CallStatic<AndroidJavaObject>("getInstance");
             
             AndroidJavaClass playerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
             AndroidJavaObject activity = playerClass.GetStatic<AndroidJavaObject>("currentActivity");
             
             PluginInstance.SetStatic<AndroidJavaObject>("playerActivity", activity);
         }

        private static void CallBackWithDrawResult(SocketIOEvent data)
        {
            print("WithDrawResult is Called." + data);
        }


        public static AndroidJavaObject PluginInstance { get; private set; }

         private class TransactionResult : AndroidJavaProxy
         {
             public TransactionResult() : base(PluginName + "$TransactionResult")
             {
                 
             }

             public void onResultSuccess(string result)
             {
                 Debug.Log($"Unity Log Transaction Successful. {result}");

                 if (result == "SUCCESS")
                 {
                    delegate_ShareSS(true);
                    _noticePanelStatic.ShowMessagePanel("Transaction Successful");
                 }
                 else
                 {
                     _noticePanelStatic.ShowMessagePanel("Transaction Failed.");
                 }
             }

             public void onResultFailed()
             {
                 Debug.Log("Unity Log Transaction Failed.");
                 
                 _noticePanelStatic.ShowMessagePanel("Transaction Failed.");
                 delegate_ShareSS(false);
             }
         }

         public void HandleOnClick()
         {
             // _noticePanelStatic.ShowMessagePanel("Transaction Successful"); // For Testing.
             if (currentAmountInputField.text == "")
             {
                 _noticePanelStatic.ShowMessagePanel("Enter Amount");
             }
             else
             {
                 var depositAmount = int.Parse(currentAmountInputField.text);
                 if (depositAmount < 10)
                 {
                     _noticePanelStatic.ShowMessagePanel("Minimum Deposit Amount is 10");
                 }
                 else
                 {
                    MakePayment();
                 }
             }
         }
         
    public static void UpdateUserInfo()
    {
        // Debug.Log("updateUserInfo-->"+GameManager.Instance.Points+","+ GameManager.Instance.RoomWinMoney);
        // Dictionary<string, string> data = new Dictionary<string, string>();
        // data.Add("username", GameManager.Instance.UserName);
        // data.Add("userid", GameManager.Instance.UserID);
        // data.Add("points", GameManager.Instance.Points.ToString());
        //
        // data.Add("winning_amount", GameManager.Instance.RoomWinMoney.ToString());
        // data.Add("level", GameManager.Instance.Level.ToString());
        // data.Add("updatetype", "AfterPlay");
        // data.Add("online_played", GameManager.Instance.Online_Multiplayer.played.ToString());
        // data.Add("online_won", GameManager.Instance.Online_Multiplayer.won.ToString());
        // data.Add("friend_played", GameManager.Instance.Friend_Multiplayer.played.ToString());
        // data.Add("friend_won", GameManager.Instance.Friend_Multiplayer.won.ToString());
        // data.Add("tokenscaptured_mine", GameManager.Instance.TokensCaptued.mine.ToString());
        // data.Add("tokenscaptured_opponents", GameManager.Instance.TokensCaptued.opponents.ToString());
        // data.Add("wonstreaks_current", GameManager.Instance.WonStreaks.current.ToString());
        // data.Add("wonstreaks_best", GameManager.Instance.WonStreaks.best.ToString());
        // JSONObject jdata = new JSONObject(data);
        // _socket.Emit("REQ_UPDATE_USERINFO", jdata);
        
            UserDataUpdater.Instance.UpdateUserInfo();

        //Debug.Log("######### win money ###########" +GameManager.Instance.Ant);
        //Debug.Log("@@@@@@@@@ room Winning Point @@@@@@@@@@" + GameManager.Instance.RoomWinMoney);
        //Debug.Log("################## room stack money with calculation Point #######" + Math.Abs(GameManager.Instance.Points - GameManager.Instance.RoomStakeMoney));
        //Debug.Log("++++++++ Point ++++++++++++++++++" + GameManager.Instance.Points.ToString());
        //Debug.Log("######### only room stack money Point #############" + GameManager.Instance.RoomStakeMoney);

    }
         private static Dictionary<string, string> dataresponse = new Dictionary<string, string>();
         
         private static void delegate_ShareSS(bool success)
         {
             string msg = "Transaction has been Failed";
             if (success)
             {
                 GameManager.Instance.Points += int.Parse(_currentAmount);
                 var data = new Dictionary<string, string>();
        
                 data.Add("userId",GameManager.Instance.UserID);
                 data.Add("orderId", _orderId.ToString());
                 data.Add("txnId", _transactionId.ToString());
                 data.Add("amount", _currentAmount);
                 data.Add("status","Success");
             
                 var jdata = new JSONObject(data);
             
                 _socket.Emit("REQ_ADD_DEPOSITE",jdata);
                 UpdateUserInfo();
             }
         }

         private static IEnumerator SendBankInfo()
         {
             string uri = "https://admin.royalludo.international/player/payment/update?status=" + dataresponse["Status"].ToLower() +
                          "&playerid=" + GameManager.Instance.UserID + "&orderId=" + dataresponse["txnId"] +
                          "&referenceId=" +
                          dataresponse["txnRef"] + "&amount=" + GameManager.Instance.deposit_amount;

             using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
             {
                 // Request and wait for the desired page.
                 UnityWebRequest www = UnityWebRequest.Get(uri);
                 yield return www.Send();
                 //  Debug.Log("results=======>" + www.downloadHandler.text);
                 dataresponse.Clear();
                 if (www.isNetworkError)
                 {
                     Debug.Log(www.error);
                 }
                 else
                 {
                     var results = www.downloadHandler.text;
                     Massege data = JsonUtility.FromJson<Massege>(results);
                     Debug.Log("results=======>" + data.message);
                 }
             }
         }
         
         public static IEnumerator SendFailedBankInfo()
         {
             string uri = "https://admin.royalludo.international/player/payment/update?status=Failed&playerid=" + GameManager.Instance.UserID + "&orderId=" + dataresponse["txnId"] + "&referenceId=" +
                          dataresponse["txnRef"] + "&amount=" + GameManager.Instance.deposit_amount;

             // print("upi uri => " + uri);

             using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
             {
                 // Request and wait for the desired page.
                 UnityWebRequest www = UnityWebRequest.Get(uri);
                 yield return www.Send();
                 //  Debug.Log("results=======>" + www.downloadHandler.text);
                 dataresponse.Clear();
             }
         }

         private static int _orderId;
         private static int _transactionId;

         private void MakePayment()
         {
             var amount = _currentAmount +".00";
             var transactionID = Random.Range(10000,99999);
             var orderID = Random.Range(10000000, 99999999);

             _orderId = orderID;
             _transactionId = transactionID;
             
             
             print($"TransactionID is {transactionID}");
             
             if(Application.platform == RuntimePlatform.Android)
                 PluginInstance.Call("makePayment",amount, "royalludoint@ybl", "Royal Ludo","IAP",transactionID.ToString(),new TransactionResult());
         }
}
