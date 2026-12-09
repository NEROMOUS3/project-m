using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public class Player : MonoBehaviour
    {
       [Header("Components References")]
       [SerializeField] private PlayerMovementComponent _movementComponentReference;
       [SerializeField] private PlayerViewComponent _viewComponentReference;
       [SerializeField] private PlayerWeaponComponent _weaponComponent;
       [Header("Input References")]
       [SerializeField] private InputActionReference _viewInputAction;
       [SerializeField] private InputActionReference _motionInputAction;
       [SerializeField] private InputActionReference _jumpInputAction;
       
       private IMovementComponent _movementComponent;
       private IViewComponent _viewComponent;
       
       private void Awake()
       {
           Initialize();
           Application.targetFrameRate = 300;
       }
       
       private void Initialize()
       {
           if (_viewComponentReference != null)
           {
               _viewComponent = _viewComponentReference;
               _viewComponent.Setup(_viewInputAction);
           }
           if (_movementComponentReference != null)
           {
               _movementComponent = _movementComponentReference;
               _movementComponent.Setup(_motionInputAction, _jumpInputAction);
           }
       }

       private void OnEnable()
       {
           _viewInputAction.action.Enable();
           _motionInputAction.action.Enable();
           _jumpInputAction.action.Enable();
          
           _viewComponent?.Enable();
           _movementComponent?.Enable();
       }

       private void OnDisable()
       {
           _viewInputAction.action.Disable();
           _motionInputAction.action.Disable();
           _jumpInputAction.action.Disable();
           
           _viewComponent?.Disable();
           _movementComponent?.Disable();
       }
    }
}
