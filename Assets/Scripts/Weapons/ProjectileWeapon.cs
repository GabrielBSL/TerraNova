using UnityEngine;

namespace TNova.Weapons
{
    public class ProjectileWeapon : Weapon
    {
        [Header("Projectile properties")]
        [SerializeField] private float maxAngleDeviation;

        [Header("Gizmos")]
        [SerializeField] private bool showAngleDeviation;

        protected override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            if (showAngleDeviation)
            {

            }
        }
    }
}