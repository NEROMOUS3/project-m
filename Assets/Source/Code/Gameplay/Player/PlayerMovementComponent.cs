using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    //###################################
    //## Source Engine Based Movement ## 
    //##################################
    
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovementComponent : MonoBehaviour, IMovementComponent
    {
        [Header("References")]
        [SerializeField] private Transform _bodyTransform;

        [SerializeField] private CharacterController _cController;

        [Header("Ground Movement")]
        [SerializeField] private float _groundAcceleration = 10f;
        [SerializeField] private float _groundFriction = 4f;
        [SerializeField] private float _stopSpeed = 1f;
        [SerializeField] private float _maxGroundSpeed = 8f;
        
        [Header("Air Movement")]
        [SerializeField] private float _airAcceleration = 10f;
        [SerializeField] private float _maxAirWishSpeed = 4f;

        [Header("Jump")]
        [SerializeField] private float _jumpForce = 8f;
        [SerializeField] private float _gravity = 20f;
        [SerializeField] private float _jumpBufferDuration = 0.1f;
        [SerializeField] private bool _autoBunnyHop = true;

        private InputActionReference _moveAction;
        private InputActionReference _jumpAction;

        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private float _jumpBufferTimer;

        private bool _isGrounded;
        private bool _isActive;

        public void Setup(
            InputActionReference moveAction,
            InputActionReference jumpAction
        )
        {
            _moveAction = moveAction;
            _jumpAction = jumpAction;

            _cController = GetComponent<CharacterController>();
        }

        public void Enable()
        {
            _isActive = true;
        }

        public void Disable()
        {
            _isActive = false;
        }

        private void Update()
        {
            if (!_isActive)
            {
                return;
            }

            UpdateGroundState();
            UpdateJump();
            UpdateMovement();
            UpdateGravity();
            ApplyMovement();
        }

        private void UpdateGroundState()
        {
            _isGrounded = _cController.isGrounded;

            if (_isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
        }

        private void UpdateJump()
        {
            if (_jumpAction.action.WasPressedThisFrame())
            {
                _jumpBufferTimer = _jumpBufferDuration;
            }
            else
            {
                _jumpBufferTimer -= Time.deltaTime;
            }

            bool jumpRequested =
                (_autoBunnyHop && _jumpAction.action.IsPressed()) ||
                _jumpBufferTimer > 0f;

            if (jumpRequested && _isGrounded)
            {
                _verticalVelocity = _jumpForce;
                _isGrounded = false;
                _jumpBufferTimer = 0f;
            }
        }

        private void UpdateMovement()
        {
            Vector2 input = _moveAction.action.ReadValue<Vector2>();

            Vector3 wishDirection =
                _bodyTransform.forward * input.y +
                _bodyTransform.right * input.x;

            wishDirection.y = 0f;

            float wishSpeed = wishDirection.magnitude;

            if (wishSpeed > 1f)
            {
                wishDirection.Normalize();
                wishSpeed = 1f;
            }
            else if (wishSpeed > 0f)
            {
                wishDirection.Normalize();
            }

            wishSpeed *= _maxGroundSpeed;

            if (_isGrounded)
            {
                ApplyFriction();

                Accelerate(
                    wishDirection,
                    wishSpeed,
                    _groundAcceleration
                );
            }
            else
            {
                AirAccelerate(
                    wishDirection,
                    wishSpeed,
                    _airAcceleration
                );
            }
        }

        private void ApplyFriction()
        {
            float speed = _horizontalVelocity.magnitude;

            if (speed < 0.1f)
            {
                _horizontalVelocity = Vector3.zero;
                return;
            }

            float control = Mathf.Max(speed, _stopSpeed);
            float drop = control * _groundFriction * Time.deltaTime;

            float newSpeed = Mathf.Max(speed - drop, 0f);

            _horizontalVelocity *= newSpeed / speed;
        }

        private void Accelerate(
            Vector3 wishDirection,
            float wishSpeed,
            float acceleration
        )
        {
            if (wishSpeed <= 0f)
            {
                return;
            }

            float currentSpeed = Vector3.Dot(
                _horizontalVelocity,
                wishDirection
            );

            float addSpeed = wishSpeed - currentSpeed;

            if (addSpeed <= 0f)
            {
                return;
            }

            float accelerationSpeed =
                acceleration * Time.deltaTime * wishSpeed;

            accelerationSpeed = Mathf.Min(
                accelerationSpeed,
                addSpeed
            );

            _horizontalVelocity += wishDirection * accelerationSpeed;
        }
        
        private void AirAccelerate(
            Vector3 wishDirection,
            float wishSpeed,
            float acceleration
        )
        {
            float cappedWishSpeed = Mathf.Min(
                wishSpeed,
                _maxAirWishSpeed
            );

            float currentSpeed = Vector3.Dot(
                _horizontalVelocity,
                wishDirection
            );

            float addSpeed = cappedWishSpeed - currentSpeed;

            if (addSpeed <= 0f)
            {
                return;
            }

            float accelerationSpeed =
                acceleration * Time.deltaTime * wishSpeed;

            accelerationSpeed = Mathf.Min(
                accelerationSpeed,
                addSpeed
            );

            _horizontalVelocity += wishDirection * accelerationSpeed;
        }

        private void UpdateGravity()
        {
            if (!_isGrounded)
            {
                _verticalVelocity -= _gravity * Time.deltaTime;
            }
        }

        private void ApplyMovement()
        {
            Vector3 velocity = _horizontalVelocity;
            velocity.y = _verticalVelocity;

            CollisionFlags collisionFlags = _cController.Move(
                velocity * Time.deltaTime
            );

            if ((collisionFlags & CollisionFlags.Below) != 0)
            {
                _isGrounded = true;
            }

            if ((collisionFlags & CollisionFlags.Above) != 0 &&
                _verticalVelocity > 0f)
            {
                _verticalVelocity = 0f;
            }
        }
    }
}
