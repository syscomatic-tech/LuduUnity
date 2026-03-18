using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using UnityEngine.Networking;

public class BankManager : MonoBehaviour
{
    private SocketIOComponent socket;
    public UIInput inputAccHolder, inputBank, inputAccNum, IFSC;
    public MenuManager menuManager;
    public UILabel lbBankName;
    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        menuManager = GameObject.Find("Camera").GetComponent<MenuManager>();
        socket.On("REQ_UPDATE_BANKINFO_RESULT", OnGetUpdateBankInfoResult);        
    }

    private void OnEnable()
    {
        inputAccHolder.value = GameManager.Instance.AccHolder;
        inputAccNum.value = GameManager.Instance.AccName;
        IFSC.value = GameManager.Instance.IFSC;
        inputBank.value = GameManager.Instance.BankName;
    }


    private void OnDestroy()
    {
        socket.Off("REQ_UPDATE_BANKINFO_RESULT", OnGetUpdateBankInfoResult);
    }

    private void OnGetUpdateBankInfoResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if(result == "success")
        {
            menuManager.On_MessagePanel("BankInfo Updated Successfully !");
        }
        else
        {
            menuManager.On_MessagePanel(" Failed ");
        }
    }

    public void Submit_BankInfo()
    {
        if(inputAccHolder.value == "" || inputBank.value == "" || inputAccNum.value == "" || IFSC.value == "")
        {
            menuManager.On_MessagePanel("Please Check the Input Field Again");
            return;
        }

        GameManager.Instance.AccHolder = inputAccHolder.value;
        GameManager.Instance.AccName = inputAccNum.value;
        GameManager.Instance.IFSC = IFSC.value;
        GameManager.Instance.BankName = inputBank.value;
        lbBankName.text = inputBank.value;

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("acc_holder", inputAccHolder.value);
        data.Add("bank_name", inputBank.value);
        data.Add("acc_num", inputAccNum.value);
        data.Add("ifsc", IFSC.value);
        socket.Emit("REQ_BANK_INFO", new JSONObject(data));

        StartCoroutine(SendBankInfo());
    }

    public IEnumerator SendBankInfo()
    {
        //https://cic.ludomagic.in/cashfree/add_beneficiary?
        //                          playerid=822104483838&name=RajendraSah&account=31175495505&ifsc=SBIN0006017&bankname=StateIndia

        string uri = "https://cic.ludomagic.in/cashfree/add_beneficiary?" + "playerid=" + GameManager.Instance.UserID + "&name=" + GameManager.Instance.UserName +
                            "&account=" + GameManager.Instance.AccName + "&ifsc=" + GameManager.Instance.IFSC + "&bankname=" + GameManager.Instance.BankName;

        print("bank uri => " + uri);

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
