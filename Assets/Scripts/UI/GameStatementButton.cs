using UnityEngine;
using UnityEngine.UI;

public class GameStatementButton : MonoBehaviour
{
    private const string GameStatementURL = "https://www.google.com/";
    
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            InAppBrowser.OpenURL(GameStatementURL);
        });
    }
}
