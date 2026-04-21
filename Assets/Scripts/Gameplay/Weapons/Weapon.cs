using System.Collections.Generic;
using TNova.Gameplay.Environment;
using TNova.Gameplay.Player;
using UnityEngine;

namespace TNova.Gameplay.Weapons
{
    public class Weapon : Item
    {
        [Header("Points")]
        [SerializeField] protected Transform leftGrip;
        [SerializeField] protected Transform rightGrip;
        [SerializeField] protected Transform projectileSpawnPoint;

        [Header("General")]
        [SerializeField] protected bool autoReloadWhenDepleted = true;
        [SerializeField] protected bool maxAttachmentAmount = 3;

        [Header("Graphics")]
        [SerializeField] protected Sprite crosshair;

        protected bool isEngaged = false;
        protected bool isReloading = false;
        protected bool toConsumeWeapon = true;

        protected List<Attachment> attachments;

        public bool HandlerFacingRight { get; set; } = true;

        public virtual void ForceReload() { }
        public void SetWeaponEngagement(bool toEngage)
        {
            isEngaged = toEngage;
        }
        public void SetWeaponConsumption(bool toConsume)
        {
            toConsumeWeapon = toConsume;
        }

        public override void GetAddedToPlayer(PlayerInteractionHandler player)
        {
            base.GetAddedToPlayer(player);
            if (player.TryGetComponent(out PlayerWeaponHandler playerWeaponHandler))
            {
                playerWeaponHandler.AddWeaponToList(this);
            }
        }
        public override ItemType GetItemType()
        {
            return ItemType.weapon;
        }

        public Vector2 GetLeftGripPosition() => leftGrip.position;
        public Vector2 GetRightGripPosition() => rightGrip.position;

        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, .1f);
        }
    }
}
