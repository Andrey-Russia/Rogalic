using System.Collections.Generic;
using UnityEngine;

namespace Rogalik
{
    public sealed class SpikeTrap : MonoBehaviour
    {
        private enum Phase { Retracted, Warning, Active }
        [SerializeField] private Collider2D _area;
        [SerializeField] private CombatWorld _world;
        [SerializeField] private SpriteAnimator _view;
        [SerializeField] private LayerMask _targetLayers;
        [SerializeField, Min(0.1f)] private float _idleDuration = 2f;
        [SerializeField, Min(0.6f)] private float _warningDuration = 0.7f;
        [SerializeField, Min(0.1f)] private float _activeDuration = 1f;
        private readonly List<Collider2D> _overlaps = new();
        private readonly HashSet<CombatActor> _hitThisStep = new();
        private ContactFilter2D _filter;
        private Phase _phase;
        private float _phaseUntil;

        private void OnEnable()
        {
            _filter = new ContactFilter2D { useTriggers = false };
            _filter.SetLayerMask(_targetLayers);
            _phase = Phase.Retracted;
            _phaseUntil = Time.time + _idleDuration;
            _view.Play("Retracted");
        }

        private void FixedUpdate()
        {
            if (Time.time >= _phaseUntil)
            {
                if (_phase == Phase.Retracted)
                {
                    _phase = Phase.Warning;
                    _phaseUntil = Time.time + _warningDuration;
                    _view.Play("Warning");
                }
                else if (_phase == Phase.Warning)
                {
                    _phase = Phase.Active;
                    _phaseUntil = Time.time + _activeDuration;
                    _view.Play("Active");
                }
                else
                {
                    _phase = Phase.Retracted;
                    _phaseUntil = Time.time + _idleDuration;
                    _view.Play("Retracted");
                }
            }
            if (_phase != Phase.Active) return;
            _area.Overlap(_filter, _overlaps);
            _hitThisStep.Clear();
            foreach (Collider2D collider in _overlaps)
                if (_world.TryResolve(collider, out CombatActor actor) && actor.Faction == Faction.Player
                    && _hitThisStep.Add(actor)) actor.TryTakeDamage(new DamageInfo(1f, transform.position));
        }
    }
}
