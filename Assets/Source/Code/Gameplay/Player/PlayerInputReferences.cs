using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source.Code.Gameplay.Player
{
    [Serializable]
    public class PlayerInputReferences
    {
        [Header("Movement")]
        [SerializeField] public InputActionReference ViewInputAction;
        [SerializeField] public InputActionReference MotionInputAction;
        [SerializeField] public InputActionReference JumpInputAction;
        [Header("Weapon")]
        [SerializeField] public InputActionReference PrimaryWeaponAction;
        [SerializeField] public InputActionReference SecondaryWeaponAction;
        [SerializeField] public InputActionReference ReloadWeaponAction;
    }
}
