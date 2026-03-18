using AssemblyCSharp;
using UnityEngine;
using UnityEngine.UI;

namespace UI.CustomProfilePic
{
    public class CustomImageToggleController : MonoBehaviour
    {
        [SerializeField] private Toggle[] toggles;

        private void OnEnable()
        {
            var currentCustomImageIndex = PlayerPrefs.GetInt(StaticStrings.CustomProfilePic);

            toggles[currentCustomImageIndex].isOn = true;
        }
    }
}

