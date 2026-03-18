using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardItem : MonoBehaviour
{
    public Text userNameText;
    public Text winAmountText;
    public Text indexText;
    public Sprite[] top3Image;
    public GameObject tag;
    public void SetData(string index,string username, string winamount)
    {
        if (index == "1")
        {
            tag.GetComponent<Image>().enabled = true;
            //this.GetComponent<Image>().sprite = top3Image[0];
        }
        else if (index == "2")
        {
            tag.GetComponent<Image>().enabled = true;
            //this.GetComponent<Image>().sprite = top3Image[1];
        }
        else if (index == "3")
        {
            tag.GetComponent<Image>().enabled = true;
            //this.GetComponent<Image>().sprite = top3Image[2];
        }
        indexText.text = index;
        userNameText.text = username;
        winAmountText.text = winamount;
    }
}
