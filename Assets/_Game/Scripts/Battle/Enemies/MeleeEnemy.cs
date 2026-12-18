namespace HoldYourGround.Battle.Enemies;

public class MeleeEnemy : Enemy
{
    protected override void Attack() => Animator.SetTrigger(AttackTrigger);

    // Animation Event target on the hit frame of every melee Attack clip (Art/Animations/Enemies/*/Attack.anim); do not rename.
    public void DealDamage()
    {
        if (!IsWithinAttackRange()) return;
        // TODO: apply Stats.Damage once targets have a health component.
    }
}
