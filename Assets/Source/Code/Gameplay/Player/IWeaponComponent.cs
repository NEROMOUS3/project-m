using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public interface IWeaponComponent
    {
        public void Setup(InputActionReference primaryActionInput, InputActionReference secondaryActionInput, InputActionReference reloadActionInput);
    }
}
