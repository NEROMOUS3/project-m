using UnityEngine;

namespace Source.Code.Gameplay.Weapon
{
    public abstract class WeaponBase : MonoBehaviour, IWeapon
    {
        
        public virtual void PerformPrimaryAction(Vector3 target)
        {
            throw new System.NotImplementedException();
        }

        public virtual void PerformSecondaryAction(Vector3 target)
        {
            throw new System.NotImplementedException();
        }

        public virtual void Reload()
        {
            throw new System.NotImplementedException();
        }
    }
}
