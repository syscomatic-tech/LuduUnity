using UnityEngine;

public class TurnOnNextPanel : MonoBehaviour
{
    [SerializeField] private GameObject nextPanel;

    private void OnEnable()
    {
        nextPanel.SetActive(true);
    }

    private void OnDisable()
    {
        nextPanel.SetActive(false);
    }
}
