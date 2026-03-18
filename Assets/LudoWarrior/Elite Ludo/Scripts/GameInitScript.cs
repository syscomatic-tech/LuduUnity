using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInitScript : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {


        if (GameManager_LudoWar.Instance.roomOwner)
        {
            //PhotonNetwork.RaiseEvent(198, null, true, null);commented because photon
        }
        else
        {
            // for (int i = 0; i < GameManager_LudoWar.Instance.initPositions.Length; i++) {
            //     GameManager_LudoWar.Instance.balls[i + 1].GetComponent<Rigidbody>().transform.position = GameManager_LudoWar.Instance.initPositions[i];
            //     GameManager_LudoWar.Instance.balls[i + 1].SetActive(true);
            // }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
