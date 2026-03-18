using System.Collections;
using AssemblyCSharp;
using UI.CustomProfilePic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageDownload : MonoBehaviour
{
    public string url;
    public bool pixelPerfect = true;
    Texture2D _mTex;
    public RawImage _rawImage;
    private UITexture _ut;
    private UIMaskedTexture _umt;
    private void OnEnable()
    {
        if (PlayerPrefs.HasKey(StaticStrings.CustomProfilePic) == false)
        {
            if (_rawImage != null)
                _rawImage.texture = _mTex;
       
            StartCoroutine(Download());
        }
    }

    private void Start()
    {
        UpdateCustomImage();
        CustomProfilePicManager.Instance.UpdateAllImage += UpdateCustomImage;
    }

    private void OnDisable()
    {
        CustomProfilePicManager.Instance.UpdateAllImage -= UpdateCustomImage;
    }

    private void UpdateCustomImage()
    {
        if (PlayerPrefs.HasKey(StaticStrings.CustomProfilePic))
        {
            var rawImage = GetComponent<RawImage>();
            var textureUI = GetComponent<UITexture>();

            var currentImage = CustomProfilePicManager.Instance.GetCurrentCustomImage();

            if (rawImage)
            {
                rawImage.texture = currentImage;
            }

            if (textureUI)
            {
                textureUI.mainTexture = currentImage;
            }
        }
    }

    IEnumerator Download()
    {
        yield return new WaitForSeconds(2f);
        url = GameManager.Instance.AvatarURL;
       
        using UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(url);
       yield return uwr.SendWebRequest();

       if (uwr.isDone == false)
       {
           Debug.Log(uwr.error);
       }
       else
       {
           yield return new WaitForSeconds(5f);
           
           _mTex = DownloadHandlerTexture.GetContent(uwr);
          
           if (_mTex != null)
           {
               if (GetComponent<UITexture>() != null)
               {
                   _ut = GetComponent<UITexture>();
                        
                   _ut.mainTexture = _mTex;
                   if (pixelPerfect) _ut.MakePixelPerfect();
               }
               else if (GetComponent<UIMaskedTexture>() != null)
               {
                   _umt = GetComponent<UIMaskedTexture>();
                   _umt.mainTexture = _mTex;
                   if (pixelPerfect)
                       _umt.MakePixelPerfect();
               }
               if (_rawImage != null)
               {
                   _rawImage.texture = _mTex;
               }
           }
       }
    }

    void OnDestroy()
    {
        if (_mTex != null) 
            Destroy(_mTex);
    }
}
