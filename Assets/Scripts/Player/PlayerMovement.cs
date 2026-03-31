using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Player
{
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerController _controller;

        [Header("Input Actions")]
        [SerializeField] private InputAction moveAction;
        [SerializeField] private InputAction flyAction;

        [Header("Horizontal")]
        [SerializeField] private float maxSpeed = 25;
        [SerializeField] private float acceleration = 10;
        [SerializeField] private float deacceleration = 20;

        private Rigidbody2D _rb2d;
        private float _horizontalInputValue;
        private bool _onGround;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out _rb2d);

            moveAction.performed += ctx => { _horizontalInputValue = ctx.ReadValue<float>(); };
            moveAction.canceled += _ => { _horizontalInputValue = 0; };
            flyAction.performed += _ => ReadFlyInput(true);
            flyAction.canceled += _ => ReadFlyInput(false);
        }

        private void OnEnable()
        {
            moveAction.Enable();
            flyAction.Enable();
        }
        private void OnDisable()
        {
            moveAction.Disable();
            flyAction.Disable();
        }

        private void Update()
        {
            ApplyHorizontalSpeed();
        }

        private void ApplyHorizontalSpeed()
        {
            float targetSpeed = _horizontalInputValue * maxSpeed;
            float speedDifference = targetSpeed - _rb2d.linearVelocityX;
            float accelForceToApply = acceleration;

            //If the target speed is equal to 0 or has a different sign than the current velocity, the acceleration force is changed to the deacceleration
            if (targetSpeed == 0 || Mathf.Sign(speedDifference) != Mathf.Sign(_rb2d.linearVelocityX))
            {
                accelForceToApply = deacceleration;
            }

            float velocityPush = speedDifference * accelForceToApply;
            _rb2d.AddForce(velocityPush * Vector2.right);
        }

        private void ReadFlyInput(bool isPressed)
        {

        }
    }
}
