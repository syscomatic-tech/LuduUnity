using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NoticePanel : MonoBehaviour
{
    [SerializeField] private Text messageText;
    [SerializeField] private GameObject messagePanel;

    private IEnumerator DisplayMessage(string message)
    {
        messagePanel.SetActive(true);
        messageText.text = message;
        yield return new WaitForSeconds(4.0f);
        messageText.text = "";
        messagePanel.SetActive(false);
    }

    public void ShowMessagePanel(string message)
    {
        StartCoroutine(DisplayMessage(message));
    }
}
