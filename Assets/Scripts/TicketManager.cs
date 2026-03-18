using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TicketManager : MonoBehaviour
{
    public GameObject[] OnObjects;
    void Start()
    {
        
    }

    bool clickcheck = false;
    public void OnClickIssue(GameObject obj)
    {
        for (int i = 0; i < OnObjects.Length; i++)
            OnObjects[i].SetActive(false);

        if (clickcheck == false)
        {
            obj.transform.Find("On").gameObject.SetActive(true);
            clickcheck = true;
        }
        else
        {
            obj.transform.Find("On").gameObject.SetActive(false);
            clickcheck = false;
        }
    }


    bool finishCalcul = false;
    void Update()
    {
        for (int i = 0; i < OnObjects.Length; i++)
        {
            if (OnObjects[i].activeSelf)
            {
                OnObjects[i].transform.parent.Find("DownArrow").gameObject.SetActive(false);

                //if (i == 4)
                //    return;
                //if (finishCalcul == true)
                //    return;

                //for (int j = i + 1; j < OnObjects.Length; j++)
                //{
                //    OnObjects[j].transform.parent.GetComponent<Transform>().localPosition =
                //        new Vector2(0, OnObjects[j].transform.parent.GetComponent<Transform>().localPosition.y - OnObjects[i].GetComponent<UISprite>().height);
                //}
                //finishCalcul = true;
            }
            else
            {                
                OnObjects[i].transform.parent.Find("DownArrow").gameObject.SetActive(true);
            }
        }
    }
}
