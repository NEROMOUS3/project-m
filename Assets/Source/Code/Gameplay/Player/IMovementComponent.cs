using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public interface IMovementComponent
    {
        public void Setup(InputActionReference moveAction, InputActionReference jumpAction);
        public void Enable();
        public void Disable();

    }
}