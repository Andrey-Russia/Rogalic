using UnityEngine;

namespace Rogalik
{
    [DefaultExecutionOrder(-50)]
    public sealed class PlayerAim : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private CombatActor _actor;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _muzzle;
        [SerializeField, Min(0f)] private float _muzzleDistance = 0.4f;
        public Vector2 Direction { get; private set; } = Vector2.down;

        private void Update()
        {
            if (!_actor.IsAlive || !_input.GameplayEnabled || Time.timeScale == 0f) return;
            Ray ray = _camera.ScreenPointToRay(_input.PointerPosition);
            var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, _actor.transform.position.z));
            if (!plane.Raycast(ray, out float distance)) return;
            Vector2 offset = (Vector2)ray.GetPoint(distance) - _actor.Position;
            if (offset.sqrMagnitude > 0.001f) Direction = offset.normalized;
            _actor.Facing = Direction;
            _muzzle.position = _actor.Position + Direction * _muzzleDistance;
        }
    }
}
