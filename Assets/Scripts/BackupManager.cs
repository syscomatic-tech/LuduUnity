using System.Linq;
using UnityEngine;

public class BackupManager : MonoBehaviour
{
    [SerializeField] private LudoRoundController roundController;

    private bool isCallingInitializeDice;

    private void Update()
    {
        var allPlayers = roundController.PlayerControllers;
        var offlinePlayers = allPlayers.Count(x => x.Timer.enabled == false);
        if (offlinePlayers == allPlayers.Count)
        {
            print($"All Players conut{allPlayers.Count} Offline Players{offlinePlayers}");
            if (isCallingInitializeDice == false)
            {
                print("initializedice false");
                isCallingInitializeDice = true;
                roundController.Invoke(nameof(roundController.Initialize_Dices),5f);
            }
        }
        else
        {
            // print("initializedice true");
            isCallingInitializeDice = false;
            roundController.CancelInvoke(nameof(roundController.Initialize_Dices));
        }
    }
}
