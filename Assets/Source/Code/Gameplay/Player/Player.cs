using UnityEngine;

namespace Source.Code.Gameplay.Player
{
    public class Player : MonoBehaviour
    {
       [Header("Components References")]
       [SerializeField] private PlayerMovementComponent _movementComponentReference;
       [SerializeField] private PlayerViewComponent _viewComponentReference;
       [SerializeField] private PlayerWeaponComponent _weaponComponentReference;

       [Header("Input References")] 
       [SerializeField] private PlayerInputReferences _inputReferences;
       
       private IMovementComponent _movementComponent;
       private IViewComponent _viewComponent;
       private IWeaponComponent _weaponComponent;
       
       private void Awake()
       {
           Initialize();
       }
       
       private void Initialize()
       {
           if (_viewComponentReference != null)
           {
               _viewComponent = _viewComponentReference;
               _viewComponent.Setup(_inputReferences.ViewInputAction);
           }
           if (_movementComponentReference != null)
           {
               _movementComponent = _movementComponentReference;
               _movementComponent.Setup(_inputReferences.MotionInputAction, _inputReferences.JumpInputAction);
           }
           
           if (_weaponComponentReference != null)
           {
               _weaponComponent = _weaponComponentReference;
               _weaponComponent.Setup(_inputReferences.PrimaryWeaponAction, _inputReferences.SecondaryWeaponAction, _inputReferences.ReloadWeaponAction);
           }
       }

       private void OnEnable()
       {
           EnableInputActions();
          
           _viewComponent?.Enable();
           _movementComponent?.Enable();
       }

       private void OnDisable()
       {
           DisableInputActions();
           
           _viewComponent?.Disable();
           _movementComponent?.Disable();
       }
       
       private void EnableInputActions()
       {
           _inputReferences.ViewInputAction.action.Enable();
           _inputReferences.MotionInputAction.action.Enable();
           _inputReferences.JumpInputAction.action.Enable();
           _inputReferences.PrimaryWeaponAction.action.Enable();
           _inputReferences.SecondaryWeaponAction.action.Enable();
           _inputReferences.ReloadWeaponAction.action.Enable();
       }
       
       private void DisableInputActions()
       {
           _inputReferences.ViewInputAction.action.Disable();
           _inputReferences.MotionInputAction.action.Disable();
           _inputReferences.JumpInputAction.action.Disable();
           _inputReferences.PrimaryWeaponAction.action.Disable();
           _inputReferences.SecondaryWeaponAction.action.Disable();
           _inputReferences.ReloadWeaponAction.action.Disable();
       }
    }
}
