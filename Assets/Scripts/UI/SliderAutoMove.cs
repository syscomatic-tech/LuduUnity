using UnityEngine;

public class SliderAutoMove : MonoBehaviour
{
    [SerializeField] private Transform _sliderGrid;
    [SerializeField] private bool isMoving;
    private float moveAmount;
    void Start()
    {
        Invoke(nameof(MoveSlider), 5f);
        //   MoveSlider();
    }
    private void Update()
    {
        if(isMoving)
        {
            if (_sliderGrid != null)
            {
                if (Vector3.Distance(_sliderGrid.localPosition, new Vector3(moveAmount, 113, 0f)) > 0.1f)
                {
                    _sliderGrid.localPosition = Vector3.MoveTowards(_sliderGrid.localPosition,
                        new Vector3(moveAmount, 113, 0f), 7500f * Time.deltaTime);
                }
                else
                {
                    isMoving = false;
                }
            }
        }
    }

    private void MoveSlider()
    {
        int childAmount = _sliderGrid.childCount-1;
        if(moveAmount <= -childAmount * 820)
        {
            moveAmount = 0;
            Invoke(nameof(MoveSlider), childAmount * 5f);
        }
        else
        {
            moveAmount -= 820f;
            Invoke(nameof(MoveSlider), 10f);
        }
        isMoving = true;
    }

}