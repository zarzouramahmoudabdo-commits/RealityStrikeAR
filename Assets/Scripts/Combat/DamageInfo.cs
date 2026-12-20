using UnityEngine;

namespace RealityStrike.Combat
{
    /// <summary>Immutable description of a single damage event.</summary>
    public readonly struct DamageInfo
    {
        /// <summary>Damage amount before shield/armor handling.</summary>
        public readonly float amount;

        /// <summary>Identifier of the attacker (player id, or -1 for environment/AI).</summary>
        public readonly int attackerId;

        /// <summary>World position of the hit.</summary>
        public readonly Vector3 point;

        /// <summary>Surface normal at the hit point.</summary>
        public readonly Vector3 normal;

        public DamageInfo(float amount, int attackerId, Vector3 point, Vector3 normal)
        {
            this.amount = amount;
            this.attackerId = attackerId;
            this.point = point;
            this.normal = normal;
        }
    }
}
