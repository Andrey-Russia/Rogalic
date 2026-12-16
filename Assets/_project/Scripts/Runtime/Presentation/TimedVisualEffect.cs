using UnityEngine;

namespace Rogalik
{
    public sealed class TimedVisualEffect : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _lifetime = 0.7f;
        private void OnEnable() => Destroy(gameObject, _lifetime);
    }
}
