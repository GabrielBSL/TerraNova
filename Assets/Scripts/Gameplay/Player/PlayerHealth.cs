using UnityEngine;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour, IHealth
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        public void TakeDamage(float damage)
        {
            throw new System.NotImplementedException();
        }
    }
}
