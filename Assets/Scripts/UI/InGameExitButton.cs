using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
   public class InGameExitButton : MonoBehaviour
   {
      public void HandleOnClick()
      {
         PlayerPrefs.DeleteAll();

         GameManager.Instance.GoogleLogined = false;
         GameManager.Instance.EndGame = false;
         GameManager.Instance.isLogin = false;
         GameManager.Instance.AvatarURL = "";

         // menuManager.LoginPanel.GetComponent<LoginManager>().LogOut();
         FindObjectOfType<SigninSampleScript>().OnSignOut();
         SceneManager.LoadScene("MenuScene 1");
      }
   }
}
