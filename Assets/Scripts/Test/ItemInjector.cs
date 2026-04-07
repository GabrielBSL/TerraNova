using TNova.Gameplay.Environment;
using UnityEngine;

namespace TNova.Test
{
    public class ItemInjector : MonoBehaviour
    {
        [SerializeField] private Item itemToInject;

        private Collectable _collectable;

        private void Awake()
        {
            TryGetComponent(out _collectable);
        }

        private void Start()
        {
            
        }
    }
}
