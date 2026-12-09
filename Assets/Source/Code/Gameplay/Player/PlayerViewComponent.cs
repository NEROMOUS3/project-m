using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public class PlayerViewComponent : MonoBehaviour, IViewComponent
    {
        [Header("Components")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _povTransform;
        [SerializeField] private Transform _bodyTransform;
        [Header("Settings")]
        [SerializeField] private float _sensitivity = 1f;
        [SerializeField] private float _minVerticalAngle = -89f;
        [SerializeField] private float _maxVerticalAngle = 89f;
        
        private InputActionReference _inputAction;
        private float _verticalRotation;
        private float _horizontalRotation;
        private Vector2 _lookInput;
        private bool _initialized;
        private bool _enabled;
        
        public void Setup(InputActionReference inputAction)
        {
            _inputAction = inputAction;
            _initialized = true;
        }

        public void Enable()
        {
            _enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Disable()
        {
            _enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            if(!_initialized || !_enabled) return;
            
            UpdateView();
        }

        private void UpdateView()
        {
            var lookInput = _inputAction.action.ReadValue<Vector2>();

            var horizontalRotation = lookInput.x * _sensitivity;
            var verticalRotation = lookInput.y * _sensitivity;

            _verticalRotation -= verticalRotation;
            _verticalRotation = Mathf.Clamp(
                _verticalRotation,
                _minVerticalAngle,
                _maxVerticalAngle
            );

            _bodyTransform.Rotate(Vector3.up * horizontalRotation);

            _povTransform.localRotation = Quaternion.Euler(
                _verticalRotation,
                0f,
                0f
            );
        }
    }
}