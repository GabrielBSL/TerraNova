using UnityEngine;
using TNova.Utils.Math;
using static UnityEngine.UI.Image;

namespace TNova.Weapons
{
    public class ProjectileWeapon : Weapon
    {
        [Header("Projectile properties")]
        [SerializeField] private float maxAngleDeviation;

        [Header("Gizmos")]
        [SerializeField] private bool showAngleDeviation;
        [SerializeField] private float gizmoLenght;

        protected override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            if (showAngleDeviation)
            {
                Vector2 bulletDirection = projectileSpawnPoint.right.normalized;
                Vector2 deviationLeft = RotateVector.Rotate2D(bulletDirection, maxAngleDeviation / 2);
                Vector2 deviationright = RotateVector.Rotate2D(bulletDirection, -maxAngleDeviation / 2);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationLeft * gizmoLenght));
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationright * gizmoLenght));
            }
        }
    }
}