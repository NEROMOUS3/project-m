using UnityEngine;

namespace Source.Code.Gameplay.Weapon
{
    public class PistolWeapon : WeaponBase
    {
        [SerializeField] private Transform _muzzlePoint;

        public override void PerformPrimaryAction(Vector3 target)
        {
            var direction = GetDirection(target);
        }

        public override void PerformSecondaryAction(Vector3 target)
        {
            var direction = GetDirection(target);
        }

        public override void Reload()
        {
            
        }

        private Vector3 GetDirection(Vector3 targetPoint)
        {
            var direction = (targetPoint - _muzzlePoint.position).normalized;
            return direction;
        }
    }
}
