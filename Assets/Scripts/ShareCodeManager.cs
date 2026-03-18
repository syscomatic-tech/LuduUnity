using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShareCodeManager : MonoBehaviour
{
    public UILabel joinNumber;
    public string NumberOfPlayer;

    private void OnEnable()
    {
        joinNumber.text = "";
        joinNumber.text = GameManager.Instance.PrivateRoomId;
    }

    public void OnShare()
    {
        string sharetext = "";
        if (joinNumber.text != "")
        {
            if ((GameManager.Instance._GamePlayType).ToString() == "two")
            {
                NumberOfPlayer = "2 Player";
            }
            else
            {
                NumberOfPlayer = "4 Player";
            }

             sharetext = "Hey Player this is " + NumberOfPlayer + " Game his Entry Fee " +
                               GameManager.Instance.RoomStakeMoney +
                               " ₹ Please join room ASAP. Open App & Go to Play With Friend > Join Room > Enter Code " +
                               joinNumber.text;
        }
        Debug.Log("check====================>" + sharetext);
#if UNITY_ANDROID
      
            //NativeShare.ShareText(sharetext);


#elif UNITY_IOS
      
            NativeShare.ShareText(joinNumber.text);
#endif
    }
}