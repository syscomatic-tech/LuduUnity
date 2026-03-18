using System.Collections.Generic;
using UnityEngine;

public class Sorter : MonoBehaviour
{
    public Transform Holder;

    /*
        int mp = returnMonthNUmber(Holder.GetChild(p).GetComponent<TransactionItem>().Month);
        int tp = Holder.GetChild(p).GetComponent<TransactionItem>().Tim;
        int d = Holder.GetChild(0).GetComponent<TransactionItem>().Day;

                int m = returnMonthNUmber(Holder.GetChild(0).GetComponent<TransactionItem>().Month);
                int t = Holder.GetChild(0).GetComponent<TransactionItem>().Tim;


    */


    [SerializeField] public List<int> child = new();

    public void Sort()
    {
        var grid = GetComponent<UIGrid>();
        grid.enabled = false;
        
        for (var p = 0; p < Holder.childCount; p++)
        {
                Holder.GetChild(p).name = Holder.GetChild(p).GetComponent<TransactionItem>().Dates.ToString();
        }
        grid.enabled = true;
        gameObject.SetActive(true);

        for (var i = 0; i < Holder.childCount; i++)
        {
            child.Add(Holder.GetChild(i).GetComponent<TransactionItem>().Dates);
        }
        child.Sort();

        gameObject.SetActive(false);
        
        for (int i = 0; i < child.Count; i++)
        {
            for (int j = 0; j < Holder.childCount; j++)
            {
                if (Holder.GetChild(j).GetComponent<TransactionItem>().Dates == child[i])
                {
                    Holder.GetChild(j).name = Holder.GetChild(j).GetComponent<TransactionItem>().Dates.ToString();
                    Holder.GetChild(j).SetSiblingIndex(i);
                }
            }
        }
        grid.enabled = true;
        gameObject.SetActive(true);
    }
}
