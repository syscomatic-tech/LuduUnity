using UnityEngine;

public class SocketManager : MonoBehaviour
{
    public string testURL;
    public static SocketManager Instance { get; private set; }
    void Awake()
    {
        //Unity singleton 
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

    public SocketIO.SocketIOComponent GetSocketIOComponent()
    {
        return GetComponent<SocketIO.SocketIOComponent>();
    }
}
