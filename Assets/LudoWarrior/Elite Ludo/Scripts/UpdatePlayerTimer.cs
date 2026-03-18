using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpdatePlayerTimer : MonoBehaviour
{
    private float playerTime;
    public GameObject timerObject;
    private Image timer;
    private bool timeSoundsStarted;
    public AudioSource[] audioSources;
    public GameObject GUIController;
    public bool myTimer;
    public bool paused = false;
    // Use this for initialization
    void Start()
    {
        timer = gameObject.GetComponent<Image>();
    }

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    void OnEnable()
    {
        timer = gameObject.GetComponent<Image>();
        audioSources[0].Play();
    }

    public void Pause()
    {
        paused = true;
        audioSources[0].Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (!paused)
            updateClock();
    }

    public void restartTimer()
    {
        paused = false;
        timer.fillAmount = 1.0f;
    }


    void OnDisable()
    {
        if (timer != null)
        {
            timer.fillAmount = 1.0f;
            paused = false;
            audioSources[0].Stop();
        }
    }

    private void updateClock()
    {
        float minus;

        playerTime = GameManager_LudoWar.Instance.playerTime;
        if (GameManager_LudoWar.Instance.offlineMode)
            playerTime = GameManager_LudoWar.Instance.playerTime + GameManager_LudoWar.Instance.cueTime;
        minus = 1.0f / playerTime * Time.deltaTime;

        timer.fillAmount -= minus;

        if (timer.fillAmount < 0.25f && !timeSoundsStarted)
        {
            audioSources[0].Play();
            timeSoundsStarted = true;
        }

        if (timer.fillAmount == 0)
        {

            Debug.Log("TIME 0");

            audioSources[0].Stop();
           
            GameManager_LudoWar.Instance.stopTimer = true;
      //      if (!GameManager_LudoWar.Instance.offlineMode)
    //        {
                if (myTimer)
                {
                    Debug.Log("Timer call finish turn");
                    GUIController.GetComponent<GameGUIController>().SendFinishTurn();
                GameAudioManager.current.TimeupSound();
                   // audioSources[1].Play();
            }
                //PhotonNetwork.RaiseEvent(9, null, true, null);
       //     }
    //        else
   //         {
                GameManager_LudoWar.Instance.wasFault = true;
            //    GameManager_LudoWar.Instance.cueController.setTurnOffline(true);
  //          }




            //showMessage("You " + StaticStrings.runOutOfTime);

            /*if (!GameManager_LudoWar.Instance.offlineMode)
            {
                GameManager_LudoWar.Instance.cueController.setOpponentTurn();
            }*/

        }


    }
}
