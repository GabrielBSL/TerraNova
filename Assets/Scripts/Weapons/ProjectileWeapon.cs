using UnityEngine;
using TNova.Utils.Math;
using TNova.Environment;
using TNova.Utils.Objects;

namespace TNova.Weapons
{
    [System.Serializable]
    public enum ProjectileWeaponType
    {
        manual,
        semi,
        auto
    }

    public class ProjectileWeapon : Weapon
    {
        [Header("Weapon properties")]
        [SerializeField] private ProjectileWeaponType weaponType;
        [SerializeField] private float weaponCadence;
        [SerializeField] private float magazineSize;
        [SerializeField] private float reloadDuration;

        [Header("Projectile properties")]
        [SerializeField] private Bullet projectile;
        [SerializeField] private float maxAngleDeviation;
        [SerializeField] private float projectileSpeed;
        [SerializeField] private float projectileDamage;
        [SerializeField] private float projectileLifetime;

        [Header("Gizmos")]
        [SerializeField] private bool showAngleDeviation;
        [SerializeField] private float gizmoLenght;

        private float _weaponCadencetimer = 0;

        private void Update()
        {
            _weaponCadencetimer += Time.deltaTime;

            if (!isEngaged)
            {
                return;
            }

            if(_weaponCadencetimer >= weaponCadence)
            {
                _weaponCadencetimer = 0;
                Shoot();
            }
        }

        //Instantiate a bullet and apply force in the direction its facing
        private void Shoot()
        {
            Bullet bullet = PoolingHandler.Queue<Bullet>(projectile.gameObject, projectileSpawnPoint.position, this);
            float halfSpread = maxAngleDeviation / 2;

            float spread = Random.Range(-halfSpread, halfSpread);
            float rotationCorrection = HandlerFacingRight ? 90 : 270;
            bullet.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, rotationCorrection + spread);

            bullet.Damage = projectileDamage;
            bullet.MaxLifetime = projectileLifetime;
            bullet.ApplyForce(projectileSpeed);
        }

        protected override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            if (showAngleDeviation)
            {
                Vector2 bulletDirection = projectileSpawnPoint.right.normalized * (HandlerFacingRight ? 1 : -1);
                Vector2 deviationLeft = RotateVector.Rotate2D(bulletDirection, maxAngleDeviation / 2);
                Vector2 deviationright = RotateVector.Rotate2D(bulletDirection, -maxAngleDeviation / 2);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationLeft * gizmoLenght));
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationright * gizmoLenght));
            }
        }
    }
}