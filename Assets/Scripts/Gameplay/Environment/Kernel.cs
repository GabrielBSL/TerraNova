using TNova.Core.Abilities;
using TNova.Core.Coroutines;
using TNova.Core.Effects;
using TNova.Events;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Environment
{
    public class Kernel : Item
    {
        [Header("Graphics")]
        [SerializeField] private Sprite kernelIcon;

        [Header("Timers")]
        [SerializeField] private float duration;
        [SerializeField] private float cooldown;

        [Header("Abilities and Effects")]
        [SerializeField] private AbilityActivator onActivate;
        [SerializeField] private EffectApplier onEquip;

        private bool _onCooldown;

        public override void GetAddedToPlayer(PlayerInteractionHandler player)
        {
            if (player.TryGetComponent(out PlayerInventory playerInventory))
            {
                _onCooldown = false;
                playerInventory.AddKernel(this);
            }
        }

        public void Apply(PlayerInventory playerInventory)
        {
            onEquip.Apply(playerInventory.gameObject);
        }

        public void UseAbility(PlayerInventory playerInventory)
        {
            if (_onCooldown)
            {
                return;
            }

            _onCooldown = true;
            onActivate.Activate(playerInventory.gameObject, duration);
            GameEvents.RaisePlayerAbilityUsed(cooldown);
            CoroutineManager.InvokeOnEnd(cooldown, () => { _onCooldown = false; });
        }

        public Sprite GetAbilityIcon()
        {
            return kernelIcon;
        }
        public override ItemType GetItemType()
        {
            return ItemType.kernel;
        }
    }
}