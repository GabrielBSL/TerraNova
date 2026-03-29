using UnityEngine;

namespace TNova.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }
    }
}
