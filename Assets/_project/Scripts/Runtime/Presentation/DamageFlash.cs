using System.Collections;
using UnityEngine;

namespace Rogalik
{
    public sealed class DamageFlash : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Color _color = new(1f, 0.3f, 0.25f);
        [SerializeField, Min(0.01f)] private float _duration = 0.12f;
        private Color _original;
        private Coroutine _routine;
        private void Awake() => _original = _renderer.color;
        private void OnEnable() => _health.Damaged += Flash;
        private void OnDisable()
        {
            _health.Damaged -= Flash;
            if (_routine != null) StopCoroutine(_routine);
            _renderer.color = _original;
        }
        public void Flash()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Animate());
        }
        private IEnumerator Animate()
        {
            _renderer.color = _color;
            yield return new WaitForSeconds(_duration);
            _renderer.color = _original;
            _routine = null;
        }
    }
}
