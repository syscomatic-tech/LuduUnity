using SocketIO;
using UnityEngine;
using UnityEngine.UI;
using WebSocketSharp;

public class ServerNotice : MonoBehaviour
{
    private Text _noticeText;

    private void Awake()
    {
        _noticeText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        var socket = SocketManager.Instance.GetSocketIOComponent();
        
        socket.On("REQ_GET_SERVER_NOTICE_RESULT",CallBackGetServerNotice);
        socket.Emit("REQ_GET_SERVER_NOTICE");
    }

    private void OnDisable()
    {
        var socket = SocketManager.Instance.GetSocketIOComponent();
        socket.Off("REQ_GET_SERVER_NOTICE_RESULT",CallBackGetServerNotice);
    }

    private void CallBackGetServerNotice(SocketIOEvent data)
    {
        var notice = Global.JsonToString(data.data.GetField("notice").ToString(),"\"");
        var noticeSplit = notice.Split("/");
        var finalText = "";
        
        noticeSplit.ToList().ForEach(x =>
        {
            finalText += x + "\n";
        });

        _noticeText.text = finalText;
    }
}
