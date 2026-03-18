using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamTag : MonoBehaviour
{
    public int teamTag;

    public bool CheckTagForKilling(int player)
    {
        return (player == teamTag);
    }
}
