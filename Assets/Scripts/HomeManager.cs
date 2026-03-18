using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using System.Threading.Tasks;
using Sentry;
using Random = UnityEngine.Random; // On the top of the script


public class HomeManager : MonoBehaviour
{
    private MenuManager menuManager;
    private GameObject loading;
    public GameObject WalletPanel;
    public BrowserOpener browserOpener;
    private SocketIOComponent socket;
    public Transform TransactionTF;
    public GameObject TransItem;
    public GameObject shopPanel;
    public GameObject updateAppPopup;
    public MultiplayerModeSettings mpModeSetting;
    public Sorter sorter;

    public GameObject ScrollView;

    [SerializeField] private UILabel twoPlayersOnlineText;
    [SerializeField] private UILabel fourPlayersOnlineText;
    [SerializeField] private UILabel quickLudoPlayersOnlineText;

    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();
        //menuManager = transform.parent.GetComponent<MenuManager>();
        //loading = transform.Find("Loading").gameObject;
     //   socket.On("REQ_WALLET_HISTORIES",OnGetTransactionHistory);
        socket.On("REQ_WALLET_HIS_RESULT", OnGetTransactionHistory);
            //socket.On("REQ_CHECK_KYC_RESULT", OnGetCheckKYCResult);        
        //socket.On("REQ_COIN_RESULT", OnGetCoinsResult);
        socket.On("REQ_IMAGE_LINK_RESULT", OnGetImageLinkResult);
        socket.On("REQ_UPDATEPLAYERS_RESULT", OnUpdatePlayersResult);
        //socket.On("REQ_OFFER_AMOUNT_RESULT", OnGetOfferResult);
        Get_TransactionHistory();
        
        Invoke(nameof(UpdateOnlinePlayers),2);
        SentrySdk.CaptureMessage("Test event");
    }

    private bool _isBotChecked;
    
    private int randomNumberTwoPlayers;
    private int randomNumberFourPlayers;
    private int randomNumberQuickLudoPlayers;

    private void OnUpdatePlayersResult(SocketIOEvent obj)
    {
        // if (_isBotChecked == false)
        // {
        //     _isBotChecked = true;
        //     if (GameManager.Instance.EnableBot == 1)
        //     {
        //         randomNumberFourPlayers = Random.Range(5,20);
        //         randomNumberQuickLudoPlayers = Random.Range(5, 20);
        //     }
        // }
            if(randomNumberTwoPlayers == 0)
                randomNumberTwoPlayers = Random.Range(4,9);

        var extraBots = GameManager.Instance.EnableBot == 1 ? randomNumberTwoPlayers : 0;
        var twoPlayersOnline = int.Parse(obj.data.GetField("twoPlayersOnline").ToString()) + extraBots;
        // var fourPlayersOnline = int.Parse(obj.data.GetField("fourPlayersOnline").ToString()) + randomNumberFourPlayers;
         var quickLudoPlayersOnline = int.Parse(obj.data.GetField("quickLudoPlayersOnline").ToString());
       
        twoPlayersOnlineText.text = "Players " + twoPlayersOnline;
        // fourPlayersOnlineText.text = "Players " + fourPlayersOnline;
         quickLudoPlayersOnlineText.text = "Players " + quickLudoPlayersOnline;
    }

    private async void UpdateOnlinePlayers()
    {
        socket.Emit("REQ_UPDATEPLAYERS");
        await Task.Delay(5000);
        UpdateOnlinePlayers();
    }


    private void Awake()
    {
        Invoke("CheckKYC", 1.0f);
        //Invoke("Delay_GetTransaction", 1.5f);
        InvokeRepeating("GET_COINS", 0.5f, 5f);
    }


    private void OnDestroy()
    {
        socket.Off("REQ_WALLET_HIS_RESULT", OnGetTransactionHistory);
        socket.Off("REQ_CHECK_KYC_RESULT", OnGetCheckKYCResult);
        socket.Off("REQ_COIN_RESULT", OnGetCoinsResult);
        socket.Off("REQ_IMAGE_LINK_RESULT", OnGetImageLinkResult);
        socket.Off("REQ_OFFER_AMOUNT_RESULT", OnGetOfferResult);
    }

    private void GET_COINS()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        JSONObject jdata = new JSONObject(data);
        socket.Emit("REQ_GET_COINS", jdata);
    }

    private void OnGetCoinsResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            GameManager.Instance.Points = int.Parse(Global.JsonToString(evt.data.GetField("points").ToString(), "\""));
            GameManager.Instance.Ant = int.Parse(Global.JsonToString(evt.data.GetField("winning_amount").ToString(), "\""));
        }
    }


    public void HandleCloseSlider()
    {
        print("Clicking");
        ScrollView.SetActive(false);
    }
    private void OnGetCheckKYCResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            string status = Global.JsonToString(evt.data.GetField("status").ToString(), "\"");            
            switch (status)
            {
                case "0":
                    PlayerPrefs.SetString("KYC_VERFIY", "PENDING");
                    break;
                case "1":
                    PlayerPrefs.SetString("KYC_VERFIY", "SUCCESS");
                    break;
                case "2":
                    PlayerPrefs.SetString("KYC_VERFIY", "REJECTED");
                    break;
            }
        }
    }

    private void CheckKYC()
    {
        //if (PlayerPrefs.HasKey("KYC_VERFIY"))
        //    return;

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        JSONObject jdata = new JSONObject(data);

        socket.Emit("REQ_CHECK_KYC", jdata);
        socket.Emit("REQ_GET_IMAGE_ADMOB");
        socket.Emit("REQ_GET_OFFER_AMOUNT");


        updateAppPopup.SetActive(Math.Abs(GameManager.Instance.AppVersion - float.Parse(Application.version)) > 0.0001f);
    }

    public void RedirectWebsite()
    {
        Debug.Log("Opemn Website URL sdfsf sfs f" + GameManager.Instance.WebsiteURL);
        string weburl = "https://nodewaptechnology.com/";
        browserOpener.OnButtonClicked(weburl);
    }

    public void OnAppUpdateButtonClicked()
    {
        print($"Website Url is {GameManager.Instance.WebsiteURL}");
        // InAppBrowser.OpenURL(GameManager.Instance.WebsiteURL);
        Application.OpenURL(GameManager.Instance.WebsiteURL);
    }

    public GameObject imageAdmobItem;
    public Transform transImgAd;
    public GameObject closeButton;
    private void OnGetImageLinkResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            int count = int.Parse(evt.data.GetField("length").ToString());
            for (int i = 0; i < count; i++)
            {
                GameObject Temp = Instantiate(imageAdmobItem, transImgAd);
                closeButton.SetActive(true);
                Temp.name = i.ToString();
                string imagelink = Global.JsonToString(evt.data.GetField("imglinks")[i]["img"].ToString(), "\"");
                string imageopenlink = Global.JsonToString(evt.data.GetField("imglinks")[i]["imglinks"].ToString(), "\"");
                Temp.GetComponent<ImgUrlLink>().UrlLink = imageopenlink;
           //     Debug.Log(imageopenlink);
           
                StartCoroutine(LoadFromUrl(imagelink, Temp));
            }
            transImgAd.GetComponent<UIGrid>().enabled = true;
        }
    }

    public Transform OfferTrans;
    public GameObject OfferItem;
    private void OnGetOfferResult(SocketIOEvent evt)
    {
        int count = int.Parse(evt.data.GetField("length").ToString());
        for (int i = 0; i < count; i++)
        {
            
            GameObject Temp = Instantiate(OfferItem, OfferTrans);
            Temp.name = i.ToString();
            Temp.GetComponent<OfferItem>().bid_value.text =
                Global.JsonToString(evt.data.GetField("OfferAmount")[i]["bid_value"].ToString(), "\"");
            Temp.GetComponent<OfferItem>().extra_amount.text =
                Global.JsonToString(evt.data.GetField("OfferAmount")[i]["extra_amount"].ToString(), "\"");
        }

    }

    IEnumerator LoadFromUrl(string paramURL, GameObject imgObj)
    {
        WWW url = new WWW(paramURL);
        Texture2D textFb2 = new Texture2D(1,1);
        yield return url;
        url.LoadImageIntoTexture(textFb2);

        // imgObj.GetComponent<UITexture>().mainTexture = textFb2;
        imgObj.GetComponent<UITexture>().mainTexture = textFb2;
    }



    private void OnGetTransactionHistory(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        int count = evt.data.GetField("withdraws").Count;
        if (result == "success")
        {
            print($"Wallet Data is {evt.data}");
            if (TransactionTF.childCount > 0)
                for (int i = 0; i < TransactionTF.childCount; i++)
                    Destroy(TransactionTF.GetChild(i).gameObject);
            if (evt.data.GetField("withdraw_length"))
            {
                var withdrawHistoryCount = int.Parse(evt.data.GetField("withdraw_length").ToString());
                if (withdrawHistoryCount > 0)
                {
                    if (evt.data.GetField("withdraws"))
                    {
                        for (var i = 0; i < count; i++)
                        {
                            var transactionID = evt.data.GetField("withdraws")[i]["transactionId"];
                            var transactionItem = Instantiate(TransItem, TransactionTF);
                            var transactionStatus = int.Parse(evt.data.GetField("withdraws")[i]["withdraw_status"].ToString()
                                .Replace("\"", ""));

                            var transactionStatusInText = transactionStatus switch
                            {
                                0 => "Pending",
                                1 => "Success",
                                2 => "Failed",
                                _ => ""
                            };

                            transactionItem.name = i.ToString();
                            
                            
                            transactionItem.transform.Find("parent").Find("Items").Find("title").GetComponent<UILabel>().text = "Withdraw";
                            transactionItem.transform.Find("parent").Find("Items").Find("playmode").GetComponent<UILabel>().text = "transaction";
                            transactionItem.transform.Find("parent").Find("on").Find("DepTitle").GetComponent<UILabel>().text = "WithDraw from Account.";
                            transactionItem.transform.Find("parent").Find("on").Find("TransactionID").Find("Id").GetComponent<UILabel>().text = transactionID.ToString();
                            transactionItem.transform.Find("parent").Find("on").Find("Status").GetComponent<UILabel>().text = transactionStatusInText;
                            
                            if (evt.data.GetField("withdraws")[i]["amount"])
                            {
                                transactionItem.transform.Find("parent").Find("Items").Find("value").GetComponent<UILabel>().text = "- ₹ " + evt.data.GetField("withdraws")[i]["amount"].ToString();
                                transactionItem.transform.Find("parent").Find("on").Find("DepTitle").Find("value").GetComponent<UILabel>().text = evt.data.GetField("withdraws")[i]["amount"].ToString();
                            }
                            
                            if (evt.data.GetField("withdraws")[i]["created_at"])
                            {
                                var dataArr = ParseDate(Global.JsonToString(evt.data.GetField("withdraws")[i]["created_at"].ToString(), "\""));
                                var strDate = Global.JsonToString(evt.data.GetField("withdraws")[i]["created_at"].ToString(), "\"");
                                var timeStatus = dataArr[5]=="PM" ? 12 : 0;
                                
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("date").GetComponent<UILabel>().text = "" + dataArr[2];
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("month").GetComponent<UILabel>().text = "" + dataArr[1].Substring(0, 3);
                                transactionItem.transform.Find("parent").Find("Items").Find("Time").Find("time").GetComponent<UILabel>().text = "" + dataArr[4];
                                transactionItem.GetComponent<TransactionItem>().GetDate(int.Parse(dataArr[2]), dataArr[1], (int.Parse(dataArr[4].Split(':')[0])+timeStatus) * 60 + int.Parse(dataArr[4].Split(':')[1] ), int.Parse(strDate.Split(' ')[3]));
                            }
                        }
                    }
                }
            }
            
            // To Hide Game History and Deposites.
/*
            if (evt.data.GetField("deposit_length"))
            {
                var depositCount = int.Parse(evt.data.GetField("deposit_length").ToString());
                if (depositCount > 0)
                {

                    if (evt.data.GetField("deposits"))
                    {
                        for (int e = 0; e < depositCount; e++)
                        {
                            var transactionItem = Instantiate(TransItem, TransactionTF); 
                            transactionItem.name = e.ToString(); 
                            transactionItem.transform.Find("parent").Find("Items").Find("title").GetComponent<UILabel>().text = "Deposit"; 
                            transactionItem.transform.Find("parent").Find("Items").Find("playmode").GetComponent<UILabel>().text = "transaction";
                            transactionItem.transform.Find("parent").Find("on").Find("DepTitle").GetComponent<UILabel>().text = "Credited to Account.";

                            if (evt.data.GetField("deposits")[e]["amount"])
                            {
                                transactionItem.transform.Find("parent").Find("Items").Find("value").GetComponent<UILabel>().text = "+ ₹ " + evt.data.GetField("deposits")[e]["amount"].ToString();
                                transactionItem.transform.Find("parent").Find("on").Find("DepTitle").Find("value").GetComponent<UILabel>().text = evt.data.GetField("deposits")[e]["amount"].ToString();
                            }

                            if (evt.data.GetField("deposits")[e]["created_at"])
                            {
                                var dataAr = ParseDate(Global.JsonToString(evt.data.GetField("deposits")[e]["created_at"].ToString(), "\""));
                                var strDate = Global.JsonToString(evt.data.GetField("deposits")[e]["created_at"].ToString(), "\"");
                                var timeStatus = dataAr[5]=="PM" ? 12 : 0;
                                
                                print($"Deposite data date is {strDate}");
                                print($"Deposite data timeStatus is {strDate}");
                                
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("date").GetComponent<UILabel>().text = "" + dataAr[2]; 
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("month").GetComponent<UILabel>().text = "" + dataAr[1]; 
                                transactionItem.transform.Find("parent").Find("Items").Find("Time").Find("time").GetComponent<UILabel>().text = "" + dataAr[4];
                                transactionItem.GetComponent<TransactionItem>().GetDate(int.Parse(dataAr[2]), dataAr[1], (int.Parse(dataAr[4].Split(':')[0])+timeStatus) * 60 + int.Parse(dataAr[4].Split(':')[1]), int.Parse(strDate.Split(' ')[3]));
                            }

                        }
                    }
                }
            }

            if (evt.data.GetField("gamehistory_length"))
            {
                var gameHistoryCount = int.Parse(evt.data.GetField("gamehistory_length").ToString());
                
                if (gameHistoryCount> 0)
                {
                    if (evt.data.GetField("gamehistory"))
                    {
                        for (int r = 0; r < gameHistoryCount; r++)
                        {
                            var transactionItem = Instantiate(TransItem, TransactionTF);
                            transactionItem.name = r.ToString();
                    
                            transactionItem.transform.Find("parent").Find("Items").Find("title").GetComponent<UILabel>().text = "Entry Fees";

                            if (evt.data.GetField("gamehistory")[r]["game_status"])
                            {
                                var gameStatus = evt.data.GetField("gamehistory")[r]["game_status"].ToString().Replace("\"","");
                                
                                if (gameStatus == "Win")
                                {
                                    transactionItem.transform.Find("parent").Find("on").Find("DepTitle").GetComponent<UILabel>().text = "Credited to Winnings";
                                }
                                else
                                {
                                    transactionItem.transform.Find("parent").Find("on").Find("DepTitle").GetComponent<UILabel>().text = "Debited from Account.";
                                }
                                transactionItem.transform.Find("parent").Find("Items").Find("playmode").GetComponent<UILabel>().text = evt.data.GetField("gamehistory")[r]["game_status"].ToString();

                                if (evt.data.GetField("gamehistory")[r]["stake_money"])
                                {
                                    var stackMoney = float.Parse(Global.JsonToString(evt.data.GetField("gamehistory")[r]["stake_money"].ToString(),"\""));
                                    var winMoney = float.Parse(Global.JsonToString(evt.data.GetField("gamehistory")[r]["win_money"].ToString(),"\""));
                                    var profit = winMoney - stackMoney;
                                    
                                    transactionItem.transform.Find("parent").Find("Items").Find("value").GetComponent<UILabel>().text = (gameStatus == "Win" ? "+":"-" + " ₹ ") + profit.ToString().Replace("-","");
                                    transactionItem.transform.Find("parent").Find("on").Find("DepTitle").Find("value").GetComponent<UILabel>().text = profit.ToString().Replace("-","");
                                    transactionItem.transform.Find("parent").Find("on").Find("TmtTitle").gameObject.SetActive(true);
                                }
                            }
                            
                            if (evt.data.GetField("gamehistory")[r]["tournament_id"])
                            {
                                var tournamentId = evt.data.GetField("gamehistory")[r]["tournament_id"].ToString();
                                if (tournamentId != null)
                                {
                                    transactionItem.transform.Find("parent").Find("on").Find("TmtTitle").Find("TmentID").GetComponent<UILabel>().text = evt.data.GetField("gamehistory")[r]["tournament_id"].ToString();
                                }
                            }

                            if (evt.data.GetField("gamehistory")[r]["playing_time"])
                            {
                                var dataAr = ParseDate(Global.JsonToString(evt.data.GetField("gamehistory")[r]["playing_time"].ToString(), "\""));
                                var strDate = Global.JsonToString(evt.data.GetField("gamehistory")[r]["playing_time"].ToString(), "\"");
                                var timeStatus = dataAr[5]=="PM" ? 12 : 0;
                                
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("date").GetComponent<UILabel>().text = "" + dataAr[2]; 
                                transactionItem.transform.Find("parent").Find("Items").Find("MonthDate").Find("month").GetComponent<UILabel>().text = "" + dataAr[1]; 
                                transactionItem.transform.Find("parent").Find("Items").Find("Time").Find("time").GetComponent<UILabel>().text = "" + dataAr[4];
                                transactionItem.GetComponent<TransactionItem>().GetDate(int.Parse(dataAr[2]), dataAr[1], (int.Parse(dataAr[4].Split(':')[0])+timeStatus) * 60 + int.Parse(dataAr[4].Split(':')[1]), int.Parse(strDate.Split(' ')[3]));
                            }
                        }
                    }
                }
            }
*/
            TransactionTF.GetComponent<UIGrid>().enabled = true;
            sorter.Invoke(nameof(Sorter.Sort), 0f);
            
            Invoke(nameof(ResetScrollBar),1f);
            // ResetScrollBar();
        }
    }

    private void ResetScrollBar()
    {
        TransactionTF.GetComponent<UIGrid>().enabled = true;
        TransactionTF.transform.parent.GetComponent<UIScrollView>().ResetPosition();
    }

    private string[] ParseDate(string strDate)
    {
        //"Wednesday September 22nd 2021 3:57:51 AM"
       // print(strDate + " " );
        string[] s = strDate.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        s[1] = s[1].Substring(0, 3);
        s[2] = s[2].Replace("rd", "");
        s[2] = s[2].Replace("nd", "");
        s[2] = s[2].Replace("st", "");
        s[2] = s[2].Replace("th", "");
        return s;
    }
    
    private void Delay_GetTransaction()
    {
        Get_TransactionHistory();
    }
    

    public void Get_TransactionHistory()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        JSONObject jdata = new JSONObject(data);
     //   socket.Emit("REQ_WALLET_HIS_RESULT",jdata);
        socket.Emit("REQ_WALLET_HISTORIES", jdata);
    }
    private void OnEnable()
    {
        //GameManager.Instance.RoomID = 0;
        Invoke(nameof(Get_TransactionHistory),1f);
    }
    public void OnClick_OfflineMode()
    {
        GameManager.Instance._Wifi = WIFI.offline;
        menuManager.On_MultiplayerModes();
    }
    public void OnClick_OnlineMode()
    {
        GameManager.Instance._Wifi = WIFI.online;
        print("-------GAME BIDS-------");        
    }
    public void OnClick_VsComputerMode()
    {
        GameManager.Instance._Wifi = WIFI.vsComputer;
        menuManager.On_MultiplayerModes();
    }
    public void OnClick_PrivateRoomMode()
    {
        GameManager.Instance._Wifi = WIFI.privateRoom;
        print("REQ----GAME BIDS-------");
    }
    public void OnClick_Settings()
    {
        menuManager.On_Settings();
    }    
    public void OnClick_Wallet()
    {
        gameObject.SetActive(false);
        WalletPanel.SetActive(true);
    }

    public void CloseAdButton()
    {
        Destroy(transImgAd.gameObject);
        ScrollView.SetActive(false);
        closeButton.SetActive(false);
    }

    public Animator closeWindow;
    public void CloseWindowButton()
    {
        closeWindow.SetTrigger("Close");
    }

}
