using UnityEngine;

namespace UI
{
   public class SettingsButtonLink : MonoBehaviour
   {
      [SerializeField] private string link;
      public void HandleOnClick()
      {
         Application.OpenURL(link);
      }
   }
}
