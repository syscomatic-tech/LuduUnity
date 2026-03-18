using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayWithFriendsManager : MonoBehaviour
{
    public GameObject JoinRoomPanel, CreateRoomPanel,  searchPanel, Rommanager;
    public GameObject twoPlayers, fourPlayers, createMark, joinMark;
    public MenuManager menuManager;
    public UIInput inputEntry, inputRoomCode;
    void OnEnable()
    {
        GameManager.Instance._Wifi = WIFI.privateRoom;
        GameManager.Instance._GamePlayType = GamePlayType.two;
        twoPlayers.SetActive(false);
        fourPlayers.SetActive(true);
        createMark.SetActive(true);
        joinMark.SetActive(false);
    }

    public void Select_TwoPlayer()
    {
        twoPlayers.SetActive(false);
        fourPlayers.SetActive(true);
        GameManager.Instance._GamePlayType = GamePlayType.two;
    }
    public void Select_FourPlayer()
    {
        twoPlayers.SetActive(true);
        fourPlayers.SetActive(false);
        GameManager.Instance._GamePlayType = GamePlayType.four;
    }

    public void OnCreatePanel()
    {
        createMark.SetActive(true);
        joinMark.SetActive(false);
        CreateRoomPanel.SetActive(true);
        JoinRoomPanel.SetActive(false);
    }

    public void OnJoinPanel()
    {
        createMark.SetActive(false);
        joinMark.SetActive(true);
        CreateRoomPanel.SetActive(false);
        JoinRoomPanel.SetActive(true);
    }

    public void OnCreatePrivateRoom()
    {
        if(inputEntry.value == "")
        {
            menuManager.On_MessagePanel("Please Enter Entry Fee");
            return;
        }
        if (int.Parse(inputEntry.value) < 9)
        {
            menuManager.On_MessagePanel("Minimum Entry Fee 10 ₹");
            return;
        }

        if (int.Parse(inputEntry.value) == 0 || int.Parse(inputEntry.value) < 10 )
        {
            menuManager.On_MessagePanel("Please input Valid Entry Fee.");
            return;
        }

        GameManager.Instance.RoomStakeMoney = int.Parse(inputEntry.value);
        GameManager.Instance.RoomWinMoney = int.Parse(inputEntry.value) * 2 * (100 - GameManager.Instance.Commission) / 100;

        if (GameManager.Instance._GamePlayType == GamePlayType.two)
            GameManager.Instance.WinAmt_2 = int.Parse(inputEntry.value) * 2 * (100 - GameManager.Instance.Commission) / 100;
        else
        {
            GameManager.Instance.WinAmt_4_1 = int.Parse(inputEntry.value) * 2;
            GameManager.Instance.WinAmt_4_2 = int.Parse(inputEntry.value) * 4 * (100 - 70) / 100;
        }

        Rommanager.GetComponent<RoomManager>().CreateRoom();
    }

    public void OnJoinPrivateRoom()
    {
        if (inputRoomCode.value.Length < 8)
        {
            menuManager.On_MessagePanel("Please input the Room Code again.");
            return;
        }

        string str = inputRoomCode.value;
        str = str.Substring(7);
        GameManager.Instance.RoomID = int.Parse(str);
        Rommanager.GetComponent<RoomManager>().RequestRoomInfo();
    }

    public void joinStart()
    {
        searchPanel.SetActive(true);
        gameObject.SetActive(false);

        Rommanager.GetComponent<RoomManager>().Join_Room();
    }




    //public void CreateRoom()
    //{
    //    Rommanager.GetComponent<RoomManager>().Join_Room();
    //    //JoinRoomLobbyPanel.SetActive(false);
    //    searchPanel.SetActive(true);
    //}
    //public void Close_JoinRoomLobbyPanel()
    //{
    //    Rommanager.GetComponent<RoomManager>().LeaveRoom();
    //    //JoinRoomLobbyPanel.GetComponent<UIPopup>().Close();
    //    Invoke("Return", 0.4f);
    //}
    //void Return()
    //{
    //    CreateRoomPanel.SetActive(true);
    //}
}
