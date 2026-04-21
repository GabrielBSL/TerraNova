using System;
using TNova.Events;
using TNova.Core.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TNova.Core.Coroutines;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerFocusHandler))]
    public class PlayerMovement : MonoBehaviour
    {
        private PlayerFocusHandler _focusHandler;

        [Header("Input Actions")]
        [SerializeField] private InputAction moveAction;
        [SerializeField] private InputAction flyAction;
        [SerializeField] private InputAction dashAction;

        [Header("Horizontal")]
        [SerializeField] private float maxHorizontalGroundSpeed = 25;
        [SerializeField] private float maxHorizontalAirSpeed = 20;
        [SerializeField] private float horizontalAcceleration = 10;
        [SerializeField] private float horizontalDeacceleration = 20;

        [Header("Vertical")]
        [SerializeField] private float maxAscendingSpeed = 20;
        [SerializeField] private float maxDescendingSpeed = 25;
        [SerializeField] private float verticalAccelerationAscending = 5;
        [SerializeField] private float verticalAccelerationDescending = 8;
        [SerializeField] private float verticalImpulseFromGround = 10;
        [SerializeField] private float ascendingGravityForce = 5;
        [SerializeField] private float descendingGravityForce = 10;

        [Header("Vertical Gas")]
        [SerializeField] private float verticalGasMax = 100;
        [SerializeField] private float verticalGasConsumption = 25;
        [SerializeField] private float verticalGasRechargeDelay = 1;
        [SerializeField] private float verticalGasRechargeOnAir = 25;
        [SerializeField] private float verticalGasRechargeOnGround = 100;

        [Header("Dashes")]
        [SerializeField] private float dashDelay;
        [SerializeField] private float dashInvunerabilityTime;
        [SerializeField] private float dashForce;
        [SerializeField] private float doubleTapDashTime;

        [Header("Ground Detection")]
        [SerializeField] private LayerMask groundLayerMask;
        [SerializeField] private Vector2 groundDetectionSize = Vector2.one;
        [SerializeField] private float groundDetectionYOffset = 0;

        [Header("Graphics")]
        [SerializeField] private Slider gasSlider;

        [Header("Gizmos")]
        [SerializeField] private bool enableGizmos;
        [SerializeField] private bool showGroundDetectionGizmo;

        private Rigidbody2D _rb2d;
        private float _horizontalInputValue;
        private float _currentVerticalGas;
        private float _verticalGasDelayTimer;
        private bool _flyButtonPressed;
        private bool _onGround;

        //Dash values
        private bool _onDashDelay;
        private bool _onDoupleTapUpperDash;

        //bonus multipliers
        private float _bonusHorizontalSpeedMultiplier = 1;
        private float _bonusVerticalGasConsumptionMultiplier = 1;

        private void Awake()
        {
            TryGetComponent(out _focusHandler);
            TryGetComponent(out _rb2d);

            moveAction.performed += ctx => { _horizontalInputValue = ctx.ReadValue<float>(); };
            moveAction.canceled += _ => { _horizontalInputValue = 0; };
            flyAction.performed += _ => ReadFlyInput(true);
            flyAction.canceled += _ => ReadFlyInput(false);
            dashAction.performed += _ => ReadDashInput();

            _currentVerticalGas = verticalGasMax;
            gasSlider.maxValue = verticalGasMax;
            gasSlider.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            moveAction.Enable();
            flyAction.Enable();
            dashAction.Enable();
        }
        private void OnDisable()
        {
            moveAction.Disable();
            flyAction.Disable();
            dashAction.Disable();
        }

        private void Start()
        {
            GameEvents.RaisePlayerMaxGasChanged(verticalGasMax);
        }

        private void Update()
        {
            SetCurrentVerticalGas();
        }

        private void FixedUpdate()
        {
            DetectGround();
            ApplyHorizontalForce();
            ApplyVerticalForce();

            GameEvents.RaisePlayerGasChanged(_currentVerticalGas);
        }

        private void ApplyHorizontalForce()
        {
            //Depending if the player is on ground or on air, the max speed will be different, plus a bonus multiplier for consumables and modifiers to change
            float targetSpeed = _horizontalInputValue * (_onGround ? maxHorizontalGroundSpeed : maxHorizontalAirSpeed) * _bonusHorizontalSpeedMultiplier;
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
            if (_flyButtonPressed && _currentVerticalGas > 0)
            {
                //Depending on if the player is falling or not, different values of acceleration can be applied;
                float accelerationToApply = _rb2d.linearVelocityY < 0 ? verticalAccelerationDescending : verticalAccelerationAscending;

                //The bigger the difference between the current speed and the max speed, the greater the applied force will be
                //A cap is applied to y velocity so that the player can feel some weight during flight
                float speedDifference = maxAscendingSpeed - Mathf.Max(_rb2d.linearVelocityY, 0);
                float velocityForce = speedDifference * accelerationToApply;

                _rb2d.AddForce(velocityForce * Vector2.up);
            }

            //Caps the falling speed of the player, "* -1" as added to make it easier to read
            _rb2d.linearVelocityY = MathF.Max(_rb2d.linearVelocityY, maxDescendingSpeed * -1);
        }

        private void PerformDash(Vector2 dashDirection)
        {
            if (_onDashDelay)
            {
                return;
            }

            _onDashDelay = true;
            CoroutineManager.InvokeOnEnd(dashDelay, () => { _onDashDelay = false; });
        }

        private void SetCurrentVerticalGas()
        {
            //if player is on ground
            if (_onGround)
            {
                _currentVerticalGas = Mathf.Min(_currentVerticalGas + Time.deltaTime * verticalGasRechargeOnGround, verticalGasMax);
            }
            //if player is not on ground and the fly button is pressed
            else if(_flyButtonPressed)
            {
                //Gas consumption
                _currentVerticalGas = Mathf.Max(_currentVerticalGas - Time.deltaTime * verticalGasConsumption * _bonusVerticalGasConsumptionMultiplier, 0);

                if(Mathf.Approximately(_currentVerticalGas, 0))
                {
                    ForceFlyInputRelease();
                }
            }
            else
            {
                //if player is not on ground and the fly button is released
                _verticalGasDelayTimer = Mathf.Min(_verticalGasDelayTimer + Time.deltaTime, verticalGasRechargeDelay);
                if (_verticalGasDelayTimer >= verticalGasRechargeDelay)
                {
                    _currentVerticalGas = Mathf.Min(_currentVerticalGas + Time.deltaTime * verticalGasRechargeOnAir, verticalGasMax);
                }
            }

            //Update the gas slider and deactivate it if the player gas is full so it doesn't show up all the time
            gasSlider.value = _currentVerticalGas;
            gasSlider.gameObject.SetActive(!Mathf.Approximately(_currentVerticalGas, verticalGasMax));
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
            Vector2 groundDetectionCenter = _focusHandler.GetCenter() + new Vector2(0, groundDetectionYOffset);
            var hit = Physics2D.OverlapBox(groundDetectionCenter, groundDetectionSize, 0, groundLayerMask);

            //Check the following conditions to see if the player is eligible to be on the state "on ground":
            //Ground was detected; Player is not pressing the flying button; Player's vertical velocity is 0
            _onGround = hit && !_flyButtonPressed && Mathf.Approximately(_rb2d.linearVelocityY, 0);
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

            if (_onDoupleTapUpperDash)
            {
                PerformDash(Vector2.up);
                _onDoupleTapUpperDash = false;
            }
            else
            {
                _onDoupleTapUpperDash = true;
                CoroutineManager.InvokeOnEnd(doubleTapDashTime, () => { _onDoupleTapUpperDash = false; });
            }
        }

        private void ReadDashInput()
        {

        }

        public void AddHorizontalMultiplier(float amount)
        {
            _bonusHorizontalSpeedMultiplier += amount;
        }
        public void AddVerticalGasConsumptionMultiplier(float amount)
        {
            _bonusVerticalGasConsumptionMultiplier += amount;
            Debug.Log("test");
        }

        private void OnDrawGizmos()
        {
            if (!enableGizmos)
            {
                return;
            }

            TryGetComponent(out PlayerFocusHandler focusHandlerGizmo);

            if (showGroundDetectionGizmo)
            {
                Vector2 groundDetectionCenter = focusHandlerGizmo.GetCenter() + new Vector2(0, groundDetectionYOffset);

                Color detectionColor = _onGround ? Color.red : Color.yellow;
                Drawer2D.GizmoDrawBox(groundDetectionCenter, groundDetectionSize, detectionColor);
            }
        }
    }
}
