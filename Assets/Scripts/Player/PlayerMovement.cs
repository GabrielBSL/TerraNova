using System;
using TNova.Utils.Graphics;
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
        [SerializeField] private float maxHorizontalGroundSpeed = 25;
        [SerializeField] private float maxHorizontalAirSpeed = 20;
        [SerializeField] private float horizontalAcceleration = 10;
        [SerializeField] private float horizontalDeacceleration = 20;

        [Header("Vertical")]
        [SerializeField] private float maxAscendingSpeed = 20;
        [SerializeField] private float maxDescendingSpeed = 25;
        [SerializeField] private float verticalAcceleration = 5;
        [SerializeField] private float verticalImpulseFromGround = 10;
        [SerializeField] private float ascendingGravityForce = 5;
        [SerializeField] private float descendingGravityForce = 10;

        [Header("Vertical Gas")]
        [SerializeField] private float verticalGasMax = 100;
        [SerializeField] private float verticalGasDepletion = 25;
        [SerializeField] private float verticalGasRechargeDelay = 1;
        [SerializeField] private float verticalGasRechargeOnAir = 25;
        [SerializeField] private float verticalGasRechargeOnGround = 100;

        [Header("Ground Detection")]
        [SerializeField] private LayerMask groundLayerMask;
        [SerializeField] private Vector2 groundDetectionSize = Vector2.one;
        [SerializeField] private float groundDetectionYOffset = 0;

        [Header("Gizmos")]
        [SerializeField] private bool enableGizmos;
        [SerializeField] private bool showGroundDetectionGizmo;

        private Rigidbody2D _rb2d;
        private float _horizontalInputValue;
        private float _currentVerticalGas;
        private float _verticalGasDelayTimer;
        private bool _flyButtonPressed;
        private bool _onGround;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out _rb2d);

            moveAction.performed += ctx => { _horizontalInputValue = ctx.ReadValue<float>(); };
            moveAction.canceled += _ => { _horizontalInputValue = 0; };
            flyAction.performed += _ => ReadFlyInput(true);
            flyAction.canceled += _ => ReadFlyInput(false);

            _currentVerticalGas = verticalGasMax;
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
            ApplyHorizontalForce();
            ApplyVerticalForce();
            DetectGround();
        }

        private void ApplyHorizontalForce()
        {
            //Depending if the player is on ground or on air, the max speed will be different
            float targetSpeed = _horizontalInputValue * (_onGround ? maxHorizontalGroundSpeed : maxHorizontalAirSpeed);
            float speedDifference = targetSpeed - _rb2d.linearVelocityX;
            float accelForceToApply = horizontalAcceleration;

            //If the target speed is equal to 0 or has a different sign than the current velocity, the acceleration force is changed to the deacceleration
            if (targetSpeed == 0 || Mathf.Sign(speedDifference) != Mathf.Sign(_rb2d.linearVelocityX))
            {
                accelForceToApply = horizontalDeacceleration;
            }

            //The bigger the difference between the current speed and the max speed, the greater the applied force will be
            float velocityForce = speedDifference * accelForceToApply;
            _rb2d.AddForce(velocityForce * Vector2.right);
        }

        private void ApplyVerticalForce()
        {
            SetCurrentVerticalGas();

            if (_flyButtonPressed && _currentVerticalGas > 0)
            {
                //The bigger the difference between the current speed and the max speed, the greater the applied force will be
                //A cap is applied to y velocity so that the player can feel some weight during flight
                float speedDifference = maxAscendingSpeed - Mathf.Max(_rb2d.linearVelocityY, 0);
                float velocityForce = speedDifference * verticalAcceleration;

                _rb2d.AddForce(velocityForce * Vector2.up);
            }

            //Caps the falling speed of the player, "* -1" as added to make it easier to read
            _rb2d.linearVelocityY = MathF.Max(_rb2d.linearVelocityY, maxDescendingSpeed * -1);
        }

        private void SetCurrentVerticalGas()
        {
            //if player is on ground
            if (_onGround)
            {
                _currentVerticalGas = Mathf.Min(_currentVerticalGas + Time.deltaTime * verticalGasRechargeOnGround, verticalGasMax);
                return;
            }

            //if player is not on ground and the fly button is pressed
            if(_flyButtonPressed)
            {
                _currentVerticalGas = Mathf.Max(_currentVerticalGas - Time.deltaTime * verticalGasDepletion, 0);

                if(Mathf.Approximately(_currentVerticalGas, 0))
                {
                    ForceFlyInputRelease();
                }
                return;
            }

            //if player is not on ground and the fly button is released
            _verticalGasDelayTimer = Mathf.Min(_verticalGasDelayTimer + Time.deltaTime, verticalGasRechargeDelay);
            if (_verticalGasDelayTimer >= verticalGasRechargeDelay)
            {
                _currentVerticalGas = Mathf.Min(_currentVerticalGas + Time.deltaTime * verticalGasRechargeOnAir, verticalGasMax);
            }
        }

        //If player is out of gas while flying, it automatically changes its fly state;
        private void ForceFlyInputRelease()
        {
            _rb2d.gravityScale = descendingGravityForce;
            _flyButtonPressed = false;
            _verticalGasDelayTimer = 0;
        }

        private void DetectGround()
        {
            //Cast a physics box to detect if player is on ground
            Vector2 groundDetectionCenter = _controller.GetCenter() + new Vector2(0, groundDetectionYOffset);
            var hit = Physics2D.OverlapBox(groundDetectionCenter, groundDetectionSize, 0, groundLayerMask);
            
            //Check the following conditions to see if the player is eligible to be on the state "on ground":
                //Ground was detected; Player is not pressing the flying button; Player's vertical velocity is 0
            if(hit && !_flyButtonPressed && Mathf.Approximately(_rb2d.linearVelocityY, 0))
            {
                _onGround = true;
            }
            else
            {
                _onGround = false;
            }
        }

        private void ReadFlyInput(bool isPressed)
        {
            //Does nothing if player doesn't have gas to fly
            if(Mathf.Approximately(_currentVerticalGas, 0))
            {
                return;
            }

            //Depending if the player is trying or not to float, the gravity is applied accordingly
            float gravityToApply = isPressed ? ascendingGravityForce : descendingGravityForce;
            _rb2d.gravityScale = gravityToApply;

            _flyButtonPressed = isPressed;
            if(!isPressed)
            {
                _verticalGasDelayTimer = 0;
            }

            //Apply a impulse if player is on ground
            if(_onGround)
            {
                _rb2d.AddForce(Vector2.up * verticalImpulseFromGround, ForceMode2D.Impulse);
            }
        }

        private void OnDrawGizmos()
        {
            if (!enableGizmos)
            {
                return;
            }

            TryGetComponent(out PlayerController controllerGizmo);

            if (showGroundDetectionGizmo)
            {
                Vector2 groundDetectionCenter = controllerGizmo.GetCenter() + new Vector2(0, groundDetectionYOffset);

                Color detectionColor = _onGround ? Color.red : Color.yellow;
                Drawer2D.DrawBox(groundDetectionCenter, groundDetectionSize, detectionColor);
            }
        }
    }
}
