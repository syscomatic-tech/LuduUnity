using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using Facebook.Unity;
// using Firebase.Auth;
using UnityEngine.UI;
using System;
using System.IO;
using Google;
using SimpleJSON;
using UnityEngine.Networking;
using System.Web;
using System.Net;
using System.Collections.Specialized;

public class FirebaseFacebookManager : MonoBehaviour
{
    public LoginManager loginmanager;
    private MenuManager menuManager;
    // private FirebaseAuth auth;    
    private bool isLoginSuccess = false;
    private string username, userphone;
    public string webClientId = "<your client id here>";
    private GoogleSignInConfiguration configuration;
    public UILabel MyText;
    public UILabel title;
    
    private void Awake()
    {
        menuManager = GetComponent<MenuManager>();
        configuration = new GoogleSignInConfiguration
        {
            WebClientId = webClientId,
            RequestIdToken = true
        };
        
      /*  if (!FB.IsInitialized)
            FB.Init();
        else
            FB.ActivateApp();
      */
        // auth = FirebaseAuth.DefaultInstance;

        title.text = "";
    }

    public IEnumerator RequestOTP(string phone)
    {
        string phoneNum = "91" + phone;

        GameManager.Instance.OTP = UnityEngine.Random.Range(100000, 999999).ToString();
        MyText.text = GameManager.Instance.OTP.ToString();

        title.text = "Enter OTP sent to " + phoneNum;

    //
        string uri = "https://www.fast2sms.com/dev/bulkV2?authorization=Wvbj3IKkD5YVcJHd8fy7lQaC0pNgmPGwuZritBAXTU6eRs91FxN69AQbZdXCgKPafD8h3y7VLGkoeUpE&route=dlt&sender_id=LDMAGC&message=130852" + 
            "&variables_values=" + GameManager.Instance.OTP + "%7C&flash=0&numbers=" + phone;

        print("uri => " + uri);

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

                userphone = phone;
                menuManager.Off_PhoneInput();
                menuManager.On_OTPPanel();

                MyText.text = GameManager.Instance.OTP;

                // Or retrieve results as binary data
                byte[] results = www.downloadHandler.data;
            }
        }
    }

        //try
        //{
        //    //GameManager.Instance.UserName = "Chandan";
        //    //Hii name Your OTP Is otp Please Enter &Login LudoGame
        //    string message = "Your Ludo Magic OTP is : " + GameManager.Instance.OTP + ". It is valid for next 15 minutes. Do not share this code with anyone else.";
        //    String encodedMessage = HttpUtility.UrlEncode(message);
        //    print("encodedMessage = " + encodedMessage);
        //    print("myphonenumber = " + phoneNum);
        //    using (var wb = new WebClient())
        //    {
        //        byte[] response = wb.UploadValues("https://api.textlocal.in/send/", new NameValueCollection()
        //        {
        //        {"apikey" , "MzY2MjY4MzgzODczNzE3OTZmNjI0ODcyNzA0MzMwNDM="},
        //        {"numbers" , phoneNum},
        //        {"message" , encodedMessage},
        //        {"sender" , "LMAGIC"}
        //        });
                
        //        string result = System.Text.Encoding.UTF8.GetString(response);
        //        userphone = phone;
        //        menuManager.Off_PhoneInput();
        //        menuManager.On_OTPPanel();

        //        MyText.text = GameManager.Instance.OTP;
        //        print("OTP RESULT : \r\n" + result);
        //        return result;
        //    }
        //}
        //catch (Exception e)
        //{
        //    throw (e);
        //}        
    //}

    public void VerficationEnter(string verificationCode)
    {
        Debug.Log($"verification enter called {verificationCode}");
        if (verificationCode == GameManager.Instance.OTP)
        {
            GameManager.Instance.UserPhone = userphone;
            loginmanager.Valid_Account();

            //StopCoroutine(loginmanager.startOTPTimer);
        }
        else
        {
            menuManager.On_MessagePanel("OTP is not correct!");
        }
    }

    #region SNS Login
    public void CheckFBStatus()
    {
      /*  if (FB.IsInitialized)
        {
            FB.LogOut();
        }*/
    }
    public void FacebooklogIn()
    {
        CheckFBStatus();
        Debug.Log("facebook");
        loginmanager.loading.SetActive(true);
     //   FB.LogInWithReadPermissions(callback: OnLogIn);
    }
    /*
    private void OnLogIn(ILoginResult result)
    {
        if (FB.IsLoggedIn)
        {
            AccessToken tocken = result.AccessToken;
            GetAllFacebookInfos();
        }
        else
        {
            loginmanager.loading.SetActive(false);
        }
    }
    
    private void GetAllFacebookInfos()
    {
        FB.API("/me?fields=first_name", HttpMethod.GET, GetUserName);
        FB.API("/me?fields=email", HttpMethod.GET, GetUserEmail);
        FB.API("/me/picture?type=square&height=128&width=128", HttpMethod.GET, GetUserPic);
    }
    private void GetUserName(IResult result)
    {
        if (result.Error == null)
        {
            string name = "" + result.ResultDictionary["first_name"];
            GameManager.Instance.UserName = name;
            Debug.Log("--- Facebook UserName --- :  " + name);
        }
        else
        {
            Debug.Log(result.Error);
        }
    }
    private void GetUserEmail(IResult result)
    {
        if (result.Error == null)
        {
            if (result.ResultDictionary.ContainsKey("email") == false)
            {
                GameManager.Instance.UserEmail = "";
            }
            else
            {
                GameManager.Instance.UserEmail = result.ResultDictionary["email"].ToString();
            }
        }
        else
        {
            Debug.Log(result.Error);
        }
        Debug.Log("--- Facebook UserEmail --- " + GameManager.Instance.UserEmail);
    }
    private void GetUserPic(IGraphResult result)
    {
        if (result.Texture != null)
        {
            GameManager.Instance.AvatarURL = "http" + "://graph.facebook.com/" + AccessToken.CurrentAccessToken.UserId + "/picture?type=square&height=128&width=128";
            Debug.Log("--- Facebook AvatarURL --- \r\n " + GameManager.Instance.AvatarURL);

            loginmanager.loading.SetActive(false);
            loginmanager.Register();
        }
        else
        {
            Debug.Log(result.Error);
        }
    }

    public void Logout()
    {
        print("FB Logout");
        GameManager.Instance.IwannaFacebookLogin = false;
        GameManager.Instance.UserName = "";
        FB.LogOut();

    }*/
    public void GoogleLogout()
    {
        Debug.Log("signout");

        GoogleSignIn.DefaultInstance.SignOut();

        GameManager.Instance.UserName = "";
        GameManager.Instance._Login_Mode = LOGIN_MODE.none;
        GameManager.Instance.AvatarImage = Resources.Load("Avatar1") as Texture;
        GameManager.Instance.AvatarURL = "";
    }
    #endregion
}