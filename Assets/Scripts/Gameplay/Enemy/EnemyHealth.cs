using System;
using UnityEngine;

namespace TNova.Gameplay.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyHealth : MonoBehaviour, ITarget
    {
        [SerializeField] private float maxHealth;

        /// <summary>
        /// gives the percentage of health left
        /// </summary>
        public Action<float> OnDamageTake;
        public Action OnDeath;

        private float _currentHealth;
        private bool _isDead;

        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        public void TakeHit(float damage)
        {
            if(_isDead)
            {
                return;
            }

            _currentHealth -= damage;

            if (Mathf.Approximately(_currentHealth, 0))
            {
                _isDead = true;
                OnDeath?.Invoke();
            }
            else
            {
                OnDamageTake?.Invoke(_currentHealth / maxHealth);
            }
        }
    }
}
