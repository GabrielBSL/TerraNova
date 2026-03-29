using System;
using TNova.Weapons;
using UnityEngine;

namespace TNova.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerWeaponHandler : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Transforms")]
        [SerializeField] private Transform leftArmTarget;
        [SerializeField] private Transform rightArmTarget;
        [SerializeField] private Transform shoulderPoint;

        [Header("Weapons")]
        [SerializeField] private Weapon initialWeapon;
        
        private Weapon _currentEquipedWeapon;

        private void Awake()
        {
            TryGetComponent(out _controller);
        }

        private void Start()
        {
            EquipWeapon(initialWeapon);
        }

        private void Update()
        {
            SetTargetsPositions();
        }

        private void EquipWeapon(Weapon weaponToEquip)
        {
            _currentEquipedWeapon = weaponToEquip;
            _currentEquipedWeapon.transform.position = shoulderPoint.position;
            leftArmTarget.position = _currentEquipedWeapon.GetLeftGripPosition();
            rightArmTarget.position = _currentEquipedWeapon.GetRightGripPosition();
        }

        private void SetTargetsPositions()
        {
        }
    }
}
