using AssemblyCSharp;
using UnityEngine;

public class CustomProfilePicButton : MonoBehaviour
{
   [SerializeField] private int buttonIndex;
   public void HandleOnClick()
   {
      PlayerPrefs.SetInt(StaticStrings.CustomProfilePic , buttonIndex);
   }
}
