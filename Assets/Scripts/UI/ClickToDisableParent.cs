using UnityEngine;

public class ClickToDisableParent : MonoBehaviour
{
    private void Update()
    {
       
    }

    public void HandleDisableParent()
    {
        if (!UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject)
        {
            transform.parent.gameObject.SetActive(false);
        }
    }
}
