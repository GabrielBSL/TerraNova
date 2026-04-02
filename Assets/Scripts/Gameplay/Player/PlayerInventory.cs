using UnityEngine;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInventory : MonoBehaviour
    {
        private PlayerController _controller;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }
    }
}
