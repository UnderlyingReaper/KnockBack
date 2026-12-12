namespace Kickback.Core.Interfaces
{
    /// <summary>
    /// Contract for any entity that can take damage or be eliminated.
    /// </summary>
    public interface IDamageable
    {
        float CurrentHealth { get; }
        float MaxHealth { get; }
        bool IsAlive { get; }

        void TakeDamage(float amount);
        void Kill();
    }
}
