using System.Collections.Generic;
using UnityEngine;

public class UserDataUpdater : MonoBehaviour
{
    public static UserDataUpdater Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void UpdateUserInfo()
    {
        Debug.Log("User Data Update Called.");
        
        var data = new Dictionary<string, string>();
        data.Add("username", GameManager.Instance.UserName);
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("points", GameManager.Instance.Points.ToString());
        data.Add("userphone", GameManager.Instance.UserPhone.ToString());
        
       
        data.Add("upi_id", GameManager.Instance.UPIID);
        data.Add("bank_id", GameManager.Instance.BankID);
        data.Add("bank_name", GameManager.Instance.BankName);
        data.Add("ifsc", GameManager.Instance.IFSC);
        data.Add("acc_holder", GameManager.Instance.AccHolder);
        
        data.Add("winning_amount", GameManager.Instance.Ant.ToString());
        data.Add("level", GameManager.Instance.Level.ToString());
        data.Add("updatetype", "AfterPlay");
        
        data.Add("online_played", GameManager.Instance.Online_Multiplayer.played.ToString());
        data.Add("online_won", GameManager.Instance.Online_Multiplayer.won.ToString());
        
        data.Add("friend_played", GameManager.Instance.Friend_Multiplayer.played.ToString());
        data.Add("friend_won", GameManager.Instance.Friend_Multiplayer.won.ToString());
        
        data.Add("tokenscaptured_mine", GameManager.Instance.TokensCaptued.mine.ToString());
        data.Add("tokenscaptured_opponents", GameManager.Instance.TokensCaptued.opponents.ToString());
        
        data.Add("wonstreaks_current", GameManager.Instance.WonStreaks.current.ToString());
        data.Add("wonstreaks_best", GameManager.Instance.WonStreaks.best.ToString());
        
        data.Add("used_refer_code",GameManager.Instance.usedReferCode);
        
        data.Add("quickLudoWon",GameManager.Instance.QuickLudoMultiplayer.won.ToString());
        data.Add("quickLudoPlayed",GameManager.Instance.QuickLudoMultiplayer.played.ToString());
        
        data.Add("region",GameManager.Instance.playerRegion);
        
        JSONObject jdata = new JSONObject(data);
        SocketManager.Instance.GetSocketIOComponent().Emit("REQ_UPDATEUSERDATA", jdata);
    }
}
