using UnityEngine;

namespace TNova.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Points")]
        [SerializeField] protected Transform leftGrip;
        [SerializeField] protected Transform rightGrip;
        [SerializeField] protected Transform projectileSpawnPoint;

        [Header("Graphics")]
        [SerializeField] protected Sprite crosshair;

        protected bool isEngaged = false;
        public bool HandlerFacingRight { get; set; } = true;

        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, .1f);
        }

        public void SetWeaponEngagement(bool toEngage)
        {
            isEngaged = toEngage;
        }

        public Vector2 GetLeftGripPosition() => leftGrip.position;
        public Vector2 GetRightGripPosition() => rightGrip.position;
    }
}
