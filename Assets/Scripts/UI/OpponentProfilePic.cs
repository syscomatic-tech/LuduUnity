using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class OpponentProfilePic : MonoBehaviour
{
    private string _imageURL;
    private UITexture _textureImage;
    private RawImage _rawImage;

    private void Awake()
    {
        if (GetComponent<UITexture>())
            _textureImage = GetComponent<UITexture>();

        if (GetComponent<RawImage>())
            _rawImage = GetComponent<RawImage>();
    }

    public void LoadImage(string url)
    {
        _imageURL = url;
        StartCoroutine(DownloadImage());
    }

    private IEnumerator DownloadImage()
    {
        var request = UnityWebRequestTexture.GetTexture(_imageURL);

        yield return request.SendWebRequest();

        while (request.isDone == false)
        {
            yield return null;
        }

        if (request.error!=null)
        {
            Debug.Log($"Error in loading Opponent Profile pic is {request.error}");
        }
        else
        {
            var texture2D = DownloadHandlerTexture.GetContent(request);

            if(_textureImage)
                _textureImage.mainTexture = texture2D;
            if(_rawImage)
                _rawImage.texture = texture2D;
        }
    }
}
