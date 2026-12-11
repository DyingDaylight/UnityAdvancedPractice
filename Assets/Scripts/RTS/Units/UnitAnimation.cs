using UnityEngine;
using UnityEngine.AI;

namespace RTS.Units
{
    public class UnitAnimation : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private float speedDampTime = 0.1f;
        
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");
        private static readonly int AnimationOffsetId = Animator.StringToHash("AnimationOffset");
        private static readonly int WaveId = Animator.StringToHash("Wave");
        private static readonly int MirrorHitId = Animator.StringToHash("MirrorHit");

        private void Start()
        {
            animator.SetFloat(AnimationOffsetId, Random.value);
        }
        
        private void Update()
        {
            animator.SetFloat(SpeedHash, agent.velocity.magnitude, speedDampTime, Time.deltaTime);
        }
        
        public void PlayAttack()
        {
            animator.SetTrigger(AttackHash);
        }

        public void PlayHit()
        {
            animator.SetBool(MirrorHitId, Random.value < 0.5f);
            animator.SetTrigger(HitHash);
        }

        public void PlayDeath()
        {
            animator.ResetTrigger(AttackHash);
            animator.ResetTrigger(HitHash);
            animator.SetBool(IsDeadHash, true);
        }
        
        public void Revive()
        {
            animator.ResetTrigger(AttackHash);
            animator.ResetTrigger(HitHash);
            animator.SetBool(IsDeadHash, false);
        }
        
        public void PlayWave()
        {
            animator.SetTrigger(WaveId);
        }
    }
}