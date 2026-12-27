using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BuildYourTrain.Gameplay
{
    public class TapInput : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionReference tapAction;
        [SerializeField] private InputActionReference positionAction;

        public event Action<Vector2> Tapped;

        private void OnEnable()
        {
            tapAction.action.Enable();
            positionAction.action.Enable();
        }

        private void OnDisable()
        {
            tapAction.action.Disable();
            positionAction.action.Disable();
        }

        private void Update()
        {
            if (tapAction.action.WasPressedThisFrame())
            {
                Tapped?.Invoke(positionAction.action.ReadValue<Vector2>());
            }
        }
    }
}
