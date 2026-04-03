using UnityEngine;
using TNova.Core.Math;
using TNova.Core.Pooling;
using TNova.Core.Inspector;
using TNova.Gameplay.Environment;
using TNova.Events;

namespace TNova.Gameplay.Weapons
{
    public class ProjectileWeapon : Weapon
    {
        [Header("Weapon properties")]
        [SerializeField] private ProjectileWeaponType weaponType;
        [SerializeField] private int magazineSize;
        [SerializeField] private float reloadDuration;
        [SerializeField] [ShowIf(nameof(weaponType), ProjectileWeaponType.auto)] private float weaponCadence;
        [SerializeField] [ShowIf(nameof(weaponType), ProjectileWeaponType.semi)] private float burstCadence;
        [SerializeField] [ShowIf(nameof(weaponType), ProjectileWeaponType.semi)] private float burstDelay;


        [Header("Projectile properties")]
        [SerializeField] private ProjectileObjectType objectType;
        [SerializeField] [ShowIf(nameof(objectType), ProjectileObjectType.gameobj)] private Bullet projectile;
        [SerializeField] [ShowIf(nameof(objectType), ProjectileObjectType.gameobj)] private float projectileSpeed;
        [SerializeField] [ShowIf(nameof(objectType), ProjectileObjectType.gameobj)] private float projectileLifetime;
        [SerializeField] private float maxAngleDeviation;
        [SerializeField] private float projectileDamage;

        [Header("Gizmos")]
        [SerializeField] private bool showAngleDeviation;
        [SerializeField] private float gizmoLenght;

        private float _weaponReloadTimer = 0;
        private float _weaponCadencetimer = 0;
        private int _currentMagazine;

        private void Awake()
        {
            _currentMagazine = magazineSize;
        }

        private void OnEnable()
        {
            GameEvents.RaiseWeaponActivated(crosshair, magazineSize);
        }
        private void OnDisable()
        {
            //If the player changes weapon while reloading, the reload timer restarts,
            //this prevents the player to use another weapon while this one reloads
            if(isReloading)
            {
                _weaponReloadTimer = 0;
            }
        }

        private void Update()
        {
            if (isReloading)
            {
                ReloadMagazine();
            }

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

        public override void ForceReload()
        {
            _currentMagazine = 0;
            isReloading = true;
        }

        //Instantiate a bullet and apply force in the direction its facing
        private void Shoot()
        {
            if (_currentMagazine <= 0)
            {
                isReloading = true;
                return;
            }

            Bullet bullet = PoolingHandler.Queue<Bullet>(projectile.gameObject, projectileSpawnPoint.position, this);
            float halfSpread = maxAngleDeviation / 2;

            float spread = Random.Range(-halfSpread, halfSpread);
            float rotationCorrection = HandlerFacingRight ? 90 : 270;
            bullet.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, rotationCorrection + spread);

            bullet.Damage = projectileDamage;
            bullet.MaxLifetime = projectileLifetime;
            bullet.SetVelocity(projectileSpeed);

            _currentMagazine--;
            GameEvents.RaiseWeaponMagazineChanged(_currentMagazine);
        }

        private void ReloadMagazine()
        {
            _weaponReloadTimer += Time.deltaTime;

            if(_weaponReloadTimer >= reloadDuration)
            {
                isReloading = false;
                _weaponReloadTimer = 0;
                _currentMagazine = magazineSize;
                GameEvents.RaiseWeaponMagazineChanged(_currentMagazine);
                return;
            }

            GameEvents.RaiseWeaponReloadPercentage(_weaponReloadTimer / reloadDuration);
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