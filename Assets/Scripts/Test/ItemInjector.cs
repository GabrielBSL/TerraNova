using TNova.Core.Attributes;
using TNova.Gameplay.Environment;
using TNova.Gameplay.Managers;
using UnityEngine;

namespace TNova.Test
{
    public class ItemInjector : MonoBehaviour
    {
        [Header("Inject by attributes")]
        [SerializeField] private bool searchByAttributes;
        [SerializeField] [ShowIf(nameof(searchByAttributes), true)] private ItemPool itemPool;
        [SerializeField] [ShowIf(nameof(searchByAttributes), true)] private ItemType itemType;
        [SerializeField] [ShowIf(nameof(searchByAttributes), true)] private Rarity rarity;

        [Header("Direct")]
        [SerializeField] private Item itemToInject;

        private void Start()
        {
            TryGetComponent(out Collectable collectable);

            if(searchByAttributes)
            {
                Item foundItem = ItemPoolManager.GetItem(itemType, itemPool, rarity);
                collectable.InjectItem(foundItem);
            }
            else
            {
                collectable.InjectItem(itemToInject);
            }
            Destroy(this);
        }
    }
}
