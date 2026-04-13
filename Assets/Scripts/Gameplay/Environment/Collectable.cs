using System;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Collectable : Interactable
    {
        private Item _item;

        public void InjectItem(Item itemToInject)
        {
            _item = itemToInject;
            interactableRenderer.sprite = itemToInject.GetSprite();
        }

        public override void Interact(PlayerInteractionHandler player)
        {
            _item.GetAddedToPlayer(player);
            Destroy(gameObject);
        }
    }
}