using UnityEngine;

namespace Rogalik
{
    public sealed class AimReticle : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private RectTransform _canvas;
        [SerializeField] private RectTransform _reticle;
        [SerializeField] private GameObject _visual;
        private void LateUpdate()
        {
            bool visible = _input.GameplayEnabled && Time.timeScale > 0f;
            _visual.SetActive(visible);
            Cursor.visible = !visible;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, _input.PointerPosition, null, out Vector2 point))
                _reticle.localPosition = point;
        }
        private void OnDisable() => Cursor.visible = true;
    }
}
