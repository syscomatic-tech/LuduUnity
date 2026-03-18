using System;
using UnityEngine;

public class CustomAspectRatioFilter : MonoBehaviour
{
    [SerializeField] private int targetHorizontalResolution;
    [SerializeField] private int targetVerticalResolution;

    [SerializeField] private float multiplier;
    [SerializeField] private float extraHeight;
    
    private enum ScaleType
    {
        BasedOnWidth,
        BasedOnHeight,
        None
    }

    [SerializeField] private ScaleType scaleType;
    
    private void Update()
    {
        var currentHorizontalScreenSize = Screen.width;
        var currentVerticalScreenSize = Screen.height;
        
        var currentScaleHorizontal = ((float)targetHorizontalResolution /currentHorizontalScreenSize );
        var currentScaleVertical = ((float)targetVerticalResolution / currentVerticalScreenSize );

        Vector3 newScale;
        switch (scaleType)
        {
            case ScaleType.BasedOnWidth:
                newScale = new Vector3(currentScaleHorizontal * multiplier, (currentScaleHorizontal * multiplier), 1f);
                break;
            case ScaleType.BasedOnHeight:
                newScale = new Vector3(currentScaleVertical * multiplier, (currentScaleVertical * multiplier), 1f);
                break;
            case ScaleType.None:
                newScale = new Vector3(currentScaleHorizontal * multiplier, (currentScaleVertical * multiplier), 1f);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        // if (currentVerticalScreenSize <= 1600)
        // {
        //     multiplier = 0.85f;
        // }

        transform.localScale = newScale + new Vector3(0,extraHeight*multiplier,0);
    }
}
