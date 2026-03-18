using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clickTodisable : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject)
        {
            gameObject.SetActive(false);
        }
    }
}
