using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    public class MeleeEnemy : Enemy
    {
        protected override void Attack() => Animator.SetTrigger("Attack");

        // Animation Event target on the hit frame of every melee Attack clip (Art/Animations/Enemies/*/Attack.anim); do not rename.
        public void DealDamage()
        {
            if (!IsWithinAttackRange(CurrentTarget)) return;
            // TODO: apply Stats.Damage once targets have a health component.
        }
    }
}
