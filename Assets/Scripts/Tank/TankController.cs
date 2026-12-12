using Kickback.Core.Data;
using Kickback.Core.Interfaces;
using UnityEngine;

namespace Kickback.Tank
{
    /// <summary>
    /// Reads the tank's input source once per physics tick and dispatches movement and firing.
    /// </summary>
    [RequireComponent(typeof(TankMotor), typeof(TankShooter))]
    public class TankController : MonoBehaviour
    {
        private TankMotor _motor;
        private TankShooter _shooter;
        private ITankInputSource _inputSource;

        private void Awake()
        {
            EnsureReferences();
        }

        private void OnEnable()
        {
            EnsureReferences();
        }

        /// <summary>
        /// Allows external spawners (local, AI, or future NGO) to inject an input source.
        /// </summary>
        public void SetInputSource(ITankInputSource inputSource)
        {
            _inputSource = inputSource;
        }

        private void FixedUpdate()
        {
            TankInputData input = _inputSource.ConsumeInput();

            _motor.TickMovement(input.Rotate, input.JumpPressed, Time.fixedDeltaTime);

            if (input.FirePressed)
                _shooter.TryFire();
        }

        private void EnsureReferences()
        {
            _motor = GetComponent<TankMotor>();
            _shooter = GetComponent<TankShooter>();
            _inputSource = GetComponent<ITankInputSource>();
        }
    }
}
