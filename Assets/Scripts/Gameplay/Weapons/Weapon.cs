using TNova.Gameplay.Environment;
using UnityEngine;

namespace TNova.Gameplay.Weapons
{
    public class Weapon : Item
    {
        [Header("Points")]
        [SerializeField] protected Transform leftGrip;
        [SerializeField] protected Transform rightGrip;
        [SerializeField] protected Transform projectileSpawnPoint;

        [Header("Graphics")]
        [SerializeField] protected Sprite crosshair;

        protected bool isEngaged = false;
        protected bool isReloading = false;
        public bool HandlerFacingRight { get; set; } = true;

        public virtual void ForceReload() { }
        public void SetWeaponEngagement(bool toEngage)
        {
            isEngaged = toEngage;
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
