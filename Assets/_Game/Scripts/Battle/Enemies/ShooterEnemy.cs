using HoldYourGround.Content.Defs;
using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    public class ShooterEnemy : Enemy
    {
        [SerializeField] private Projectile projectilePrefab;

        private Vector2 Muzzle
        {
            get
            {
                OffsetDef offset = Stats.Projectile.MuzzleOffset;
                return (Vector2)transform.position + new Vector2(offset.X * FacingX, offset.Y);
            }
        }

        protected override void Awake()
        {
            base.Awake();
            if (!projectilePrefab)
                Debug.LogError($"{name}: {nameof(projectilePrefab)} is not assigned");
        }

        protected override void Attack()
        {
            if (Stats.Projectile == null)
            {
                Debug.LogError($"{name}: enemy '{Stats.Id}' has no 'projectile' in its JSON but spawned as a {nameof(ShooterEnemy)}");
                return;
            }

            Vector2 aim = ClosestPointOn(CurrentTarget, Muzzle) - Muzzle;
            float elevation = Mathf.Atan2(aim.y, Mathf.Abs(aim.x)) * Mathf.Rad2Deg;
            Animator.SetBool("ShootUp", elevation >= Stats.Projectile.UpwardAngle);
            Animator.SetTrigger("Attack");
        }

        // Animation Event target on the spit frame of both shoot clips (Art/Animations/Enemies/ShooterZombie/Shoot*.anim); do not rename.
        public void Shoot()
        {
            if (!CurrentTarget || !projectilePrefab || Stats.Projectile == null) return;

            Vector2 muzzle = Muzzle;
            Vector2 direction = (ClosestPointOn(CurrentTarget, muzzle) - muzzle).normalized;
            // Parented so a dead shooter takes its shots with it.
            Projectile projectile = Instantiate(projectilePrefab, muzzle, Quaternion.identity, transform);
            projectile.Init(direction * Stats.Projectile.Speed, Stats.Damage, TargetLayer | GroundLayer, Stats.Projectile.Lifetime);
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            if (Stats?.Projectile == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(Muzzle, 0.1f);
        }
    }
}
