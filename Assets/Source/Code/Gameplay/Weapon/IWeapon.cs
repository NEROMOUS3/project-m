using UnityEngine;

namespace Source.Code.Gameplay.Weapon
{
    public interface IWeapon
    {
        public void PerformPrimaryAction(Vector3 target);
        public void PerformSecondaryAction(Vector3 target);
        public void Reload();
    }
}
