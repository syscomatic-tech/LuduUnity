using UnityEngine;

public class CloseButton : MonoBehaviour
{
   [SerializeField] private GameObject panel;
   [SerializeField] private GameObject bgPanel;

   public void HandleOnClickClosePanel()
   {
      panel.SetActive(false);
      bgPanel.GetComponent<UIButton>().enabled = true;
   }
}
