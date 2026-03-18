using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationControllerForButtons : MonoBehaviour
{
    public Animation[] button;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(StartAnimation());
    }

    private IEnumerator StartAnimation()
    {
        
        for (int i = 0; i < button.Length; i++)
        {
            yield return new WaitForSeconds(1.5f);
            button[i].enabled = true;
            yield return new WaitForSeconds(2f);
            button[i].enabled = false;

        }

        StartCoroutine(StartAnimation());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
