using System;
using RTS.Units;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RTS.Systems
{
    public class AnimationDebugController : MonoBehaviour
    {
        [SerializeField] private SelectionManager selectionManager;

        private void Update()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame)
                ApplyToSelected(animation => animation.PlayAttack());

            if (keyboard.digit2Key.wasPressedThisFrame)
                ApplyToSelected(animation => animation.PlayHit());

            if (keyboard.digit3Key.wasPressedThisFrame)
                ApplyToSelected(animation => animation.PlayDeath());

            if (keyboard.digit4Key.wasPressedThisFrame)
                ApplyToSelected(animation => animation.Revive());
            
            if (keyboard.digit5Key.wasPressedThisFrame)
                ApplyToSelected(animation => animation.PlayWave());
        }
        
        private void ApplyToSelected(System.Action<UnitAnimation> action)
        {
            foreach (var unit in selectionManager.SelectedUnits)
            {
                if (unit.TryGetComponent<UnitAnimation>(out var animation))
                    action(animation);
            }
        }
    }
}