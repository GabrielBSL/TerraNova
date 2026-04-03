using System;
using UnityEngine;

namespace TNova.Gameplay.Enemy
{
    public class EnemyHealth : MonoBehaviour, ITarget
    {
        [SerializeField] private float health;

        /// <summary>
        /// gives the percentage of health left
        /// </summary>
        public Action<float> OnHealthChange;
        public Action OnDeath;

        private float _currentHealth;
        private bool _isDead;

        private void Awake()
        {
            _currentHealth = health;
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
                return;
            }

            OnHealthChange?.Invoke(_currentHealth / health);
        }
    }
}
