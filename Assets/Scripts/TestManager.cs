using UnityEngine;

public class TestManager : MonoBehaviour
{
   public bool isTestingAutoLogin;
   public bool isTestingTimer;
   public bool isTestingWaitingTime;
   public bool isTestingPlayerWinning;
   public bool isTestingDiceController;
   public bool isTestingLocalUrl;
   public int startingPointForPlayerWinning;
   public int customDiceValue;
   public static TestManager Instance;
   
   private void Awake()
   {
      if (Instance == null)
      {
         Instance = this;
         DontDestroyOnLoad(gameObject);
      }
      else
      {
         Destroy(gameObject);
      }
   }
}
