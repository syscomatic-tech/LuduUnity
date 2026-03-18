using UnityEngine;

public class ReferWindow : MonoBehaviour
{
  [SerializeField] private GameObject editProfileWindow;
  [SerializeField] private GameObject closeButton;
  [SerializeField] private NoticePanel noticePanel;

  public void CheckReferWindow()
  {
      editProfileWindow.SetActive(true);
      closeButton.SetActive(false);
  }

  public void ShowNotice(string message)
  {
      noticePanel.ShowMessagePanel(message);
  }

  public void TurnOnCloseButton()
  {
    closeButton.SetActive(true);
  }
}
