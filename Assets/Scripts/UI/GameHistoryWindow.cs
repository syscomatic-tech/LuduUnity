using System.Collections.Generic;
using SocketIO;
using UnityEngine;

public class GameHistoryWindow : MonoBehaviour
{
    [SerializeField] private int seatLimit;
    private void OnEnable()
    {
        var socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("GAMEHISTORY", GameHistoryResult);
        
        var data = new Dictionary<string, string>();
        
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("seat_limit", seatLimit.ToString());
        
        var jsonData = new JSONObject(data);
        socket.Emit("REQ_GAMEHISTORY", jsonData);
    }

    private void GameHistoryResult(SocketIOEvent evt)
    {
        print("Game History Received.");
    }
}
