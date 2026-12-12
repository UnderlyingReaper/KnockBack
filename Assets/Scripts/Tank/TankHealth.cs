using System;
using Kickback.Core.Interfaces;
using UnityEngine;

namespace Kickback.Tank
{
    /// <summary>
    /// Tracks tank hit points, emits local and global damage/death events, and deactivates on elimination.
    /// </summary>
    public class TankHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public float NormalizedHealth => CurrentHealth / maxHealth;
        public bool IsAlive => !_isDead;

        public event Action<float, float> OnHealthChanged;
        public event Action<float> OnDamaged;
        public event Action OnDied;

        private bool _isDead;

        private void Awake()
        {
            ResetHealth();
        }

        /// <summary>
        /// Restores full health and clears the eliminated state (e.g. for round respawns).
        /// </summary>
        public void ResetHealth()
        {
            _isDead = false;
            CurrentHealth = maxHealth;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>
        /// Updates maximum health (e.g. from Upgrade Cards), optionally refilling to full.
        /// </summary>
        public void SetMaxHealth(float newMaxHealth, bool refill = true)
        {
            if (newMaxHealth <= 0f)
                throw new ArgumentOutOfRangeException(nameof(newMaxHealth), newMaxHealth, "Max health must be positive.");

            maxHealth = newMaxHealth;
            CurrentHealth = refill ? maxHealth : Mathf.Min(CurrentHealth, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (_isDead || amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnDamaged?.Invoke(amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            GameEvents.CallOnTankDamaged(gameObject, CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f)
                Die();
        }

        public void Heal(float amount)
        {
            if (_isDead || amount <= 0f)
                return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void Kill()
        {
            if (_isDead)
                return;

            CurrentHealth = 0f;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            Die();
        }

        [ContextMenu("Take 25 Damage")]
        private void DebugTake25Damage()
        {
            if (!Application.isPlaying) return;
            TakeDamage(25f);
        }

        [ContextMenu("Kill Tank")]
        private void DebugKillTank()
        {
            if (!Application.isPlaying) return;
            Kill();
        }

        private void Die()
        {
            _isDead = true;
            OnDied?.Invoke();
            GameEvents.CallOnTankDied(gameObject);
            GameEvents.CallOnTankRemoved(gameObject);
            gameObject.SetActive(false);
        }
    }
}
