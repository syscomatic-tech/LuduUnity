using System.Collections;
using AssemblyCSharp;
using UI.CustomProfilePic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class RankAvatars : MonoBehaviour
{
    public Sprite[] avatars;
    private GameObject _roundController;
    // Start is called before the first frame update

    
    public string url = "";
    public bool pixelPerfect = true;
   // public GameObject loading;
    Texture2D _mTex;

    //public RawImage _rawImage;
    //public RawImage image;
    private UITexture _ut;
    private UIMaskedTexture _umt;

 //   [SerializeField] private bool isMyImage;
    //public UILabel ulDebug;

    private void Awake()
    {
        Debug.Log("roundcontroller reference taken");
        _roundController = GameObject.Find("LudoRoundController");
    }
    
    private void OnEnable()
    {
        StartCoroutine(Download());
    }
    IEnumerator Download()
    {
        if (PlayerPrefs.HasKey(StaticStrings.CustomProfilePic) && url == GameManager.Instance.AvatarURL)
        {
            UpdateCustomImage();
            yield break;
        }
        var request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        while (request.isDone == false)
        {
            yield return null;
        }

        if (request.error != null)
        {
            Debug.Log($"Error in downloading image in avatar is {request.error}");
        }
        else
        {
            _mTex = DownloadHandlerTexture.GetContent(request);
                    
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
            }
        }
    }

    void OnDestroy()
    {
        if (_mTex != null) Destroy(_mTex);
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
}
