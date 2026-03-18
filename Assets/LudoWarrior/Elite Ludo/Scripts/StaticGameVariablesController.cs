using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticGameVariablesController : MonoBehaviour
{

    public Sprite[] avatars;

    public Sprite[] emoji;

    public int emojiPerPack = 12;
    public int packsCount = 6;

    public GameObject appUpdatePopup;
    [SerializeField]
    bool didOffline;
    void Start()
    {
        DontDestroyOnLoad(transform.gameObject);
        // if (!didOffline)
        // {
        //     StartCoroutine(appUpdatePopup.GetComponent<AppUpdatePopup>().CheckVersion());
        // }
    }
    
    public void destroy()
    {
        if (this.gameObject != null)
            DestroyImmediate(this.gameObject);
    }
}
