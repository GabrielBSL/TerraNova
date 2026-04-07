using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Item : MonoBehaviour
    {
        [Header("Description")]
        [SerializeField] private string itemName;
        [SerializeField] private string itemDescription;
        [SerializeField] private Rarity rarity;
        [SerializeField] private SpriteRenderer spriteRenderer;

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
    }
}
