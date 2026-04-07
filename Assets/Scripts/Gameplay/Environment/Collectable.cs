using System;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Collectable : Interactable
    {
        private Item _item;

        public void InjectItem(Item itemToInject)
        {
            _item = itemToInject;
            DisplayItem();
        }

        private void DisplayItem()
        {
            
        }
    }
}