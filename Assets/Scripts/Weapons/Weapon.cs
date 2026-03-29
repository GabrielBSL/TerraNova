using UnityEngine;

namespace TNova.Weapons
{
    public class Weapon : MonoBehaviour
    {
        [Header("Points")]
        [SerializeField] private Transform leftGrip;
        [SerializeField] private Transform rightGrip;
        [SerializeField] private Transform projectileSpawnPoint;

        protected virtual void OnDrawGizmos()
        {
            if(Application.isPlaying)
            {
                return;
            }
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, .1f);
        }

        public Vector2 GetLeftGripPosition() => leftGrip.position;
        public Vector2 GetRightGripPosition() => rightGrip.position;
    }
}
