using System;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using Google;

public class SigninSampleScript : MonoBehaviour
{

    public string webClientId = "405662378455-ui0v8t44gfdtenj360s0ac8uid05j3j0.apps.googleusercontent.com";

    private GoogleSignInConfiguration configuration;

   private void Awake()
    {
        configuration = new GoogleSignInConfiguration
        {
            WebClientId = webClientId,
            RequestIdToken = true,
            RequestEmail = true,
            RequestAuthCode = true, 
            RequestProfile = true
        };
    }
   [Obsolete("Obsolete")]
   public void OnSignIn()
    {
        print("Google Log 2");

        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        GoogleSignIn.DefaultInstance.SignIn().ContinueWith(
          OnAuthenticationFinished);
    }

    public void OnSignOut()
    {
        GoogleSignIn.DefaultInstance.SignOut();
    }

    public void OnDisconnect()
    {
        GoogleSignIn.DefaultInstance.Disconnect();
    }

    [Obsolete("Obsolete")]
    internal void OnAuthenticationFinished(Task<GoogleSignInUser> task)
    {
        print("Google Log 3");

        if (task.IsFaulted)
        {
            print("Google Log 4");

            using (IEnumerator<System.Exception> enumerator =
                    task.Exception.InnerExceptions.GetEnumerator())
            {
                print("Google Log 5");

                if (enumerator.MoveNext())
                {
                    print("Google Log 7");

                    GoogleSignIn.SignInException error =
                            (GoogleSignIn.SignInException)enumerator.Current;
                    FindObjectOfType<Authenticator>().GoogleErrorCallback("Failed  " + error +  " ");
                }
                else
                {
                    FindObjectOfType<Authenticator>().GoogleErrorCallback("Fail");
                    print("Google Log 6");

                }
            }
        }
        else if (task.IsCanceled)
        {
            FindObjectOfType<Authenticator>().GoogleErrorCallback("Cancelled  ");
            
            print("Google Log 8");

        }
        else
        {
            PlayerPrefs.SetString("UserName", task.Result.DisplayName);
            PlayerPrefs.SetString("GoogleID", task.Result.UserId);
            PlayerPrefs.SetString("Email", task.Result.Email);
            GameManager.Instance.UserName = task.Result.DisplayName;
            
            FindObjectOfType<Authenticator>().GoogleSuccessCallback(task.Result.UserId, task.Result.Email, task.Result.ImageUrl.ToString(), task.Result.DisplayName, task.Result.IdToken) ;
            print("Google Log 9");
            
            // Invoke(nameof(TurnOffLoginPanel),2f);
            
        }
        
    }

    private void TurnOffLoginPanel()
    {
        FindObjectOfType<LoginManager>().gameObject.SetActive(false);
    }

    public void OnSignInSilently()
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        GoogleSignIn.DefaultInstance.SignInSilently()
              .ContinueWith(OnAuthenticationFinished);
    }


    public void OnGamesSignIn()
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = true;
        GoogleSignIn.Configuration.RequestIdToken = false;
        GoogleSignIn.DefaultInstance.SignIn().ContinueWith(
          OnAuthenticationFinished);
    }
    public void SignInGoogle()
    {
        print("Google Log 1");
        OnSignIn();
    }
}