using UnityEngine;

namespace Rogalik
{
    public sealed class AttackWarning : MonoBehaviour
    {
        [SerializeField] private LineRenderer _line;
        [SerializeField, Min(8)] private int _segments = 32;
        public void Show(float radius)
        {
            _line.useWorldSpace = false;
            _line.loop = true;
            _line.positionCount = _segments;
            for (int index = 0; index < _segments; index++)
            {
                float angle = index * Mathf.PI * 2f / _segments;
                _line.SetPosition(index, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
        }
    }
}
