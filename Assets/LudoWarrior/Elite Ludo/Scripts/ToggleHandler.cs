using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ToggleHandler : MonoBehaviour
{
    [SerializeField]
    List<GameObject> gameObjects;
    [SerializeField]
    List<int> indicesOfEnabledObjects;

    bool didFound=false;

    public void ToggleToEnableDisable()
    {

        for(int i = 0; i < gameObjects.Count; i++)
        {
            didFound = false;
            foreach(int ind in indicesOfEnabledObjects)
            {
                if (ind == i)
                {
                    didFound = true;
                
                }
             
                
            }
            if (didFound)
            {
                gameObjects[i].SetActive(true);
            }
            else
            {
                gameObjects[i].SetActive(false);
            }
        }
    }








}
