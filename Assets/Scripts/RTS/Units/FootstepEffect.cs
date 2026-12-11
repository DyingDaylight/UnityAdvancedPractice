using UnityEngine;

public class FootstepEffect : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private int particleCount = 5;
    [SerializeField] private float threshold = 0.5f;
    
    private static readonly int FootstepId = Animator.StringToHash("Footstep");

    private bool wasAboveThreshold;
    
    private void LateUpdate()
    {
        float value = animator.GetFloat(FootstepId);
        bool isAboveThreshold = value >= threshold;

        if (isAboveThreshold && !wasAboveThreshold)
            particles.Emit(particleCount);

        wasAboveThreshold = isAboveThreshold;
    }
}
