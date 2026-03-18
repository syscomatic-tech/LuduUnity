using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RingAnimation : MonoBehaviour
{
    bool didAgain=true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (didAgain)
        {
            didAgain = false;
            GetComponent<RectTransform>().DOPunchScale(new Vector3(0.3f, 0.3f, 0.2f), 1f,1).OnComplete(() =>
            {
                didAgain = true;
            });
        }
    }
}
