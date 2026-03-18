using System;
using UnityEngine;

public class HeadLineAnimation : MonoBehaviour
{
    [SerializeField] private HeadLines headLines;

    private UILabel _label;
    private const int Limit = 1000;
    private const float Speed = 100f;

    private void Awake()
    {
        _label = GetComponent<UILabel>();
        _label.text = headLines.GetHeadLine();
    }

    private void Update()
    {
        if (transform.localPosition.x > -Limit)
        {
            transform.localPosition += Vector3.left * Time.deltaTime*Speed;
        }
        else
        {
            _label.text = headLines.GetHeadLine();
            transform.localPosition = new Vector3(Limit, 0f, 0f);
        }
    }
}
