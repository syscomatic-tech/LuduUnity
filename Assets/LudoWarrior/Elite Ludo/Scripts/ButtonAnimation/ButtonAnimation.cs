using UnityEngine;
using DG.Tweening;
public class ButtonAnimation : MonoBehaviour
{

    bool didAgain = false;
    RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        Invoke("EnableBool", Random.Range(0, 4));

    }

    // Update is called once per frame
    void Update()
    {
        if (didAgain)
        {
            didAgain = false;
            rectTransform.DOPunchScale(new Vector2(0.02f, 0.02f),7f,5).SetEase(Ease.OutElastic).OnComplete(() =>
            {
                didAgain = true;
            });
        }
    }

    void EnableBool()
    {
        didAgain = true;
    }
}
