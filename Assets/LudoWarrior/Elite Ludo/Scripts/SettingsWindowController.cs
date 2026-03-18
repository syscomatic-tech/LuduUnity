using AssemblyCSharp;
using UnityEngine;
using UnityEngine.UI;

public class SettingsWindowController : MonoBehaviour
{

    public GameObject Sounds;
    public GameObject BackgroundMusic;
    
    public GameObject Vibrations;
    public GameObject FriendsRequests;
    public GameObject PrivateRoomRequests;

    [SerializeField] private AudioSource backGroundMusic;

    // Use this for initialization
    void Start()
    {
        AudioListener.volume = 1f;
        if (PlayerPrefs.HasKey(StaticStrings.SoundsKey) == false)
        {
            PlayerPrefs.SetInt(StaticStrings.SoundsKey,1);
        }
        
        if (PlayerPrefs.HasKey(StaticStrings.MusicKey) == false)
        {
            PlayerPrefs.SetInt(StaticStrings.MusicKey,1);
        }
        
        if (PlayerPrefs.HasKey(StaticStrings.VibrationsKey) == false)
        {
            PlayerPrefs.SetInt(StaticStrings.VibrationsKey,1);
        }
        
        
        if (PlayerPrefs.GetInt(StaticStrings.SoundsKey) == 1)
        {
            Sounds.GetComponent<Toggle>().isOn = true;
        }
        
        if (PlayerPrefs.GetInt(StaticStrings.VibrationsKey) == 1)
        {
            Vibrations.GetComponent<Toggle>().isOn = true;
        }
        else
        {
            Vibrations.GetComponent<Toggle>().isOn = false;
        }
       

        if (PlayerPrefs.GetInt(StaticStrings.MusicKey) == 1)
        {
            BackgroundMusic.GetComponent<Toggle>().isOn = true;
            if(backGroundMusic)
                backGroundMusic.Play();
        }
        else
        {
            if(backGroundMusic)
                backGroundMusic.Stop();
        }
        
        if (PlayerPrefs.GetInt(StaticStrings.FriendsRequestesKey, 0) == 1)
        {
            FriendsRequests.GetComponent<Toggle>().isOn = false;
        }

        if (PlayerPrefs.GetInt(StaticStrings.PrivateRoomKey, 0) == 1)
        {
            PrivateRoomRequests.GetComponent<Toggle>().isOn = false;
        }

        // Sounds.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        // BackgroundMusic.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        // //Notifications.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        // Vibrations.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        // FriendsRequests.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        // PrivateRoomRequests.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
        BackgroundMusic.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
                {
                    PlayerPrefs.SetInt(StaticStrings.MusicKey, value ? 1 : 0);
                    
                    print($"Music Key Value is {PlayerPrefs.GetInt(StaticStrings.MusicKey)} with toggle value of {value}");
                    
                    if (value)
                    {
                        backGroundMusic.Play();
                    }
                    else
                    {
                        backGroundMusic.Stop();
                    }
                }
        );

        Sounds.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
                {
                    PlayerPrefs.SetInt(StaticStrings.SoundsKey, value ? 1 : 0);
                    print($"Sound Key Value is {PlayerPrefs.GetInt(StaticStrings.SoundsKey)} with toggle value of {value}");
                }
        );
        
        Vibrations.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
            {
                PlayerPrefs.SetInt(StaticStrings.VibrationsKey, value ? 1 : 0);
            }
        );

        FriendsRequests.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
                {
                    PlayerPrefs.SetInt(StaticStrings.FriendsRequestesKey, value ? 0 : 1);
                }
        );

        PrivateRoomRequests.GetComponent<Toggle>().onValueChanged.AddListener((value) =>
                {
                    PlayerPrefs.SetInt(StaticStrings.PrivateRoomKey, value ? 0 : 1);
                }
        );
    }
}
