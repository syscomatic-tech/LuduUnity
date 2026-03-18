using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MobileVerificationButton : MonoBehaviour
    {
        [SerializeField] private GameObject mobileVerificationPanel;
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                mobileVerificationPanel.SetActive(true);
            });
        }
    }
}
