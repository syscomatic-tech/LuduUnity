using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAudioManager : MonoBehaviour
{

    [SerializeField]
    private AudioClip LoseSound, safePlaceSound, DiceRollSound, ReachHomeSound, TimeUpSound, TokenKillSound,
        TokenMoveSound, TurnTimerSound, UserTurnSound, WinSound;
   
  

    private AudioSource audioSource;
    public static GameAudioManager current;

    private void Awake()
    {
       current = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
        audioSource = GetComponent<AudioSource>();
    }
    public void GameLoseSound()
    {
        audioSource.PlayOneShot(LoseSound);
    }
    public void SafePlaceSound()
    {
        audioSource.PlayOneShot(safePlaceSound);
    }
    public void DicerollSound()
    {
        audioSource.PlayOneShot(DiceRollSound);
    }
    public void ReachhomeSound()
    {
        audioSource.PlayOneShot(ReachHomeSound);
    }
    public void TimeupSound()
    {
        audioSource.PlayOneShot(TimeUpSound);
    }
    public void TokenkillSound()
    {
        audioSource.PlayOneShot(TokenKillSound);
    }
    public void TokenmoveSound()
    {
        audioSource.PlayOneShot(TokenMoveSound);
    }
    public void TurnOnTimerSound()
    {
        audioSource.PlayOneShot(TurnTimerSound);
    }
    public void UserturnSound()
    {
        audioSource.PlayOneShot(UserTurnSound);
    }
    public void WinGameSound()
    {
        audioSource.PlayOneShot(WinSound);
    }

}
