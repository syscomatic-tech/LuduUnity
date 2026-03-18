using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetResolution : MonoBehaviour
{
    private void Awake()
    {
        SetResponsive();
    }

    private void SetResponsive()
    {
        print("width : " + Screen.width + " height :  " + Screen.height);
        int width = Screen.width;
        int height = Screen.height;

#if UNITY_IOS || UNITY_EDITOR
        if ((width == 750 && height == 1334) || (width == 1080 && height == 1920))
        {
            GetComponent<Camera>().orthographicSize = 1f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1698, 0);
        }
        if ((width == 1125 && height == 2436) || (width == 1242 && height == 2688) || (width == 1080 && height == 2340) ||
            (width == 828 && height == 1792) || (width == 1170 && height == 2532) || (width == 1284 && height == 2778))
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
        }
#endif

#if UNITY_ANDROID || UNITY_EDITOR
        //9:16, 9:18, 9:20, 6:13 resolution check
        if ((height * 9 == width * 18))
        {
            GetComponent<Camera>().orthographicSize = 0.9f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1700, 0);
            // jackpotImg.GetComponent<Transform>().localPosition = new Vector2(0, -230);
            // roomLobbyImg.GetComponent<Transform>().localPosition = new Vector2(0, -230);
        }
        else if (height * 9 == width * 20)
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
            // jackpotImg.gameObject.SetActive(false);
            // roomLobbyImg.gameObject.SetActive(false);
        }
        else if(height * 6 == width * 13)
        {
            GetComponent<Camera>().orthographicSize = 0.85f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1715, 0);
            // jackpotImg.gameObject.SetActive(false);
            // roomLobbyImg.gameObject.SetActive(false);
        }
        else
        {
            GetComponent<Camera>().orthographicSize = 1f;
            // ProfilePanel.transform.Find("Header").GetComponent<Transform>().localPosition = new Vector3(-3, 1698, 0);

            // jackpotImg.GetComponent<Transform>().localPosition = new Vector2(0, -210);
            // roomLobbyImg.GetComponent<Transform>().localPosition = new Vector2(0, -210);
        }
#endif



    }
}
