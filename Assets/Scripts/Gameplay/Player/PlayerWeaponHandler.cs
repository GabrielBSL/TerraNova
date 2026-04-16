using System;
using System.Collections.Generic;
using TNova.Gameplay.Cam;
using TNova.Gameplay.Environment;
using TNova.Gameplay.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerAnimationHandler))]
    public class PlayerWeaponHandler : MonoBehaviour
    {
        private PlayerAnimationHandler _animationHandler;

        [Header("Input Actions")]
        [SerializeField] private InputAction shootAction;
        [SerializeField] private InputAction reloadAction;
        [SerializeField] private InputAction changeWeaponAction;

        [Header("Transforms")]
        [SerializeField] private Transform leftArmTarget;
        [SerializeField] private Transform rightArmTarget;
        [SerializeField] private Transform upperBodyBone;
        [SerializeField] private Transform shoulderPoint;

        [Header("Weapons")]
        [SerializeField] private Weapon initialWeapon;
        [SerializeField] private int maxWeaponsAmount = 3;

        [Header("Collectable")]
        [SerializeField] private Collectable collectablePrefab;
        
        private List<Weapon> weaponsListInstances = new List<Weapon>();
        private List<Weapon> weaponsListPrefabs = new List<Weapon>();
        private Weapon _currentEquipedWeapon;
        private bool _consumeAmmo = true;
        private bool _weaponEngaged = false;

        private void Awake()
        {
            TryGetComponent(out _animationHandler);
            shootAction.performed += _ => SetWeaponEngagement(true);
            shootAction.canceled += _ => SetWeaponEngagement(false);
            changeWeaponAction.performed += ctx => ChangeWeapon(ctx.ReadValue<Vector2>().y);

            reloadAction.performed += _ => ReloadWeapon();
        }

        private void OnEnable()
        {
            shootAction.Enable();
            reloadAction.Enable();
            changeWeaponAction.Enable();
        }
        private void OnDisable()
        {
            shootAction.Disable();
            reloadAction.Disable(); 
            changeWeaponAction.Disable();
        }

        private void Start()
        {
            AddWeaponToList(initialWeapon);
        }

        private void Update()
        {
            SetWeaponDirectionAndPlayerGrips();
            SetWeaponStatuses();
        }

        private void SetWeaponStatuses()
        {
            _currentEquipedWeapon.SetWeaponEngagement(_weaponEngaged);
            _currentEquipedWeapon.SetWeaponConsumption(_consumeAmmo);
        }

        private void ReloadWeapon()
        {
            _currentEquipedWeapon.ForceReload();
        }

        //It saves both the reference to the weapon instance and the weapon prefab (in case in need to create a collectable to drop a weapon)
        public void AddWeaponToList(Weapon weaponToEquip)
        {
            Weapon newWeapon = Instantiate(weaponToEquip, shoulderPoint);

            if (weaponsListInstances.Count >= maxWeaponsAmount)
            {
                int oldWeaponIndex = weaponsListInstances.IndexOf(_currentEquipedWeapon);

                Collectable newCollectable = Instantiate(collectablePrefab, shoulderPoint.transform.position, Quaternion.identity);
                newCollectable.InjectItem(weaponsListPrefabs[oldWeaponIndex]);

                weaponsListInstances[oldWeaponIndex] = newWeapon;
                weaponsListPrefabs[oldWeaponIndex] = weaponToEquip;

                Destroy(_currentEquipedWeapon.gameObject);
            }
            else
            {
                if(_currentEquipedWeapon != null)
                {
                    _currentEquipedWeapon.gameObject.SetActive(false);
                }

                weaponsListPrefabs.Add(weaponToEquip);
                weaponsListInstances.Add(newWeapon);
            }

            _currentEquipedWeapon = newWeapon;
            _currentEquipedWeapon.transform.position = shoulderPoint.position;
        }

        private void SetWeaponDirectionAndPlayerGrips()
        {
            if (MainCameraHandler.Singleton == null)
            {
                Debug.LogWarning("The Main Camera Handler Singleton is null");
                return;
            }

            //Get the angle between the x axis and the vertice created by the weapon's position and the camera focus point position
            Vector2 aimDirection = MainCameraHandler.Singleton.GetMouseWorldPosition() - (Vector2)_currentEquipedWeapon.transform.position;

            //Rotate weapon towards point
            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

            //Rotate the weapon the other way around if the player x scale is inverted (facing left instead of right)
            if (_animationHandler.IsFacingRight)
            {
                angle += 180;
            }

            _currentEquipedWeapon.transform.rotation = Quaternion.Euler(0f, 0f, 180 + angle);
            _currentEquipedWeapon.HandlerFacingRight = _animationHandler.IsFacingRight;

            leftArmTarget.position = _currentEquipedWeapon.GetLeftGripPosition();
            rightArmTarget.position = _currentEquipedWeapon.GetRightGripPosition();
        }

        private void SetWeaponEngagement(bool isEngaged)
        {
            _weaponEngaged = isEngaged;
        }
        public void SetAmmoConsumption(bool toConsume)
        {
            _consumeAmmo = toConsume;
        }

        private void ChangeWeapon(float wheelDirection)
        {
            int weaponIndex = weaponsListInstances.IndexOf(_currentEquipedWeapon);

            //If currentEquipedWeapon is not on the list (should not be possible)
            if (weaponIndex == -1)
            {
                return;
            }

            //Simple wrap line, if it goes equal or beyond the current amount of weapons, it wraps to 0, equally, if goes below 0, it wraps to weaponsList.Count-1
            int newWeaponIndex = (weaponIndex + (int)wheelDirection + weaponsListInstances.Count) % weaponsListInstances.Count;

            _currentEquipedWeapon.gameObject.SetActive(false);
            _currentEquipedWeapon = weaponsListInstances[newWeaponIndex];
            _currentEquipedWeapon.gameObject.SetActive(true);
        }
    }
}
