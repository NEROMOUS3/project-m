using Source.Code.Gameplay.Weapon;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public class PlayerWeaponComponent : MonoBehaviour, IWeaponComponent
    {
        [SerializeField] private Transform _viewPoint;
        [SerializeField] private float _maxTargetDistance;
        [SerializeField] private WeaponBase[] _weapons;
        private InputActionReference _primaryAttackInput;
        private InputActionReference _secondaryAttackInput;
        private InputActionReference _reloadInput;

        private IWeapon _currentWeapon;

        public void Setup(InputActionReference primaryActionInput, InputActionReference secondaryActionInput, InputActionReference reloadActionInput)
        {
            _primaryAttackInput = primaryActionInput;
            _secondaryAttackInput = secondaryActionInput;
            _reloadInput = reloadActionInput;
        }

        private void Start()
        {
            if (_weapons.Length > 0)
                _currentWeapon = _weapons[0];
        }

        private void Update()
        {
            if(_primaryAttackInput.action.WasPerformedThisFrame())
                PerformPrimaryWeaponAction();
            if (_secondaryAttackInput.action.WasPerformedThisFrame())
                PerformSecondaryWeaponAction();
            if (_reloadInput.action.WasPerformedThisFrame())
                PerformReload();
        }
        
        private void PerformPrimaryWeaponAction()
        {
            _currentWeapon?.PerformPrimaryAction(CalculateTargetPoint());
        }

        private void PerformSecondaryWeaponAction()
        {
            _currentWeapon?.PerformSecondaryAction(CalculateTargetPoint());
        }

        private void PerformReload()
        {
            _currentWeapon?.Reload();
        }

        private Vector3 CalculateTargetPoint()
        {
            var ray = new Ray(
                _viewPoint.position,
                _viewPoint.forward
            );

            Vector3 targetPoint;

            targetPoint = Physics.Raycast(ray, out var hit, _maxTargetDistance) ? hit.point : ray.GetPoint(_maxTargetDistance);
            
            return targetPoint;
        }
    }
}
