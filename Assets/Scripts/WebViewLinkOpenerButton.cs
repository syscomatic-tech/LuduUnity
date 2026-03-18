using UnityEngine;
using UnityEngine.UI;

public class WebViewLinkOpenerButton : MonoBehaviour
{
    [SerializeField] private bool addUserId;
    [SerializeField] private string url;
    
    void Start()
    {
        if (addUserId)
        {
            url += GameManager.Instance.UserID;
        }
        GetComponent<Button>().onClick.AddListener(() =>
        {
            print($"URL is {url}");
           
            // Application.OpenURL(url);
            InAppBrowser.OpenURL(url);
        });
    }

}
