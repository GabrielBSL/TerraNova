using System;
using TNova.Gameplay.Cam;
using TNova.Gameplay.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerWeaponHandler : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Input Actions")]
        [SerializeField] private InputAction shootAction;

        [Header("Transforms")]
        [SerializeField] private Transform leftArmTarget;
        [SerializeField] private Transform rightArmTarget;
        [SerializeField] private Transform shoulderPoint;

        [Header("Weapons")]
        [SerializeField] private Weapon initialWeapon;
        
        private Weapon _currentEquipedWeapon;
        private bool _shootButtonPressed;

        private void Awake()
        {
            TryGetComponent(out _controller);
            shootAction.performed += _ => { _shootButtonPressed = true; };
            shootAction.canceled += _ => { _shootButtonPressed = false; };
        }

        private void OnEnable()
        {
            shootAction.Enable();
        }
        private void OnDisable()
        {
            shootAction.Disable();
        }

        private void Start()
        {
            EquipWeapon(initialWeapon);
        }

        private void Update()
        {
            SetWeaponDirectionAndPlayerGrips();
            ShootCurrentWeapon();
        }

        private void EquipWeapon(Weapon weaponToEquip)
        {
            _currentEquipedWeapon = weaponToEquip;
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
            if (_controller.GetIsFacingright())
            {
                angle += 180;
            }

            _currentEquipedWeapon.transform.rotation = Quaternion.Euler(0f, 0f, 180 + angle);
            _currentEquipedWeapon.HandlerFacingRight = _controller.GetIsFacingright();

            leftArmTarget.position = _currentEquipedWeapon.GetLeftGripPosition();
            rightArmTarget.position = _currentEquipedWeapon.GetRightGripPosition();
        }

        private void ShootCurrentWeapon()
        {
            _currentEquipedWeapon.SetWeaponEngagement(_shootButtonPressed);
        }
    }
}
