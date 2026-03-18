using UI.CustomProfilePic;
using UnityEngine;
using UnityEngine.UI;

public class SaveButton : MonoBehaviour
{
    [SerializeField] private CustomUIAnimation customUIAnimation;
    
    [SerializeField] private InputField[] editInfoInputField;

    private void OnEnable()
    {
        ReferEarningUpdater.Instance.ReferCodeResultEvent += ReferCodeResult;
    }

    private void OnDisable()
    {
        ReferEarningUpdater.Instance.ReferCodeResultEvent -= ReferCodeResult;
    }

    private void ReferCodeResult(string status)
    {
        if (status == "true")
        {
            SetData();
        }
        else
        {
            var referWindow = FindObjectOfType<ReferWindow>();
            referWindow.ShowNotice("Please Enter a Valid ReferCode.");
        }
    }
    
    public void HandleOnClick()
    {
        if (CheckAllFields() == false)
        {
            return;
        }
        
        CheckReferCode();
    }

    private void CheckReferCode()
    {
        StartCoroutine(ReferEarningUpdater.Instance.CheckReferCode(editInfoInputField[1].text));
    }
    
    

    public void SetData()
    {
        GameManager.Instance.UserName = editInfoInputField[0].text;
        GameManager.Instance.UserPhone = editInfoInputField[2].text;
        GameManager.Instance.usedReferCode = editInfoInputField[1].text;
        GameManager.Instance.playerRegion = editInfoInputField[3].text;
      
        if(CheckAllFields() == false)
            return;
     
        customUIAnimation.AnimationSetup(1);
        CustomProfilePicManager.Instance.UpdateAllImage.Invoke();
        
        var referWindow = FindObjectOfType<ReferWindow>();
        referWindow.TurnOnCloseButton();
        
        PlayerPrefs.SetString("UserName", GameManager.Instance.UserName);
        PlayerPrefs.SetString("UserPhone", GameManager.Instance.UserPhone);
        
        UserDataUpdater.Instance.UpdateUserInfo();

        UIManager.Instance.playerNameEditProfileText.text = GameManager.Instance.UserName;
        UIManager.Instance.editProfilePlayerName.text = GameManager.Instance.UserName;
        
        UIManager.Instance.userIdEditProfileText.text = "Player ID:" + GameManager.Instance.UserID;
        UIManager.Instance.referralCodeEditProfileText.text = "Refer Code:" + GameManager.Instance.Referral_code;
        UIManager.Instance.totalWinningsProfileText.text = GameManager.Instance.Ant.ToString();
        UIManager.Instance.gamesWonEditProfileText.text = (GameManager.Instance.Online_Multiplayer.won + GameManager.Instance.Friend_Multiplayer.won).ToString();
        UIManager.Instance.gamesPlayedEditProfileText.text = (GameManager.Instance.Online_Multiplayer.played + GameManager.Instance.Friend_Multiplayer.played).ToString();
    }

    private bool CheckAllFields()
    {
        var referWindow = FindObjectOfType<ReferWindow>();

        if (editInfoInputField[0].text == "")
        {
            referWindow.ShowNotice("Please Enter UserName.");
            return false;
        }
        
        if (editInfoInputField[2].text == "")
        {
            referWindow.ShowNotice("Please Enter Phone Number.");
            return false;
        }
        
        if (editInfoInputField[3].text == "")
        {
            referWindow.ShowNotice("Please Enter User Region.");
            return false;
        }
        return true;
    }
}
