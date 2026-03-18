using System;
using System.Globalization;
using SocketIO;
using UnityEngine;

public class LeaderBoard : MonoBehaviour
{
    private SocketIOComponent _socket;
    public GameObject leaderBoardItem;
    public Transform leaderBoardParent;
    [SerializeField] private LeaderBoardItem myDataItem;
    private void Start()
    {
        _socket = SocketManager.Instance.GetSocketIOComponent();    
        _socket.Emit("REQ_GETLEADERBOARD");
        _socket.On("GETLEADERBOARD", OnGetLeaderBoard);
    }

    private void OnGetLeaderBoard(SocketIOEvent evt)
    {
        var result = evt.data.GetField("result");
        
        print($"LeaderBoard data is {result.ToString()}");

        var data = new LeaderBoardData[result.Count];
        var dataSorted = new LeaderBoardData[result.Count];
        for (int i = 0; i < data.Length; i++)
        {
            var points = float.Parse(result[i]["winning_amount"].ToString().Replace("\"", ""));
            data[i].UserName = result[i]["username"].ToString().Replace("\"","");
            data[i].Points = Mathf.Round(points * 100.0f) * 0.01f; 
        }
        for (int j = 0; j <= data.Length - 2; j++) {
            for (int i = 0; i <= data.Length - 2; i++) {
                if (data[i].Points > data[i + 1].Points) {
                    (data[i + 1], data[i]) = (data[i], data[i + 1]);
                }
            }
        }
        
        var myRank = 0;
        var numberOfRecordsToDisplay = result.Count-1-10;
        var index = 1;
        
        for (var i =  result.Count-1; i > numberOfRecordsToDisplay ; i--)
        {
            if (i > -1)
            {
                var item = Instantiate(leaderBoardItem,leaderBoardParent);
                item.GetComponent<LeaderBoardItem>().SetData(index++.ToString(),data[i].UserName,data[i].Points.ToString());
            }
        }


        for (int i = 0; i < leaderBoardParent.childCount; i++)
        {
            var boardItem = leaderBoardParent.GetChild(i).GetComponent<LeaderBoardItem>();

            if (boardItem.userNameText.text == GameManager.Instance.UserName)
            {
                myRank = i;
                print($"My Rank is {myRank}");
                break;
            }
        }
        
        myDataItem.SetData((myRank+1).ToString(),GameManager.Instance.UserName,GameManager.Instance.Points.ToString(CultureInfo.InvariantCulture));
    }

    private string GetUserNameByScore(string[] data,int[] result,string score)
    {
        for (int i = 0; i < result.Length; i++)
        {
            if (result[i].ToString() == score)
            {
                return data[i];
            }
        }
        return "";
    }
    
    private struct LeaderBoardData
    {
        public string UserName;
        public float Points;
    }
}
