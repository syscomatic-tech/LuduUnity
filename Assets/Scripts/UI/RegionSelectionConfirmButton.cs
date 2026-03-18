using UnityEngine;
using UnityEngine.UI;

public class RegionSelectionConfirmButton : MonoBehaviour
{
    public string currentRegion;

    [SerializeField]
    private GameObject regionSelectionPanel;

    [SerializeField] private GameObject playerInfoPanel;
    [SerializeField] private InputField regionInputField; 
    
    private void Awake()
    {
        GetComponent<UIButton>().onClick.Insert(0, new EventDelegate(
        ()=>
        {
            GameManager.Instance.playerRegion = currentRegion;
            regionSelectionPanel.SetActive(false);
            playerInfoPanel.SetActive(true);
        }));
    }
}
