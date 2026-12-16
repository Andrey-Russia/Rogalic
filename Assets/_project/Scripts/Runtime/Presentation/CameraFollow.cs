using UnityEngine;

namespace Rogalik
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private Transform _target;
        [SerializeField, Min(0f)] private float _smoothTime = 0.08f;
        private Vector3 _velocity;

        private void LateUpdate()
        {
            Vector3 position = _target.position;
            position.z = _cameraTransform.position.z;
            _cameraTransform.position = Vector3.SmoothDamp(_cameraTransform.position, position,
                ref _velocity, _smoothTime);
        }

        public void Snap()
        {
            Vector3 position = _target.position;
            position.z = _cameraTransform.position.z;
            _cameraTransform.position = position;
            _velocity = Vector3.zero;
        }
    }
}
