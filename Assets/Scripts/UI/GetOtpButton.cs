using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GetOtpButton : MonoBehaviour
    {
        [SerializeField] private InputField inputPhone;
        [SerializeField] private NoticePanel otpNoticePanel;
        [SerializeField] private RoomManager roomManager;

        private void OnEnable()
        {
            inputPhone.text = "";
        }

        private void Start()
        {
            var otpButton = GetComponent<Button>();
            
            otpButton.onClick.AddListener(() =>
                {
                    if (inputPhone.text.Length < 10)
                    {
                        inputPhone.text = "";
                        otpNoticePanel.ShowMessagePanel("Please Input Correct Mobile Number.");
                        return;
                    }

                    otpButton.interactable = false;
                    StartCoroutine(roomManager.RequestOTP(inputPhone.text));
                    StartCoroutine(roomManager.startTimer());
                });
        }
    }
}
