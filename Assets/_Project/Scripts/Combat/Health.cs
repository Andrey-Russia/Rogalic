using UnityEngine;
using UnityEngine.Events;
using System;

namespace GunSurprise.Combat
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField] private float _maxHealth = 20f;

        [SerializeField] private UnityEvent _onDied = new UnityEvent();

        public float MaxHealth => _maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0f;
        public event Action Changed;

        private void Awake()
        {
            ResetHealth();
        }

        public void TakeDamage(float damage)
        {
            if (IsDead || damage <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
            Changed?.Invoke();

            if (IsDead)
            {
                _onDied.Invoke();
            }
        }

        public void ResetHealth()
        {
            CurrentHealth = _maxHealth;
            Changed?.Invoke();
        }

#if UNITY_EDITOR
        [ContextMenu("Debug/Take 5 Damage")]
        private void TakeTestDamage()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            TakeDamage(5f);

            Debug.Log($"HP: {CurrentHealth}/{MaxHealth}, IsDead: {IsDead}", this);
        }
#endif
    }
}