using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    public Text customValue;
    public GameObject BuyBtn;
    public MenuManager menuManager;
    public UIInput deposit;
    [SerializeField]
    private BrowserOpener browserOpener;

    ////public string[] parmasData = new string[4];
    Dictionary<string, string> dataresponse = new Dictionary<string, string>();
    // const string Toastnaame = "android.widget.Toast";

    // AndroidJavaClass unityClass;
    // AndroidJavaObject unityAcitvity;
    // AndroidJavaObject PluginInstance;


    const string pluginName = "in.vipsgrow.unity.MyPlugin";

    class AlertViewCallback : AndroidJavaProxy
    {
        private System.Action<int> alertHandler;
        public AlertViewCallback(System.Action<int> alertHandlerIn) : base(pluginName + "$AlertViewCallBack")
        {
            alertHandler = alertHandlerIn;
        }

        public void onButtonTaped(int index)
        {
            Debug.Log("Button tapped: " + index);
            if (alertHandler != null)
                alertHandler(index);

        }
    }


    class ShareImageCallBack : AndroidJavaProxy
    {
        private System.Action<string> shareHandler;
        public ShareImageCallBack(System.Action<string> shareHandlerIn) : base(pluginName + "$ShareImageCallBack")
        {
            shareHandler = shareHandlerIn;
        }

        public void onShareComplete(string result)
        {
            Debug.Log("Button tapped: " + result);
            isSharingScreenshot = false;
            if (shareHandler != null)
                shareHandler(result);
        }
    }

    static AndroidJavaClass _pluginClass;
    static AndroidJavaObject _pluginInstance;
    static bool isSharingScreenshot;


    public static AndroidJavaClass PluginClass
    {
        get
        {
            if (_pluginClass == null)
            {
                _pluginClass = new AndroidJavaClass(pluginName);
                AndroidJavaClass playerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject activity = playerClass.GetStatic<AndroidJavaObject>("currentActivity");
                _pluginClass.SetStatic<AndroidJavaObject>("mainActivity", activity);
            }
            return _pluginClass;
        }
    }

    public void PayOnline()
    {
        string paymentURL = GameManager.Instance.PurchaseLink +
                           "amount=" + GameManager.Instance.deposit_amount +
                           "&name=" + GameManager.Instance.UserName +
                           "&phone=" + "+91" + GameManager.Instance.UserPhone +
                           "&userid=" + GameManager.Instance.UserID;

        print("payment URL :  \r\n" + paymentURL);
        browserOpener.OnButtonClicked(paymentURL);
    }


    public static AndroidJavaObject PluginInstance
    {
        get
        {
            if (_pluginInstance == null)
            {
                _pluginInstance = PluginClass.CallStatic<AndroidJavaObject>("getInstance");
            }
            return _pluginInstance;
        }
    }


    void Start()
    {
        browserOpener = GameObject.Find("BrowserOpener").GetComponent<BrowserOpener>();
        //UIEventListener.Get(BuyBtn).onClick += OnButtonClickActive;        
        //InitilizePlugin("in.vipsgrow.toast.PluginInstance");
        // PluginInstance =  new AndroidJavaObject("in.vipsgrow.newplugin.PluginActivity");       

        //string res = "txnId=YBLd0fb16fd285c40e0917d6067b080f422&txnRef=785468405&Status=Success&responseCode=00";
        // string[] splitarray = result.Split("&");
        //             for(int i = 0; i < splitarray.Length; i++){
        //                 string[] paramsdata = splitarray[i].Split("=");
        //                 string key = paramsdata[0];
        //                 dataresponse.Add(key, paramsdata[1]);
        //             }
        //             Debug.Log("split data status: "+dataresponse["Status"]);
        //             string msg = "Transaction has been Failed";
        //             if( dataresponse["Status"] == "Success"){
        //                 msg = "Transaction has been Success";
        //                 Debug.Log("split data res: "+dataresponse["txnId"]);
        //                 Debug.Log("split data res: "+dataresponse["txnRef"]);

        //                 StartCoroutine(SendBankInfo());
        //             }
    }
    public void OnButtonClickActive(GameObject panel)
    {
      
        if (deposit.value.Length > 1)
        {
            GameManager.Instance.deposit_amount = deposit.value;
           // print("data1 ---- " + GameManager.Instance.deposit_amount);
         //   print("data2 ---- " + deposit.value);
            panel.SetActive(true);
            //Application.OpenURL(paymentURL);
        }
        else
        {
           menuManager.On_MessagePanel("Please Add Minimum 10 Rupees");
        }

    }


    // double getElapsedTime(){
    //     if(Application.platform == RuntimePlatform.Android)
    //         return PluginInstance.Call<double>("getElepasedTime");
    //     Debug.LogWarning("Wrong platform");
    //     return 0;
    // }

    void showAlerDialog(String[] strings, System.Action<int> handler = null)
    {
        if (strings.Length < 3)
        {
            Debug.LogError("AlertView require at leaset 3 strings");
            return;
        }

        if (Application.platform == RuntimePlatform.Android)
            PluginInstance.Call("showAlertView", new object[] { strings, new AlertViewCallback(handler) });
        else
            Debug.LogWarning("Alert view not supported on this platform");
    }

    public void OnUPIbuttonClick()
    {
        ShareScreenShot(GameManager.Instance.deposit_amount, delegate_ShareSS);
    }


    private void delegate_ShareSS(string result)
    {
            // Success/Failed

            string[] splitarray = result.Split("&");
            for (int i = 0; i < splitarray.Length; i++)
            {
                string[] paramsdata = splitarray[i].Split("=");
                string key = paramsdata[0];
                dataresponse.Add(key, paramsdata[1]);
            }
            // Debug.Log("split data status: " + dataresponse["Status"]);
            string msg = "Transaction has been Failed";
            if (dataresponse["Status"].ToLower() == "success")
            {
                msg = "Transaction has been Success";
                GameManager.Instance.Points += int.Parse(GameManager.Instance.deposit_amount);
                //  Debug.Log("split data res: " + dataresponse["txnId"]);
                //  Debug.Log("split data res: " + dataresponse["txnRef"]);
                StartCoroutine(SendBankInfo());
            }
            else
            {
                msg = "Transaction has been Failed";
                // Debug.Log("split data res: " + dataresponse["txnId"]);
                //  Debug.Log("split data res: " + dataresponse["txnRef"]);
                StartCoroutine(SendFailedBankInfo());
            }

            showAlerDialog(new string[]{ "Transaction Complete ",  "OK"});            
    }
    public IEnumerator SendBankInfo()
    {

        string uri = "https://admin.royalludo.international/player/payment/update?status=" + dataresponse["Status"].ToLower() +
                "&playerid=" + GameManager.Instance.UserID + "&orderId=" + dataresponse["txnId"] + "&referenceId=" + 
                dataresponse["txnRef"] + "&amount=" + GameManager.Instance.deposit_amount;

       // print("upi uri => " + uri);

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
              //  menuManager.On_MessagePanel("Something Is Wrong");
            }
            else
            {
              //  menuManager.On_MessagePanel("Payment Success");
                //// Show results as text
                Debug.Log("results=======>" + www.downloadHandler.text);
                
                var results = www.downloadHandler.text;
                Massege data = JsonUtility.FromJson<Massege>(results);
                Debug.Log("results=======>" + data.message);
                if (data.message == "Failed")
                {
                    menuManager.On_MessagePanel("Payment Failed");
                }
                else
                {
                    menuManager.On_MessagePanel("Payment Success");
                }

            }
        }
    }

    public IEnumerator SendFailedBankInfo()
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
            //if (www.isNetworkError)
            //{
            //    Debug.Log(www.error);
            //    menuManager.On_MessagePanel("Something Is Wrong");
            //}
            //else
            //{
            //    menuManager.On_MessagePanel("Payment Failed");

            //}
        }
    }


    public void ShareScreenShot(string caption, Action<string> shareComplete)
    {
        if (isSharingScreenshot)
        {
            Debug.LogError("Already sharing screen shot aborting");
        }
        isSharingScreenshot = true;
        StartCoroutine(Wait(caption, shareComplete));
    }

    IEnumerator Wait(string caption, Action<string> shareComplete)
    {
        yield return new WaitForEndOfFrame();

        // string imagePNG = "cashfreewebplust@yesbank";
        // string imagePNG = "9304538240.ibz@icici";
        string imagePNG = "royalludoint@ybl";
        //  Debug.Log("UPI: " + imagePNG);
        if (Application.platform == RuntimePlatform.Android)
        {
            PluginInstance.Call("shareImage",
                new object[] { imagePNG, caption, new ShareImageCallBack(shareComplete) });
        }
    }
}

public class Massege
{
    public string message;
}
