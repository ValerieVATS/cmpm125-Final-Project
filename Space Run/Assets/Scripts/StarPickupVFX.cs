using UnityEngine;

/// <summary>Lets the star's own sparkles burst briefly after the pickup is destroyed.</summary>
public class StarPickupVFX : MonoBehaviour
{
    public void PlayPickupBurst()
    {
        Transform sparkle = transform.Find("StarSparkles");
        if (sparkle == null) return;

        sparkle.SetParent(null, true);
        ParticleSystem particles = sparkle.GetComponent<ParticleSystem>();
        if (particles != null)
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            particles.Emit(24);
        }
        Destroy(sparkle.gameObject, 1.4f);
    }
}
