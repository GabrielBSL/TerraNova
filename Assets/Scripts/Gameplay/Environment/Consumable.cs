using TNova.Core.Effects;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Consumable : Item
    {
        [Header("Effects")]
        [SerializeField] private EffectApplier onConsume;

        public override void GetAddedToPlayer(PlayerInteractionHandler player)
        {
            base.GetAddedToPlayer(player);

            if(player.TryGetComponent(out PlayerInventory playerInventory))
            {
                playerInventory.AddConsumable(this);
            }
        }

        public void Consume(PlayerInventory playerInventory)
        {
            onConsume.Apply(playerInventory.gameObject);
        }

        public override ItemType GetItemType()
        {
            return ItemType.consumable;
        }
    }
}
