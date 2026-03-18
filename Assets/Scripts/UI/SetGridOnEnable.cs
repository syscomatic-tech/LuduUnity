using UnityEngine;

namespace UI
{
    public class SetGridOnEnable : MonoBehaviour
    {
        private UIGrid _grid;

        private void OnEnable()
        {
            Invoke(nameof(SetGrid),0.5f);
        }

        private void SetGrid()
        {
            _grid = GetComponent<UIGrid>();
            _grid.enabled = true;
        }
    }
}
