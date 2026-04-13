using TNova.Core.Drawing;
using TNova.Gameplay.Environment;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TNova.Gameplay.Player
{
    [RequireComponent(typeof(PlayerAnimationHandler))]
    public class PlayerInteractionHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform centerPoint;

        [Header("Detection")]
        [SerializeField] private Vector2 detectionBoxSize;
        [SerializeField] private Vector2 detectionBoxOffset;
        [SerializeField] private LayerMask interactableLayerMask;
        [SerializeField] private InputAction interactAction;

        [Header("Gizmos")]
        [SerializeField] private bool enableDetectionGizmo;

        private PlayerAnimationHandler _animationHandler;
        private bool _interactableDetected;
        private Interactable _lastDetectedInteractable;

        private void Awake()
        {
            TryGetComponent(out _animationHandler);

            interactAction.performed += _ => Interact();
        }

        private void OnEnable()
        {
            interactAction.Enable();
        }
        private void OnDisable()
        {
            interactAction.Disable();
        }

        /// <summary>
        /// Gets the closest Interactable and activate its highlight, also deactivate the highlight 
        /// of the last frame detected highlight if its different or if it didn't detect anything
        /// </summary>
        private void FixedUpdate()
        {
            Interactable detectedTarget = FindValidTarget();

            if(detectedTarget == null && _lastDetectedInteractable != null)
            {
                _lastDetectedInteractable.Highlight(false);
                _lastDetectedInteractable = null;
            }

            if(detectedTarget != null)
            {
                if(detectedTarget != _lastDetectedInteractable)
                {
                    _lastDetectedInteractable?.Highlight(false);
                    detectedTarget.Highlight(true);

                    _lastDetectedInteractable = detectedTarget;
                }
            }
        }

        /// <summary>
        /// Cast an overlapBox and detect anything with the interactableLayer, then retuns the closest object with IInteractable
        /// </summary>
        /// <returns></returns>
        private Interactable FindValidTarget()
        {
            if(centerPoint == null)
            {
                Debug.LogWarning("No center point to use as reference point for detection position");
                return null;
            }

            int offsetDirection = _animationHandler.IsFacingRight ? 1 : -1;
            Collider2D[] hit = Physics2D.OverlapBoxAll((Vector2)centerPoint.position + (detectionBoxOffset * offsetDirection), detectionBoxSize, 0, interactableLayerMask);
            if(hit.Length == 0)
            {
                return null;
            }

            //SqrDistance used because its faster than the real distance but still does its job
            float closestSqrDistance = (centerPoint.position - hit[0].transform.position).sqrMagnitude;
            hit[0].TryGetComponent(out Interactable detectedInteractable);

            for (int i = 1; i < hit.Length; i++)
            {
                if((centerPoint.position - hit[0].transform.position).sqrMagnitude < closestSqrDistance)
                {
                    hit[i].TryGetComponent(out Interactable interactableCandidate);
                    closestSqrDistance = (centerPoint.position - hit[i].transform.position).sqrMagnitude;
                }
            }

            return detectedInteractable;
        }

        /// <summary>
        /// Interact with the last detected interactable component, does nothing if null
        /// </summary>
        private void Interact()
        {
            _lastDetectedInteractable?.Interact(this);
        }

        private void OnDrawGizmos()
        {
            if(!enableDetectionGizmo || centerPoint == null)
            {
                return;
            }

            TryGetComponent(out PlayerAnimationHandler animationHandler);

            int offsetDirection = animationHandler.IsFacingRight ? 1 : -1;
            Color detectionColor = _interactableDetected ? Color.red : Color.yellow;
            Drawer2D.GizmoDrawBox((Vector2)centerPoint.position + (detectionBoxOffset * offsetDirection), detectionBoxSize, detectionColor);
        }
    }
}