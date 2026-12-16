using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    // Explicitly assigned colliders are registered by CombatActor.
    // Resolving a physics hit does not search for components or children.
    public sealed class CombatWorld : MonoBehaviour
    {
        [SerializeField] private GameObject _areaEffect;
        [SerializeField] private Transform _effectsParent;
        private readonly Dictionary<Collider2D, CombatActor> _receivers = new();
        private readonly HashSet<CombatActor> _actors = new();

        public void Register(CombatActor actor, Collider2D[] colliders)
        {
            _actors.Add(actor);
            foreach (Collider2D collider in colliders)
                if (collider != null) _receivers.Add(collider, actor);
        }

        public void Unregister(CombatActor actor, Collider2D[] colliders)
        {
            _actors.Remove(actor);
            foreach (Collider2D collider in colliders)
                if (collider != null && _receivers.TryGetValue(collider, out CombatActor value)
                    && value == actor) _receivers.Remove(collider);
        }

        public bool TryResolve(Collider2D collider, out CombatActor actor) =>
            _receivers.TryGetValue(collider, out actor);

        public void DamageArea(Vector2 center, float radius, float damage, Faction source)
        {
            if (_areaEffect != null)
            {
                GameObject effect = Instantiate(_areaEffect, center, Quaternion.identity, _effectsParent);
                effect.transform.localScale = Vector3.one * Mathf.Min(radius * 2f, 6f);
            }
            // Snapshot: damage listeners may disable actors and change registrations.
            var snapshot = new List<CombatActor>(_actors);
            foreach (CombatActor actor in snapshot)
            {
                if (actor != null && actor.isActiveAndEnabled && actor.IsAlive
                    && actor.Faction != source
                    && Vector2.SqrMagnitude(actor.Position - center) <= radius * radius)
                    actor.TryTakeDamage(new DamageInfo(damage, center));
            }
        }
    }
}
