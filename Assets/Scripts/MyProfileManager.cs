using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using UnityEngine.Networking;

public class MyProfileManager : MonoBehaviour
{
    public SocketIOComponent socket;
    public MenuManager menuManager;
    public UIInput inputUPI, inputUPIName;
    public UILabel bankinfo;
    public UIButton GotoKYC;
    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("REQ_UPI_RESULT", OnGetUPIResult);
    }
    private void OnDestroy()
    {
        socket.Off("REQ_UPI_RESULT", OnGetUPIResult);
    }
    private void OnEnable()
    {
        if (GameManager.Instance.UPIID != "")
            inputUPI.value = GameManager.Instance.UPIID;

        if (GameManager.Instance.UPIName != "")
            inputUPIName.value = GameManager.Instance.UPIName;

        bankinfo.text = GameManager.Instance.BankName;

        if (PlayerPrefs.HasKey("KYC_VERFIY") == true)
        {
            if(PlayerPrefs.GetString("KYC_VERFIY") == "REJECTED")
            {
                GotoKYC.enabled = true;
                GotoKYC.transform.Find("status").GetComponent<UILabel>().text = "GO TO KYC";
                GotoKYC.transform.GetComponent<UISprite>().color = new Color32(255,255,255,255);
            }
            else
            {
                GotoKYC.enabled = false;
                GotoKYC.transform.Find("status").GetComponent<UILabel>().text = PlayerPrefs.GetString("KYC_VERFIY");
                GotoKYC.transform.GetComponent<UISprite>().color = new Color32(255, 255, 255, 140);
            }            
        }
    }

    private void OnGetUPIResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            GameManager.Instance.UPIID = Global.JsonToString(evt.data.GetField("upi_id").ToString(), "\"");
            GameManager.Instance.UPIName = Global.JsonToString(evt.data.GetField("upi_name").ToString(), "\"");
            menuManager.On_MessagePanel("Your UPI ID updated successfully.");
        }
        else
        {
            menuManager.On_MessagePanel("Failed to Update your UPI ID\r\n Please try again later");
        }
    }

    public void Send_UPI_ID()
    {
        GameManager.Instance.UPIID = inputUPI.value;
        GameManager.Instance.UPIName = inputUPIName.value;
        if (GameManager.Instance.UPIID == "")
        {
            menuManager.On_MessagePanel("Please Input Your UPI ID.");
            return;
        }

        if (GameManager.Instance.UPIName == "")
        {
            menuManager.On_MessagePanel("Please Input Your UPI Name.");
            return;
        }

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("upi_id", GameManager.Instance.UPIID);
        data.Add("upi_name", GameManager.Instance.UPIName);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_UPI_ID", jdata);

        StartCoroutine(SendBankInfo());
    }

    public IEnumerator SendBankInfo()
    {
        //https://cic.ludomagic.in/cashfree/add_upi_beneficiary?playerid=822104483838&name=RajendraSah&upi=webplustechsolutions@ybl

        string uri = "https://cic.ludomagic.in/cashfree/add_upi_beneficiary?" + "playerid=" + GameManager.Instance.UserID + "&name=" + GameManager.Instance.UserName +
                            "&upi=" + GameManager.Instance.UPIID;

        print("upi uri => " + uri);

        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            UnityWebRequest www = UnityWebRequest.Get(uri);
            yield return www.Send();
            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
                // Show results as text
                Debug.Log(www.downloadHandler.text);
                byte[] results = www.downloadHandler.data;
            }
        }
    }

}
