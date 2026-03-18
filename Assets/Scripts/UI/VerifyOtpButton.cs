using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class VerifyOtpButton : MonoBehaviour
    {
        [SerializeField] private InputField verificationCode;
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private GameObject verifyMobilePanel;
        [SerializeField] private NoticePanel otpNoticePanel;
        [SerializeField] private InputField editProfilePhoneNumber;

        private void OnEnable()
        {
            verificationCode.text = "";
        }

        void Start()
        {
            var button = GetComponent<Button>();
            button.onClick.AddListener(()=>
            {
                if (verificationCode.text == GameManager.Instance.OTP)
                {
                    var phoneNumber = roomManager.userphone;
                    
                    PlayerPrefs.SetString("UserPhone", phoneNumber);
                    PlayerPrefs.SetInt("Verified", 1);
                    GameManager.Instance.UserPhone = phoneNumber;
            
                    print($"Phone Number is {phoneNumber}");
                    Debug.Log("Phone number verified");
                    verifyMobilePanel.SetActive(false);
                    roomManager.AddPhoneNumber();
                    editProfilePhoneNumber.text = phoneNumber;
                }
                else
                {
                    otpNoticePanel.ShowMessagePanel("OTP is not correct!");
                }
            });
        }
    }
}
