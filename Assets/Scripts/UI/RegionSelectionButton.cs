using System;
using UnityEngine;

public class RegionSelectionButton : MonoBehaviour
{
    [SerializeField] private GameObject checkBox;
    [SerializeField] private UILabel regionName;

    private void Awake()
    {
        GetComponent<UIButton>().onClick.Insert(0,new EventDelegate(
            () =>
            {
                var confirmButton = FindObjectOfType<RegionSelectionConfirmButton>();
                var regionParent = transform.parent;

                foreach (Transform item in regionParent)
                {
                    item.GetComponent<RegionSelectionButton>().ToggleCheckBox(false);
                }
            
                confirmButton.currentRegion = regionName.text;
                ToggleCheckBox(true);
            }
            ));
    }

    private void OnEnable()
    {
        if (GameManager.Instance.playerRegion == regionName.text)
        {
            checkBox.SetActive(true);
        }
    }

    public void ToggleCheckBox(bool status)
    {
        checkBox.SetActive(status);
    }
}
