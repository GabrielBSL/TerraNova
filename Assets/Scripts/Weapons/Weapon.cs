using UnityEngine;

namespace TNova.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Points")]
        [SerializeField] protected Transform leftGrip;
        [SerializeField] protected Transform rightGrip;
        [SerializeField] protected Transform projectileSpawnPoint;

        protected bool isActive = false;
        public bool HandlerFacingRight { get; set; }

        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, .1f);
        }

        public void SetWeaponActivation(bool toActivate)
        {
            isActive = toActivate;
        }

        public Vector2 GetLeftGripPosition() => leftGrip.position;
        public Vector2 GetRightGripPosition() => rightGrip.position;
    }
}
