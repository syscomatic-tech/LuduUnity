using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
public class FadeAnim : MonoBehaviour
{
    bool didLoop = true;
    Image ownImage;
    // Start is called before the first frame update
    void Start()
    {
        ownImage = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (didLoop)
        {
            didLoop = false;
            ownImage.DOFade(0.5f, 0.4f).OnComplete(() =>
            {
                ownImage.DOFade(0, 0.4f).OnComplete(() =>
                {
                    didLoop = true; 
                });
            });
        }
    }
}
