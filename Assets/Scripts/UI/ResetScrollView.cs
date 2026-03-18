using UnityEngine;

public class ResetScrollView : MonoBehaviour
{
   private UIScrollView _scrollView;

   private void Awake()
   {
      _scrollView = GetComponent<UIScrollView>();
   }

   private void OnEnable()
   {
      Invoke(nameof(ResetScroll),0.25f);
   }

   private void ResetScroll()
   {
      _scrollView.ResetPosition();
   }
}
