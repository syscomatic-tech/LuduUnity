
using UnityEngine;

public class ImgUrlLink : MonoBehaviour
{
    public string UrlLink;
    public Transform ImageObject;

    public void OpenLink()
    {
        Application.OpenURL(UrlLink);
    }

    public void CloseButton()
    {
        Destroy(ImageObject.parent.transform);
    }
}
