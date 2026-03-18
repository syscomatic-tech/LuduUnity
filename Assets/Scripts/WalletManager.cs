using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using SimpleJSON;
using UnityEngine;
using SocketIO;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class WalletManager : MonoBehaviour
{
    public Text totalBalance, depositAmtText, totalwinsText, withdrawableAmt, totalWithdrawamount;
    public GameObject withdrawWindow;
    private SocketIOComponent socket;
    public MenuManager menuManager;
    public UILabel /*Withdrawable_Balance, UPI_ID,*/  TotalWins, Winnings;
    public Text ValueDesc;
    public Text UPI_ID, Withdrawable_Balance;
    public InputField InputBankID/*, InputWthAmount*/;
    public Text InputWthAmount;
    public GameObject upiChecked, bankChecked;
    public GameObject sendbutton, waitingmessage;

    [SerializeField] private GameObject loadingScreen;

    [FormerlySerializedAs("inputFieldFullName")]
    
    [Header("InputFields")]
    [SerializeField] private InputField inputFieldBankName;
    [SerializeField] private InputField inputFieldAccountHolderName;
    [SerializeField] private InputField inputFieldUpiId;
    [SerializeField] private InputField inputFieldIfsc;
    
    [Header("Texts")]
    [SerializeField] private Text depositText;
    [SerializeField] private Text totalWinningText;
    
    public enum TransactionType
    {
        BankMode,
        Upi,
        Paytm
    }

    public TransactionType transactionType;
    
    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("REQ_WITHDRAW_RESULT", OnGetWithdrawResult);

        // Amount (Min 100 - Max 9999)
        Invoke(nameof(SetMinMaxAmount),8f);
    }

    private void SetMinMaxAmount()
    {
        ValueDesc.text = "Amount (Min " + GameManager.Instance.MinWithdraw + " - Max " + GameManager.Instance.MaxWithdraw + ")";
    }

    private void OnDestroy()
    {
        socket.Off("REQ_WITHDRAW_RESULT", OnGetWithdrawResult);
    }

    private void OnEnable()
    {
        InputWthAmount.text = "";
        // if(InputBankID)
        //     InputBankID.text = GameManager.Instance.BankName;
        // upiChecked.SetActive(true);
        // bankChecked.SetActive(false);
    }

    private void Update()
    {
        // depositAmtText.text = GameManager.Instance.Added_Amount.ToString();
        // totalwinsText.text = GameManager.Instance.Winnings.ToString();
        //UPI_ID.text = GameManager.Instance.UPIID;
        
        // GameManager.Instance.UPIID = UPI_ID.text;  // For Testing.
        
        totalBalance.text = (GameManager.Instance.Points + GameManager.Instance.Ant).ToString(CultureInfo.InvariantCulture);
        //Withdrawable_Balance.text = "₹ " + GameManager.Instance.Ant.ToString();
        if (Withdrawable_Balance.text != "")
        {
            // GameManager.Instance.Ant = int.Parse(Withdrawable_Balance.text);
            // withdrawableAmt.text = Withdrawable_Balance.text;
            // totalWithdrawamount.text = withdrawableAmt.text;
        }
        
        totalwinsText.text = GameManager.Instance.Ant.ToString();
        depositText.text = GameManager.Instance.Added_Amount.ToString();
    }


    private void OnGetWithdrawResult(SocketIOEvent evt)
    {
        loadingScreen.SetActive(false);
        var result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        
        if (result == "success")
        {
            finalNoticePanel.ShowMessagePanel("Withdraw Request Successfully Sent");
            GameManager.Instance.Ant -= int.Parse(InputWthAmount.text);
            UserDataUpdater.Instance.UpdateUserInfo();
            // gameObject.SetActive(false);
            TotalWins.text = (GameManager.Instance.Points - int.Parse(InputWthAmount.text)).ToString();
            Withdrawable_Balance.text = Winnings.text = (GameManager.Instance.Ant - int.Parse(InputWthAmount.text)).ToString();
        }
        else
        {
            noticePanel.ShowMessagePanel("Not enough coins");
        }
    }

    public void On_AddCash()
    {

    }

    void SetActiveWindow()
    {
        withdrawWindow.SetActive(true);
    }

    [SerializeField] private NoticePanel noticePanel;
    [SerializeField] private NoticePanel finalNoticePanel;
    public void Request_Withdraw()
    {
        if(_withdrawRequestSent)
            return;
        
        if (UPI_ID.text == "" && transactionType == TransactionType.Upi)
        {
            noticePanel.ShowMessagePanel("Please Check UPI ID or Bank ID again.");
            return;
        }

        if (InputBankID.text == "" && transactionType == TransactionType.BankMode)
        {
            noticePanel.ShowMessagePanel("Please Check UPI ID or Bank ID again.");
            return;
        }

        if (InputWthAmount.text == "")
        {
            noticePanel.ShowMessagePanel("Please Input Withdraw Amount.");
            return;
        }
        if (int.Parse(InputWthAmount.text) < GameManager.Instance.MinWithdraw)
        {
            noticePanel.ShowMessagePanel("Min Withdraw Amount is " + GameManager.Instance.MinWithdraw);
            return;
        }
        if (int.Parse(InputWthAmount.text) > GameManager.Instance.MaxWithdraw)
        {
            noticePanel.ShowMessagePanel("Max Withdraw Amount is " + GameManager.Instance.MaxWithdraw);
            return;
        }
        if (int.Parse(InputWthAmount.text) > GameManager.Instance.Ant)
        {
            noticePanel.ShowMessagePanel("Not enough coins.");
            return;
        }

        loadingScreen.SetActive(true);

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("amount", InputWthAmount.text);

        if (transactionType is TransactionType.Upi or TransactionType.Paytm)
        {
            GameManager.Instance.UPIID = UPI_ID.text;
            data.Add("upi_id", GameManager.Instance.UPIID);
            data.Add("bank_id", "");
        }
        else
        {
            GameManager.Instance.BankID = InputBankID.text;
            data.Add("upi_id", "");
            data.Add("bank_id", InputBankID.text);
        }

        JSONObject jdata = new JSONObject(data);
        // socket.Emit("REQ_WITHDRAW", jdata);

        StartCoroutine(SendRequestWithdrawInfo(InputWthAmount.text, transactionType));

        withdrawWindow.SetActive(false);
        
        _withdrawRequestSent = true;
        
        Invoke(nameof(ResetWithDrawRequestSent),2f);
    }

    private bool _withdrawRequestSent;

    private void ResetWithDrawRequestSent()
    {
        _withdrawRequestSent = false;
    }

    public IEnumerator SendRequestWithdrawInfo(string amount, TransactionType requestTransactionType)
    {

        if (requestTransactionType == TransactionType.BankMode)
        {
            var bankName = inputFieldBankName.text;
            var accountNumber = inputFieldUpiId.text;
            var ifscCode = inputFieldIfsc.text;
            var accountHolderName = inputFieldAccountHolderName.text;

            GameManager.Instance.BankName = bankName;
            GameManager.Instance.BankID = accountNumber;
            GameManager.Instance.IFSC = ifscCode;
            GameManager.Instance.AccHolder = accountHolderName;
        }
     

        // string uri = "";
        // if (requestTransactionType == TransactionType.BankMode)
        //     uri = "https://achibate.com/ludowarriors/cashfree/transfer_balance?" + "playerid=" +
        //           GameManager.Instance.UserID
        //           + "&amount=" + amount + "&transfermode=" + $"&acc_number={GameManager.Instance.BankID}" +
        //           $"&ifsc={GameManager.Instance.IFSC}"
        //           + $"&acc_holder={GameManager.Instance.AccHolder}" + $"&bank_name={GameManager.Instance.BankName}";
        // else
        //     uri = "https://achibate.com/ludowarriors/cashfree/transfer_balance?" + "playerid=" 
        //        + GameManager.Instance.UserID  + $"&upiid={GameManager.Instance.UPIID}"+ "&amount=" + amount + "&transfermode=upi";


        // print("Withdraw uri is " + uri);
        
        var amountToDeduct = int.Parse(amount);
                
        // GameManager.Instance.Points -= amountToDeduct;
        // GameManager.Instance.Ant -= amountToDeduct;
                
        var data = new Dictionary<string, string>();

        data.Add("userid",GameManager.Instance.UserID);
        
        if (transactionType == TransactionType.BankMode)
        {
            data.Add("method","bankmode");
            data.Add("amount",amount);
            data.Add("bank_id", GameManager.Instance.BankID);
            data.Add("ifsc",GameManager.Instance.IFSC);
            data.Add("bank_name",GameManager.Instance.BankName);
            data.Add("acc_holder",GameManager.Instance.AccHolder);
            data.Add("upi_id", "");
        }
        else if(transactionType == TransactionType.Upi)
        {
            data.Add("method","upi");
            data.Add("amount",amount);
            data.Add("upi_id", GameManager.Instance.UPIID);
            data.Add("bank_id", "");
            data.Add("ifsc","");
            data.Add("bank_name","");
            data.Add("acc_holder","");
        }
        else if(transactionType == TransactionType.Paytm)
        {
            data.Add("method","paytm");
            data.Add("amount",amount);
            data.Add("upi_id", GameManager.Instance.UPIID);
            data.Add("bank_id", "");
            data.Add("ifsc","");
            data.Add("bank_name","");
            data.Add("acc_holder","");
        }
        
                
        var jsonData = new JSONObject(data);
        
        print($"Json Data is {jsonData.ToString()}");
                
        socket.Emit("REQ_WITHDRAW",jsonData);
        
     
        
        // var www = UnityWebRequest.Get(uri);
        
        // yield return www.SendWebRequest();
        //
        // if (www.error != null)
        // {
        //     Debug.Log("WithDraw error is " + www.error);
        //     loadingScreen.SetActive(false);
        //
        //     sendbutton.SetActive(true);
        //     noticePanel.ShowMessagePanel("Something Is Wrong !");
        //
        //     Debug.Log("WithDraw failed " + www.downloadHandler.text);
        // }
        // else
        // {
        //     var message = JSON.Parse(www.downloadHandler.text)["message"];
        //     
        //     Debug.Log("WithDraw Result" +www.downloadHandler.text);
        //     
        //     loadingScreen.SetActive(false);
        //     sendbutton.SetActive(true);
        //     
        //     noticePanel.ShowMessagePanel(message);

            // if (message == "Withdraw Success")
            // {
            
            // }
            
        // }

        yield return null;
    }
    

    public void Off_Panel(GameObject currentPanel)
    {
        currentPanel.SetActive(false);
    }


    public void Select_BankMode()
    {
        // transactionType = TransactionType.BankMode;
        upiChecked.SetActive(false);
        bankChecked.SetActive(true);
    }

    public void Select_UPI()
    {
        // transactionType = tra;
        upiChecked.SetActive(true);
        bankChecked.SetActive(false);
    }

}
