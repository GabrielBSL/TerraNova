using UnityEngine;
using TNova.Events;
using TNova.Core.Math;
using TNova.Core.Pooling;
using TNova.Core.Drawing;
using TNova.Core.Inspector;
using TNova.Core.Coroutines;
using TNova.Gameplay.Environment;
using System;

namespace TNova.Gameplay.Weapons
{
    public class ProjectileWeapon : Weapon
    {
        [Header("Weapon properties")]
        [SerializeField] private ProjectileWeaponType weaponType;
        [SerializeField] private int magazineSize;
        [SerializeField] private float reloadDuration;
        [SerializeField] private float weaponCadence;
        [SerializeField] [ShowIf(nameof(weaponType), ProjectileWeaponType.semi)] private float burstCadence;
        [SerializeField] [ShowIf(nameof(weaponType), ProjectileWeaponType.semi)] private int burstAmount;


        [Header("Projectile properties")]
        [SerializeField] private ProjectileObjectType projectileType;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.gameobj)] private Projectile projectile;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.gameobj)] private float projectileSpeed = 250;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.gameobj)] private float projectileLifetime = 3;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.hitscan)] private Material hitscanMaterial;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.hitscan)] private float hitscanLenght = 150;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.hitscan)] private float hitscanRendererWidth = .5f;
        [SerializeField] [ShowIf(nameof(projectileType), ProjectileObjectType.hitscan)] private float hitscanRendererDuration = .3f;
        [SerializeField] private LayerMask targetLayerMasks;
        [SerializeField] private float maxAngleDeviation;
        [SerializeField] private float projectileDamage;

        [Header("Gizmos")]
        [SerializeField] private bool showAngleDeviation;
        [SerializeField] private float gizmoLenght;

        private float _weaponReloadTimer = 0;
        private float _weaponActivationTimer = 0;
        private bool _readyToEngage = true;
        private bool _allowWeaponActivationTimer = true;
        private int _currentMagazine;
        private Coroutine _burstCoroutine;

        private void Awake()
        {
            _currentMagazine = magazineSize;
        }

        private void OnEnable()
        {
            GameEvents.RaiseWeaponActivated(crosshair, magazineSize);
            _allowWeaponActivationTimer = true;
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

            if (_allowWeaponActivationTimer)
            {
                _weaponActivationTimer = Mathf.Min(weaponCadence, _weaponActivationTimer + Time.deltaTime);
            }

            HandleShootAction();
        }

        private void HandleShootAction()
        {
            //If weapon is automatic, it only looks if the player is engaged and the weapon cadence time itself
            if(weaponType == ProjectileWeaponType.auto && isEngaged && _weaponActivationTimer >= weaponCadence)
            {
                _weaponActivationTimer = 0;
                Shoot();
                return;
            }

            //If weapon is semi or manual, first it fire a set amout of bullets in a set amount of time (or a single bullet in case of manual)
            //then stop itself. To reengage, player needs to release the engage button after the weapon activation time passed the burst delay
            if (!isEngaged && _allowWeaponActivationTimer)
            {
                _readyToEngage = true;
            }
            else if (_readyToEngage && _weaponActivationTimer >= weaponCadence)
            {
                _weaponActivationTimer = 0;
                _readyToEngage = false;

                if (weaponType == ProjectileWeaponType.semi)
                {
                    //Action that only allows the activation timer to time again only after the burst end
                    _allowWeaponActivationTimer = false;
                    Action onBurstEnd = () => 
                    {
                        _allowWeaponActivationTimer = true;
                        if(_currentMagazine <= 0 && !isReloading)
                        {
                            isReloading = true;
                        }
                    };

                    _burstCoroutine = CoroutineManager.InvokeXAmountOfTimes(burstAmount, burstCadence, Shoot, onBurstEnd);
                }
                else if (weaponType == ProjectileWeaponType.manual)
                {
                    Shoot();
                }
            }
        }

        public override void ForceReload()
        {
            _currentMagazine = 0;
            isReloading = true;
        }

        private void Shoot()
        {
            if (_currentMagazine <= 0)
            {
                isReloading = true;
                CoroutineManager.StopSceneCoroutine(_burstCoroutine, true);
                return;
            }

            float halfSpread = maxAngleDeviation / 2;
            float spread = UnityEngine.Random.Range(-halfSpread, halfSpread);

            //Object type projectile, spawns (or activate) a bullet, aims it and then applies its attributes
            if (projectileType == ProjectileObjectType.gameobj)
            {
                float rotationCorrection = HandlerFacingRight ? 90 : 270;

                Projectile bullet = PoolingHandler.Queue<Projectile>(projectile.gameObject, projectileSpawnPoint.position, this);
                bullet.transform.eulerAngles = transform.eulerAngles - new Vector3(0, 0, rotationCorrection + spread);

                bullet.Damage = projectileDamage;
                bullet.MaxLifetime = projectileLifetime;
                bullet.ValidLayerMasks = targetLayerMasks;
                bullet.SetVelocity(projectileSpeed);
            }
            //Hitscan type projectile, raycast the direction the weapon is facing and applies damage if it finds any ITarget
            else if(projectileType == ProjectileObjectType.hitscan)
            {
                Vector2 facingCorrection = projectileSpawnPoint.right.normalized * (HandlerFacingRight ? 1 : -1);
                Vector2 hitscanDeviation = RotateVector.Rotate2D(facingCorrection, spread);

                RaycastHit2D hit = Physics2D.Raycast(projectileSpawnPoint.position, hitscanDeviation, hitscanLenght, targetLayerMasks);
                Vector2 hitPosition;

                if (hit)
                {
                    hitPosition = hit.point;
                    if (hit.transform.TryGetComponent(out ITarget targetHit))
                    {
                        targetHit.TakeHit(projectileDamage);
                    }
                }
                else
                {
                    hitPosition = projectileSpawnPoint.position + ((Vector3)hitscanDeviation * hitscanLenght);
                }

                //Draws the raycast to give the impression of a laser (or a super fast projectile, it depends on the material)
                Drawer2D.RendererDrawLine(projectileSpawnPoint.position, hitPosition, hitscanRendererWidth, hitscanRendererDuration, hitscanMaterial);
            }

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
                Vector2 projectileDirection = projectileSpawnPoint.right.normalized * (HandlerFacingRight ? 1 : -1);
                Vector2 deviationLeft = RotateVector.Rotate2D(projectileDirection, maxAngleDeviation / 2);
                Vector2 deviationright = RotateVector.Rotate2D(projectileDirection, -maxAngleDeviation / 2);

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationLeft * gizmoLenght));
                Gizmos.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + (Vector3)(deviationright * gizmoLenght));
            }
        }
    }
}