using System;
using Kickback.Combat;
using Kickback.Core.Interfaces;
using UnityEngine;

namespace Kickback.Tank
{
    /// <summary>
    /// Handles spawning projectiles from the barrel tip and applying cannon recoil impulse,
    /// backed by a regenerating TankAmmo pool and a single emergency dry-fire dodge.
    /// </summary>
    [RequireComponent(typeof(TankMotor), typeof(TankAmmo))]
    public class TankShooter : MonoBehaviour
    {
        [Header("Firing")]
        [SerializeField] private Transform projectileSpawnPoint;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField, Min(0f)] private float recoilForce = 12f;
        [SerializeField, Min(0f)] private float fireCooldown = 0.2f;

        [Header("Dry Fire")]
        [SerializeField, Range(0.1f, 1f)] private float dryFireRecoilMultiplier = 0.5f;

        public event Action OnFired;
        public event Action OnDryFired;

        private IKnockbackable _knockbackable;
        private TankAmmo _ammo;
        private float _nextFireTime;

        private void Awake()
        {
            EnsureReferences();
        }

        private void OnEnable()
        {
            EnsureReferences();
        }

        /// <summary>
        /// Fires a projectile if ammo is available, or performs one emergency dry-fire recoil
        /// if at zero ammo, respecting the shot cooldown.
        /// </summary>
        public bool TryFire()
        {
            if (Time.time < _nextFireTime)
                return false;

            if (_ammo.TryConsumeAmmo())
            {
                _nextFireTime = Time.time + fireCooldown;

                Projectile projectile = Instantiate(
                    projectilePrefab,
                    projectileSpawnPoint.position,
                    projectileSpawnPoint.rotation);

                projectile.Launch(transform, projectileSpawnPoint.forward);
                _knockbackable.ApplyKnockback(-transform.forward * recoilForce);
                OnFired?.Invoke();
                return true;
            }

            if (_ammo.TryConsumeDryFire())
            {
                _nextFireTime = Time.time + fireCooldown;
                _knockbackable.ApplyKnockback(-transform.forward * (recoilForce * dryFireRecoilMultiplier));
                OnDryFired?.Invoke();
                return true;
            }

            return false;
        }

        private void EnsureReferences()
        {
            _knockbackable = GetComponent<IKnockbackable>();
            _ammo = GetComponent<TankAmmo>();
        }
    }
}
