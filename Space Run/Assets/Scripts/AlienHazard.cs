using System.Collections;
using UnityEngine;

/// <summary>A reusable glowing alien; the burst survives while the hazard/player respawns.</summary>
public class AlienHazard : MonoBehaviour
{
    [SerializeField] ParticleSystem impactBurst;
    [SerializeField] float impactPause = 0.55f;
    bool exploding;

    public void Hit(PlayerMovement player)
    {
        if (exploding || player == null || (GameManager.Instance != null &&
            GameManager.Instance.State != GameState.Playing)) return;
        StartCoroutine(ExplodeAndRespawn(player));
    }

    IEnumerator ExplodeAndRespawn(PlayerMovement player)
    {
        exploding = true;
        player.SetHazardStun(true);

        if (impactBurst != null)
        {
            ParticleSystem burst = Instantiate(impactBurst, transform.position + Vector3.up * 0.6f,
                Quaternion.identity);
            burst.Play();
            burst.Emit(48);
        }

        foreach (Renderer visual in GetComponentsInChildren<Renderer>()) visual.enabled = false;
        foreach (Light glow in GetComponentsInChildren<Light>()) glow.enabled = false;
        GetComponent<Collider>().enabled = false;
        // Real time makes the hit legible even on the third death (GameOver pauses time).
        yield return new WaitForSecondsRealtime(impactPause);
        if (player != null)
        {
            player.Respawn();
            player.SetHazardStun(false);
        }
        yield return new WaitForSecondsRealtime(0.5f);
        foreach (Renderer visual in GetComponentsInChildren<Renderer>()) visual.enabled = true;
        foreach (Light glow in GetComponentsInChildren<Light>()) glow.enabled = true;
        GetComponent<Collider>().enabled = true;
        exploding = false;
    }
}
