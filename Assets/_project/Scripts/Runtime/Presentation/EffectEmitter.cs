using UnityEngine;

namespace Rogalik
{
    // Optional inspector-wired UnityEvent receiver, not a component-searching VFX manager.
    public sealed class EffectEmitter : MonoBehaviour
    {
        [SerializeField] private GameObject _prefab;
        [SerializeField] private Transform _origin;
        [SerializeField] private Transform _effectsParent;
        [SerializeField, Min(0.01f)] private float _lifetime = 1f;

        public void Emit()
        {
            GameObject instance = Instantiate(_prefab, _origin.position, Quaternion.identity, _effectsParent);
            Destroy(instance, _lifetime);
        }
    }
}
