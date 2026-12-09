using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    public interface IViewComponent
    {
        public void Setup(InputActionReference inputAction);
        public void Enable();
        public void Disable();
    }
}