using Kickback.Core.Data;
using Kickback.Core.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kickback.Input
{
    public enum ControlSchemeOption
    {
        KeyboardP1,
        KeyboardP2,
        Gamepad
    }

    /// <summary>
    /// Reads New Input System actions for a single tank, locked to a control scheme
    /// and optional physical device so local players never cross-talk.
    /// </summary>
    public class LocalTankInput : MonoBehaviour, ITankInputSource
    {
        [SerializeField] private ControlSchemeOption controlScheme = ControlSchemeOption.KeyboardP1;
        [SerializeField, Range(0f, 0.5f)] private float rotateDeadzone = 0.05f;

        private InputSystem_Actions _actions;
        private bool _fireQueued;
        private bool _jumpQueued;
        private bool _isSubscribed;

        private void Awake()
        {
            EnsureInitialized(null, controlScheme.ToString());
        }

        private void OnEnable()
        {
            if (_actions == null)
                EnsureInitialized(null, controlScheme.ToString());

            _actions.Player.Enable();
            Subscribe();
        }

        private void OnDisable()
        {
            if (_actions == null) return;

            Unsubscribe();
            _actions.Player.Disable();
            _fireQueued = false;
            _jumpQueued = false;
        }

        private void OnDestroy()
        {
            if (_actions == null) return;

            Unsubscribe();

            // Disable all maps before Dispose so InputSystem_Actions' finalizer assert never fires.
            if (_actions.Player.enabled)
                _actions.Player.Disable();
            if (_actions.UI.enabled)
                _actions.UI.Disable();

            _actions.Dispose();
            _actions = null;
        }

        private void OnValidate()
        {
            if (!Application.isPlaying || _actions == null) return;

            EnsureInitialized(null, controlScheme.ToString());
        }

        /// <summary>
        /// Assigns a physical device and control scheme dynamically (e.g. when spawning P2 or gamepads).
        /// </summary>
        public void Initialize(InputDevice device, string schemeName)
        {
            EnsureInitialized(device, schemeName);
        }

        public TankInputData ConsumeInput()
        {
            if (_actions == null || !_actions.Player.enabled)
                return default;

            float rawRotate = _actions.Player.Move.ReadValue<Vector2>().x;
            float rotate = Mathf.Abs(rawRotate) < rotateDeadzone
                ? 0f
                : Mathf.Clamp(rawRotate, -1f, 1f);

            bool firePressed = _fireQueued;
            _fireQueued = false;

            bool jumpPressed = _jumpQueued;
            _jumpQueued = false;

            return new TankInputData
            {
                Rotate = rotate,
                FirePressed = firePressed,
                JumpPressed = jumpPressed
            };
        }

        private void EnsureInitialized(InputDevice device, string schemeName)
        {
            if (_actions == null)
                _actions = new InputSystem_Actions();

            if (!string.IsNullOrEmpty(schemeName))
                _actions.bindingMask = InputBinding.MaskByGroup(schemeName);

            if (device != null)
                _actions.devices = new[] { device };
            else
                _actions.devices = null;
        }

        private void Subscribe()
        {
            if (_isSubscribed) return;

            _actions.Player.Attack.performed += HandleAttackPerformed;
            _actions.Player.Jump.performed += HandleJumpPerformed;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed) return;

            _actions.Player.Attack.performed -= HandleAttackPerformed;
            _actions.Player.Jump.performed -= HandleJumpPerformed;
            _isSubscribed = false;
        }

        private void HandleAttackPerformed(InputAction.CallbackContext _)
        {
            _fireQueued = true;
        }

        private void HandleJumpPerformed(InputAction.CallbackContext _)
        {
            _jumpQueued = true;
        }
    }
}
