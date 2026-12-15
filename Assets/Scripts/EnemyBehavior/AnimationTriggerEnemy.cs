using UnityEngine;

public class AnimationTriggerEnemy : MonoBehaviour
{
    [SerializeField] private EnemyAttack enemyAttackscript;

    [SerializeField] private EnemyDetection detection;
    

    public void AnimationTrigger()
    {
        detection.isAttacking = false;
        enemyAttackscript.PlayerOnHit(1);
    }
}
