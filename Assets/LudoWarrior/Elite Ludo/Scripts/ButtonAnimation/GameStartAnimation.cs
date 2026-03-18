using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Runtime.ExceptionServices;

public class GameStartAnimation : MonoBehaviour
{
    [SerializeField]
    Text Number, GameTxt, StartText;
    [SerializeField]
    GameObject GuiController;
    [SerializeField]
    GameObject firstringfAnimObj, CourtBorderObject, ArrowObject;
    [SerializeField]
    GameObject timer;
    bool didTimerOn = false;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(StartAnimation());
        ArrowObject.transform.GetChild(0).gameObject.SetActive(false);

        timer.GetComponent<UpdatePlayerTimer>().enabled = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (!didTimerOn)
        {
            if (timer.GetComponent<UpdatePlayerTimer>().enabled)
            {
                timer.GetComponent<UpdatePlayerTimer>().enabled = false;
            }
        }
    }


    private void MoveAnimation(RectTransform rect,float endPos,float moveTime)
    {
        rect.DOLocalMoveX(endPos, moveTime).SetEase(Ease.Linear).OnComplete(() =>
        {
            rect.GetComponent<Text>().DOFade(0, 1).OnComplete(() =>
            {
                didTimerOn = true;
                gameObject.SetActive(false);
                firstringfAnimObj.SetActive(true);
                CourtBorderObject.SetActive(true);
                ArrowObject.transform.GetChild(0).gameObject.SetActive(true);
                timer.GetComponent<UpdatePlayerTimer>().enabled = true ;

            });
        });
    }
    
    private void NumAnimation(RectTransform rect, Vector3 endScale)
    {
        rect.DOScale(endScale, 1f);
    }
    private IEnumerator StartAnimation()
    {
        Number.GetComponent<RectTransform>().localScale = new Vector2(1, 1);
        Number.text = "3";
        Number.GetComponent<RectTransform>().DOScale(new Vector3(0.5f, 0.5f), 1f).OnComplete(() =>
        {
            Number.GetComponent<RectTransform>().gameObject.SetActive(false);
        });
        yield return new WaitForSeconds(1.2f);
        Number.GetComponent<RectTransform>().localScale = new Vector2(1, 1);
        Number.GetComponent<RectTransform>().gameObject.SetActive(true);
        Number.text = "2";
        Number.GetComponent<RectTransform>().DOScale(new Vector3(0.5f, 0.5f), 1f).OnComplete(() =>
        {
            Number.GetComponent<RectTransform>().gameObject.SetActive(false);
        });
        yield return new WaitForSeconds(1.2f);
        Number.GetComponent<RectTransform>().localScale = new Vector2(1, 1);
        Number.GetComponent<RectTransform>().gameObject.SetActive(true);
        Number.text = "1";
        Number.GetComponent<RectTransform>().DOScale(new Vector3(0.5f, 0.5f), 1f).OnComplete(() =>
        {
            Number.GetComponent<RectTransform>().gameObject.SetActive(false);
            MoveAnimation(GameTxt.GetComponent<RectTransform>(), -150, 0.5f);
            MoveAnimation(StartText.GetComponent<RectTransform>(), 150, 0.5f);


        });
        yield return new WaitForSeconds(1f);
        GuiController.SetActive(true);

    }
}
