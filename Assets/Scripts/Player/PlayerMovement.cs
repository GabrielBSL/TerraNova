using UnityEngine;

namespace TNova.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }
    }
}
