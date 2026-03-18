using UnityEngine;

public class UpdateCoins : MonoBehaviour
{
    public UILabel Coin;
    
    void Update()
    {
        GetComponent<UILabel>().text = (GameManager.Instance.Points + GameManager.Instance.Ant).ToString();
    }
}
