using UnityEngine;

public class OpenMailButton : MonoBehaviour
{
    public void HandleOpenMail()
    {
        string email = "#";
        string subject = MyEscapeURL1("Contect Us");
        string body = MyEscapeURL1("");
        Application.OpenURL("mailto:" + email + "?subject=" + subject + "&body=" + body);
    }
    
    string MyEscapeURL1(string url)
    {
        return WWW.EscapeURL(url).Replace("+", "%20");
    }

}
