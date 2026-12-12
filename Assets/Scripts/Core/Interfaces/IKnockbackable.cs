using UnityEngine;

namespace Kickback.Core.Interfaces
{
    /// <summary>
    /// Contract for any entity that can receive a physics knockback impulse.
    /// </summary>
    public interface IKnockbackable
    {
        void ApplyKnockback(Vector3 impulse);
    }
}
