using UnityEngine;

public class SettingsButton : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject bgPanel;
    public void HandleOnClickOpenSettingsPanel()
    {
        settingsPanel.SetActive(true);
        bgPanel.GetComponent<UIButton>().enabled = false;
        if (bgPanel.GetComponent<UISprite>() != null)
        {
            bgPanel.GetComponent<UISprite>().depth = 4;
        }
    }
}
