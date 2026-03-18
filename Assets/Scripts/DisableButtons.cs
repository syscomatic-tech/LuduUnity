using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DisableButtons : MonoBehaviour
{
    public List<BoxCollider> buttonColliders;

    private void Update()
    {
        DisableAllButtons();
          // Invoke(nameof(DisableAllButtons),0.05f);
    }

    private void DisableAllButtons()
    {
        var scrollViews = GameObject.FindGameObjectsWithTag("Scroll");
        BoxCollider telegramButton = null;
        if (GameObject.Find("Telegram"))
            telegramButton = GameObject.Find("Telegram").GetComponent<BoxCollider>();
        
        foreach (GameObject item in scrollViews)
        {
            buttonColliders.Add(item.GetComponent<BoxCollider>());
        }
       
        if(buttonColliders.Contains(telegramButton) == false)
            buttonColliders.Add(telegramButton);

        foreach (var t in buttonColliders.Where(t => t != null))
        {
            if (SceneManager.GetSceneByBuildIndex(0) == SceneManager.GetActiveScene())
            {
                t.GetComponent<UIButton>().SetState(UIButtonColor.State.Normal, true);
            }

            t.enabled = false;
        } 
    }
    private void OnDisable()
    {
        foreach (var t in buttonColliders.Where(t => t != null))
        {
            t.enabled = true;
        }
        var scrollViews = GameObject.FindGameObjectsWithTag("Scroll");

        foreach (var item in scrollViews)
        {
            buttonColliders.Remove(item.GetComponent<BoxCollider>());
        }
    }
}
