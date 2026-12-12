using System;
using UnityEngine;

namespace Kickback.Tank
{
    /// <summary>
    /// Manages a continuously regenerating ammo pip pool plus one emergency dry-fire
    /// charge whenever the tank reaches zero ammo.
    /// </summary>
    public class TankAmmo : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxAmmo = 3;
        [SerializeField, Min(0.05f)] private float regenDuration = 0.8f;

        public int MaxAmmo => maxAmmo;
        public int CurrentAmmo { get; private set; }
        public float RegenProgress => CurrentAmmo < maxAmmo ? Mathf.Clamp01(_regenTimer / regenDuration) : 1f;
        public bool CanDryFire => CurrentAmmo == 0 && _dryFireAvailable;

        public event Action<int, int> OnAmmoChanged;

        private float _regenTimer;
        private bool _dryFireAvailable;

        private void Awake()
        {
            ResetAmmo();
        }

        private void Update()
        {
            if (CurrentAmmo >= maxAmmo)
            {
                _regenTimer = 0f;
                return;
            }

            _regenTimer += Time.deltaTime;
            while (_regenTimer >= regenDuration && CurrentAmmo < maxAmmo)
            {
                _regenTimer -= regenDuration;
                CurrentAmmo++;
                _dryFireAvailable = true;
                OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
            }

            if (CurrentAmmo >= maxAmmo)
                _regenTimer = 0f;
        }

        /// <summary>
        /// Refills ammo to max, clears the regen timer, and restores emergency dry fire.
        /// </summary>
        public void ResetAmmo()
        {
            CurrentAmmo = maxAmmo;
            _regenTimer = 0f;
            _dryFireAvailable = true;
            OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
        }

        /// <summary>
        /// Consumes one ammo pip if available; continuous regen is never reset by firing.
        /// </summary>
        public bool TryConsumeAmmo()
        {
            if (CurrentAmmo <= 0)
                return false;

            CurrentAmmo--;
            OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
            return true;
        }

        /// <summary>
        /// Consumes the single emergency dry-fire charge allowed when at zero ammo.
        /// </summary>
        public bool TryConsumeDryFire()
        {
            if (CurrentAmmo > 0 || !_dryFireAvailable)
                return false;

            _dryFireAvailable = false;
            return true;
        }

        /// <summary>
        /// Updates maximum ammo capacity (e.g. from Upgrade Cards), optionally refilling.
        /// </summary>
        public void SetMaxAmmo(int newMaxAmmo, bool refill = true)
        {
            if (newMaxAmmo <= 0)
                throw new ArgumentOutOfRangeException(nameof(newMaxAmmo), newMaxAmmo, "Max ammo must be positive.");

            maxAmmo = newMaxAmmo;
            CurrentAmmo = refill ? maxAmmo : Mathf.Min(CurrentAmmo, maxAmmo);
            if (CurrentAmmo >= maxAmmo)
                _regenTimer = 0f;

            OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
        }

        /// <summary>
        /// Updates the time required to regenerate one ammo pip (e.g. Quick Loader card).
        /// </summary>
        public void SetRegenDuration(float newDuration)
        {
            if (newDuration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(newDuration), newDuration, "Regen duration must be positive.");

            regenDuration = newDuration;
        }
    }
}
