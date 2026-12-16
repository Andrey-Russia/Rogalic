using UnityEngine;

namespace Rogalik
{
    // Armored beetle: frontal damage reduction is configured on CombatActor.
    public sealed class ChaseEnemy : EnemyBehaviour
    {
        protected override Vector2 Tick(float deltaTime)
        {
            Actor.Facing = TargetOffset.normalized;
            TryContactAttack();
            return TargetOffset.sqrMagnitude < 0.1f ? Vector2.zero : Actor.Facing * Speed;
        }
    }
}
