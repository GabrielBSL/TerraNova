using System;
using UnityEngine;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    public class playerAnimationHandler : MonoBehaviour
    {
        [Header("Bones")]
        [SerializeField] private Transform lowerBodyBone;
        [SerializeField] private Transform upperBodyBone;
        [SerializeField] private Transform headBone;

        [Header("Torso Movement")]
        [SerializeField] [Range(100, 180f)] private float maxTorsoAngle = 120f;
        [SerializeField] [Range(0, .5f)] private float torsoAngleIntensity = 1/3f;

        [Header("Gizmos")]
        [SerializeField] private bool showMaxtorsoAngle;

        //Animator variables
        private readonly string _horizontalAnimVariable = "horizontalVelocity";
        private readonly string _verticalAnimVariable = "verticalVelocity";
        private readonly string _walkingAnimationMultiplier = "walkingAnimMulti";
        private readonly string _facingRightAnimVariable = "facingRight";

        private PlayerController _controller;
        private Rigidbody2D _rb2d;
        private Animator _animator;

        private void Awake()
        {
            TryGetComponent(out _controller);
            TryGetComponent(out _rb2d);
            TryGetComponent(out _animator);
        }

        private void Update()
        {
            SetTorsoAngle();
            SetAnimatorVariables();
        }

        /// <summary>
        /// Sets the rotation of both lower and upper bodies (torso) of the character based on the camera focus point position.
        /// It also rotates the player in case the angle is greater than the maxtorsoAngle
        /// </summary>
        private void SetTorsoAngle()
        {
            //Get the angle between the x axis and the vertice created by the player's center point and the camera focus point position
            Vector2 focusDirection = _controller.GetCameraFocusPointPosition() - _controller.GetCenter();
            float angle = Mathf.Atan2(focusDirection.y, focusDirection.x) * Mathf.Rad2Deg;
            float angleDeviation;
            
            //Depending on the facing direction and the angle value, the angle deviation value used to calculate the torso bones angles will be calculated differently
            //It is defined in a way that the torso will be totally erect (no rotation) if the following conditions are correct:
                //the angle value is positive
                //the smallest angle between the mouse to player center vector and the x axis is 45 degrees
            if (_controller.GetIsFacingright())
            {
                angleDeviation = angle - 45;
            }
            else if(angle > 0)
            {
                angleDeviation = 180 - (angle + 45);
            }
            else
            {
                angleDeviation = (225 + angle) * -1;
            }

            //Giving the current facing direction, if the mouse angle is greater than the established limit, the player will flip by multiplying his x scale by -1
            if ((Mathf.Abs(angle) > maxTorsoAngle && _controller.GetIsFacingright()) || (Mathf.Abs(angle) < 180 - maxTorsoAngle && !_controller.GetIsFacingright()))
            {
                FlipPlayer();
            }

            //Lower body bone is erect at 90 degrees
            lowerBodyBone.localEulerAngles = new Vector3(0, 0, 90 + angleDeviation * torsoAngleIntensity);
            upperBodyBone.localEulerAngles = new Vector3(0, 0, angleDeviation * torsoAngleIntensity);
            headBone.localEulerAngles = new Vector3(0, 0, angleDeviation * torsoAngleIntensity);
        }

        private void FlipPlayer()
        {
            _controller.SetIsFacingRight(!_controller.GetIsFacingright());
            transform.localScale = Vector3.Scale(transform.localScale, new Vector3(-1, 1, 1));
        }

        private void SetAnimatorVariables()
        {
            _animator.SetFloat(_horizontalAnimVariable, _rb2d.linearVelocityX);
            _animator.SetFloat(_verticalAnimVariable, _rb2d.linearVelocityY);
            _animator.SetBool(_facingRightAnimVariable, _controller.GetIsFacingright());
            
            //If absolute velocity is less than .1f, the rest of the function is ignored
            if(Mathf.Abs(_rb2d.linearVelocityX) - .1f < 0)
            {
                return;
            }

            float walkingMulti = 1;
            //Verify if player is walking backwards and setting the walking animation multiplier
            if ((_controller.GetIsFacingright() && _rb2d.linearVelocityX < -.1f) || (!_controller.GetIsFacingright() && _rb2d.linearVelocityX > .1f)) 
            { 
                walkingMulti = -1;
            }
            _animator.SetFloat(_walkingAnimationMultiplier, walkingMulti);
        }
    }
}
