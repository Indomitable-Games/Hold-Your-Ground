using HoldYourGround.Content.Defs;
using UnityEngine;
using UnityEngine.Pool;

namespace HoldYourGround.Battle.Enemies;

public class ShooterEnemy : Enemy
{
    // Parameter on ShooterZombie.controller and Flyer.controller; do not rename.
    private static readonly int ShootUpParam = Animator.StringToHash("ShootUp");

    [SerializeField] private Projectile projectilePrefab;

    // Shots are children of the shooter, so a dead shooter takes its shots (in flight and pooled) with it.
    private ObjectPool<Projectile> projectiles;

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
        if (projectilePrefab == null)
        {
            Debug.LogError($"{name}: {nameof(projectilePrefab)} is not assigned");
            return;
        }
        projectiles = new ObjectPool<Projectile>(
            () =>
            {
                Projectile projectile = Instantiate(projectilePrefab, transform);
                projectile.SetPool(projectiles);
                return projectile;
            },
            projectile => projectile.gameObject.SetActive(true),
            projectile => projectile.gameObject.SetActive(false),
            projectile => Destroy(projectile.gameObject),
            collectionCheck: false);
    }

    protected override void Attack()
    {
        if (Stats.Projectile == null)
        {
            Debug.LogError($"{name}: enemy '{Stats.Id}' has no 'projectile' in its JSON but spawned as a {nameof(ShooterEnemy)}");
            return;
        }

        Vector2 muzzle = Muzzle;
        Vector2 aim = ClosestPointOnTarget(muzzle) - muzzle;
        float elevation = Mathf.Atan2(aim.y, Mathf.Abs(aim.x)) * Mathf.Rad2Deg;
        Animator.SetBool(ShootUpParam, elevation >= Stats.Projectile.UpwardAngle);
        Animator.SetTrigger(AttackTrigger);
    }

    // Animation Event target on the spit frame of both shoot clips (Art/Animations/Enemies/ShooterZombie/Shoot*.anim); do not rename.
    public void Shoot()
    {
        if (CurrentTarget == null || projectiles == null || Stats.Projectile == null) return;

        Vector2 muzzle = Muzzle;
        Vector2 direction = (ClosestPointOnTarget(muzzle) - muzzle).normalized;
        projectiles.Get().Launch(muzzle, direction * Stats.Projectile.Speed, Stats.Damage, TargetLayer | GroundLayer, Stats.Projectile.Lifetime);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (Stats?.Projectile == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(Muzzle, 0.1f);
    }
}
