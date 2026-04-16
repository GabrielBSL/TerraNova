using TNova.Core.Attributes;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Item : MonoBehaviour
    {
        [Header("Common")]
        [SerializeField] private string itemName;
        [SerializeField] [TextArea(3, 10)] private string itemDescription;
        [SerializeField] private Rarity rarity;
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Item Pool")]
        [SerializeField] private bool inItemPool;
        [SerializeField] [ShowIf(nameof(inItemPool), true)] private ItemPool itemPool;
        [SerializeField] [ShowIf(nameof(inItemPool), true)] private bool isRepeatable;

        public virtual void GetAddedToPlayer(PlayerInteractionHandler player)
        {

        }

        public string GetItemName()
        {
            return itemName;
        }
        public string GetItemDescription()
        {
            return itemDescription;
        }
        public Rarity GetRarity()
        {
            return rarity;
        }
        public Sprite GetSprite()
        {
            return spriteRenderer.sprite;
        }
        public bool GetInItemPool()
        {
            return inItemPool;
        }
        public ItemPool GetItemPool()
        {
            return itemPool;
        }
        public bool GetIsRepeatable()
        {
            return isRepeatable;
        }
        public virtual ItemType GetItemType()
        {
            return ItemType.any;
        }
    }
}
