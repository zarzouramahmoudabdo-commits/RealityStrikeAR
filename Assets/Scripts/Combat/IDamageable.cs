namespace RealityStrike.Combat
{
    /// <summary>Implemented by anything that can receive damage (targets, drones, players).</summary>
    public interface IDamageable
    {
        /// <summary>True while the object still has health left.</summary>
        bool IsAlive { get; }

        /// <summary>Applies a damage event. Implementations must ignore it when already dead.</summary>
        void TakeDamage(DamageInfo info);
    }
}
