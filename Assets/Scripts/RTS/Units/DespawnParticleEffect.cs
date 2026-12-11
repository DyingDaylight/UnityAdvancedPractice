using UnityEngine;

public class DespawnParticleEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;

    public void Play()
    {
        transform.SetParent(null, true);
        particles.Play();
    }
}
