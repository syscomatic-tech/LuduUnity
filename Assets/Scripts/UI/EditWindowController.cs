using UnityEngine;
using UnityEngine.UI;

public class EditWindowController : MonoBehaviour
{
   [SerializeField] private InputField userNameInputFieldText;
   [SerializeField] private InputField phoneNumberInputFieldText;
   [SerializeField] private InputField referCodeInputFieldText;
   [SerializeField] private InputField regionInputFieldText;

   private void OnEnable()
   {
      userNameInputFieldText.text = GameManager.Instance.UserName;
      regionInputFieldText.text = GameManager.Instance.playerRegion;
      
      if (GameManager.Instance.usedReferCode != "")
      {
         referCodeInputFieldText.text = GameManager.Instance.usedReferCode;
         referCodeInputFieldText.enabled = false;
      }
   }

   private void Start()
   {
      phoneNumberInputFieldText.text = GameManager.Instance.UserPhone;
   }
}
