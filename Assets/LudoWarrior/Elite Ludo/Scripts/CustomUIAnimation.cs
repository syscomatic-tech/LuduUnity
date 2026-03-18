using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class CustomUIAnimation : MonoBehaviour
{
    [SerializeField]
    int defaultTypeIndex = 0;
    Type defaulttype;

    [SerializeField]
    GameObject target;

    RectTransform rectTransform;
    Vector2 startPos;

    [HideInInspector]
    public enum Type
    {
        slideRight,
        slideLeft
    }
    // Start is called before the first frame update

    private void OnEnable()
    {
        rectTransform = target.GetComponent<RectTransform>();
        startPos = new Vector2(-916f, 0);
        AnimationSetup(defaultTypeIndex);
       
    }

    private void OnDisable()
    {
        rectTransform.position = new Vector2( startPos.x,rectTransform.position.y);
    }


    public void AnimationSetup(int tpeIndex)
    {
        selectTypebyIndex(tpeIndex);
        switch (defaulttype)
        {
            case Type.slideRight:
                StartCoroutine(MoveToRight());
                    break;
            case Type.slideLeft:
                StartCoroutine(MoveToLeft());
                break;
        }
    }

    private IEnumerator MoveToRight()
    {
        rectTransform.DOAnchorPos(new Vector2(50, 0), 0.3f,false).SetEase(Ease.OutQuad);
        yield return new WaitForSeconds(0.3f);
        rectTransform.DOAnchorPos(new Vector2(0, 0), 0.05f,false).SetEase(Ease.OutQuad);
    }
    
    private IEnumerator MoveToLeft()
    {
        rectTransform.DOAnchorPos(new Vector2(50, 0), 0.2f,false).SetEase(Ease.OutQuad);
        yield return new WaitForSeconds(0.3f);
        rectTransform.DOAnchorPos(new Vector2(startPos.x,0), 0.3f, false).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            rectTransform.gameObject.SetActive(false);
        });
    }

    private void selectTypebyIndex(int typeIndex)
    {
        switch (typeIndex)
        {
            case 0: defaulttype= Type.slideRight; break;
            case 1:defaulttype = Type.slideLeft;break;
        }
    }



}
