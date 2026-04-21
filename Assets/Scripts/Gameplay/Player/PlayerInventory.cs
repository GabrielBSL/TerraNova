using System.Collections.Generic;
using TNova.Events;
using TNova.Gameplay.Environment;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Consumables")]
        [SerializeField] private int maxConsumablesAmount;

        [Header("Input Actions")]
        [SerializeField] private InputAction useAbility;
        [SerializeField] private InputAction useConsumableAction;
        [SerializeField] private InputAction changeConsumableAction;

        private List<Attachment> _attachments = new List<Attachment>();
        private List<Consumable> _consumables = new List<Consumable>();
        private List<Augment> _augments = new List<Augment>();
        private Consumable _currentConsumable;
        private Kernel _currentKernel;

        private void Start()
        {
            GameEvents.RaisePlayerConsumableHighlight(null);
            GameEvents.RaiseNewPlayerAbility(null); 

            useConsumableAction.performed += _ => UseConsumable();
            changeConsumableAction.performed += _ => ChangeConsumable();
            useAbility.performed += _ => UseKernelAbility();
        }

        private void OnEnable()
        {
            useConsumableAction.Enable();
            changeConsumableAction.Enable();
            useAbility.Enable();
        }
        private void OnDisable()
        {
            useConsumableAction.Disable();
            changeConsumableAction.Disable();
            useAbility.Disable();
        }

        // Consumable related functions
        #region Consumable
        public void AddConsumable(Consumable consumable)
        {
            if(consumable == null || _consumables.Count >= maxConsumablesAmount)
            {
                return;
            }

            _currentConsumable = consumable;
            _consumables.Add(consumable);
            GameEvents.RaisePlayerConsumableHighlight(_currentConsumable.GetSprite());
        }
        public void UseConsumable()
        {
            if(_currentConsumable == null)
            {
                return;
            }

            int consumableIndex = _consumables.IndexOf(_currentConsumable);

            _currentConsumable.Consume(this);
            _consumables.Remove(_currentConsumable);

            //Check if list of consumables is empty and, if not
            if(_consumables.Count == 0)
            {
                _currentConsumable = null;
                GameEvents.RaisePlayerConsumableHighlight(null);
                return;
            }
            if(consumableIndex == _consumables.Count) 
            {
                consumableIndex--;
            }

            _currentConsumable = _consumables[consumableIndex];
            GameEvents.RaisePlayerConsumableHighlight(_currentConsumable.GetSprite());
        }
        public void ChangeConsumable()
        {
             int consumableIndex = _consumables.IndexOf(_currentConsumable);

            //If _currentConsumable is not on the list (should not be possible)
            if (consumableIndex == -1)
            {
                return;
            }

            //Simple wrap line, if it goes equal or beyond the current amount of consumables, it wraps to 0
            int newConsumableIndex = (consumableIndex + 1) % _consumables.Count;

            _currentConsumable = _consumables[newConsumableIndex];
            GameEvents.RaisePlayerConsumableHighlight(_currentConsumable.GetSprite());
        }
        #endregion

        // Augment related functions
        #region Augments
        public void AddAugment(Augment newAugment)
        {
            _augments.Add(newAugment);
            newAugment.Apply(this);
        }
        #endregion

        // Attachment related functions
        #region Attachments
        public void AddAttachment(Attachment newAttachment)
        {
            _attachments.Add(newAttachment);
        }
        #endregion

        // Kernel related functions
        #region Kernel
        public void AddKernel(Kernel newKernel)
        {
            /*
             * Add code to remove the current kernel if new one is added
             */

            GameEvents.RaiseNewPlayerAbility(newKernel.GetAbilityIcon());
            _currentKernel = newKernel;
            _currentKernel.Apply(this);
        }
        public void UseKernelAbility()
        {
            if(_currentKernel == null)
            {
                return;
            }
            _currentKernel.UseAbility(this);
        }
        #endregion
    }
}
