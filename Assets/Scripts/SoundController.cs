using AssemblyCSharp;
using UnityEngine;
using UnityEngine.UI;

public class SoundController : MonoBehaviour
{
    public Toggle sound;
    public Toggle vibrate;

    private void Awake()
    {
        if (PlayerPrefs.GetInt(StaticStrings.SoundsKey) == 1)
        {
            sound.GetComponent<Toggle>().isOn = true;
            AudioListener.volume = 1;
        }
        else
        {
            sound.GetComponent<Toggle>().isOn = false;
            AudioListener.volume = 0;
        }
        //vibrate
        
        if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 1)
        {
            vibrate.GetComponent<Toggle>().isOn = true;
        }
        else
        {
            vibrate.GetComponent<Toggle>().isOn = false;
        }
        
        sound.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
            {
                PlayerPrefs.SetInt(StaticStrings.SoundsKey, value ? 1 : 0);
                AudioListener.volume = value ? 1 : 0;
                print($"Sound Key Value is {PlayerPrefs.GetInt(StaticStrings.SoundsKey)} with toggle value of {value}");
            }
        );
        
        vibrate.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
            {
                print($"Vibration Key Value is {PlayerPrefs.GetInt(StaticStrings.VibrationsKey)} with toggle value of {value}");
                PlayerPrefs.SetInt(StaticStrings.VibrationsKey, value ? 1 : 0);
            }
        );
        
    }

    public void SoundONOFF()
    {
    }
}
