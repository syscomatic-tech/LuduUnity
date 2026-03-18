using UnityEngine;

public class GameSelection : MonoBehaviour
{
    public void HandleSelectSoloMode()
    {
        GameManager.Instance._GameType = GameType.solo;
    }
    public void HandleSelectTeamMode()
    {
        GameManager.Instance._GameType = GameType.team;
    }
    public void HandleSelectTwoPlayerMode()
    {
        GameManager.Instance._GamePlayType = GamePlayType.two;
    }

    public void HandleSelectThreePlayerMode()
    {
        GameManager.Instance._GamePlayType = GamePlayType.three;
    }
    public void HandleSelectFourPlayerMode()
    {
        GameManager.Instance._GamePlayType = GamePlayType.four;
    }
}
