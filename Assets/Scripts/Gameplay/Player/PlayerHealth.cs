using System;
using TNova.Events;
using UnityEngine;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerHealth : MonoBehaviour, ITarget
    {
        [SerializeField] private float maxHealth;

        public Action<float> OnDamageTake;
        public Action OnDeath;

        private float _currentHealth;
        private bool _isDead;

        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        private void Start()
        {
            GameEvents.RaisePlayerMaxHealthChanged(maxHealth);
        }

        public void TakeHit(float damage)
        {
            if(_isDead)
            {
                return;
            }

            _currentHealth -= damage;
            if(_currentHealth <= 0)
            {
                _isDead = true;
                OnDeath?.Invoke();
                GameEvents.RaiseOnPlayerDeath();
            }
            else
            {
                OnDamageTake?.Invoke(_currentHealth / maxHealth);
                GameEvents.RaisePlayerHealthChanged(_currentHealth);
            }
        }
    }
}
