using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;

public class SocketReceiver : MonoBehaviour
{
    public static SocketReceiver Instance { get; private set; }
    public SocketIOComponent socket;
    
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
            return;
        }
      
    }

    private void Start()
    {
        StartCoroutine(checksocket());

    }
    IEnumerator checksocket()
    {
        yield return new WaitForSeconds(0.5f);
        socket = SocketManager.Instance.GetSocketIOComponent();
        socket.On("REQ_JACKPOT_SCORELIST", GetJackpotWinners);
    }
    //private void OnDestroy()
    //{
    //    socket.Off("REQ_JACKPOT_SCORELIST", GetJackpotWinners);
    //}

    public GameObject winnerItem, jackpotWinPanel;
    public Transform jackpotwinTrans;

    private void GetJackpotWinners(SocketIOEvent evt)
    {
        if (jackpotWinPanel == null) jackpotWinPanel = GameObject.Find("UI Root/Camera/JackPotWin");
        if (jackpotwinTrans == null) jackpotwinTrans = GameObject.Find("UI Root/Camera/JackPotWin/Scroll View/Grid").transform;
        print("JackpotWinners : " + evt.data.ToString());        
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if (result == "success")
        {
            print("------------ JackpotWinners -------------" + evt.data.ToString());
            int count = int.Parse(evt.data.GetField("length").ToString());
            for (int i = 0; i < count; i++)
            {
                GameObject Temp = Instantiate(winnerItem, jackpotwinTrans);
                Temp.name = i.ToString();
                int jackpot_id = int.Parse(Global.JsonToString(evt.data.GetField("jackpotInfos")[i]["jackpotid"].ToString(), "\""));
                string userid = Global.JsonToString(evt.data.GetField("jackpotInfos")[i]["userid"].ToString(), "\"");
                string name = Global.JsonToString(evt.data.GetField("jackpotInfos")[i]["username"].ToString(), "\"");
                string win = Global.JsonToString(evt.data.GetField("jackpotInfos")[i]["entry"].ToString(), "\"");
                int score = int.Parse(evt.data.GetField("jackpotInfos")[i]["score"].ToString());
                Temp.transform.Find("jackpotid").GetComponent<UILabel>().text = "Jackpot- " + jackpot_id.ToString();
                Temp.transform.Find("name").GetComponent<UILabel>().text = name;
                Temp.transform.Find("won").Find("value").GetComponent<UILabel>().text = "₹ " + win.ToString();
                Temp.transform.Find("score").Find("value").GetComponent<UILabel>().text = score.ToString();
            }

            jackpotwinTrans.GetComponent<UIGrid>().enabled = true;
            jackpotWinPanel.SetActive(true);            
        }
        else
        {
            
        }
    }

    public void DelayCloseJackpotWin()
    {
        jackpotWinPanel.SetActive(false);   
    }
}
