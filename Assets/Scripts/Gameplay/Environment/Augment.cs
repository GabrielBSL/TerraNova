using TNova.Core.Effects;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Augment : Item
    {
        [Header("Effects")]
        [SerializeField] [Range(1, 10)] private int maxStack;
        [SerializeField] private EffectApplier onApply;

        private int _currentStack = 0;

        public override void GetAddedToPlayer(PlayerInteractionHandler player)
        {
            if(_currentStack >= maxStack)
            {
                return;
            }

            base.GetAddedToPlayer(player);

            if (player.TryGetComponent(out PlayerInventory playerInventory))
            {
                playerInventory.AddAugment(this);
            }
        }

        public void Apply(PlayerInventory playerInventory)
        {
            _currentStack++;
            onApply.Apply(playerInventory.gameObject);
        }

        public override ItemType GetItemType()
        {
            return ItemType.augment;
        }
    }
}