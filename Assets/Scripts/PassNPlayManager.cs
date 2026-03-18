using UnityEngine;

public class PassNPlayManager : MonoBehaviour
{
    public void SelectNumberOfPlayers(int numberOfPlayers)
    {
        if (numberOfPlayers == 2)
        {
            GameManager.Instance._GamePlayType = GamePlayType.two;
        }
        else if(numberOfPlayers == 3)
        {
            GameManager.Instance._GamePlayType = GamePlayType.three;
        }
        else if (numberOfPlayers == 4)
        {
            GameManager.Instance._GamePlayType = GamePlayType.four;
        }
    }
}
