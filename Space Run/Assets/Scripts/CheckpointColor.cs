
using UnityEngine;

public class CheckpointColor : MonoBehaviour
{
    [Header("Checkpoint Materials")]
    public Material inactiveMaterial;
    public Material activeMaterial;

    private Renderer checkpointRenderer;
    private bool activated = false;

    void Start()
    {
        checkpointRenderer = GetComponent<Renderer>();

        // Start as red
        if (inactiveMaterial != null)
        {
            checkpointRenderer.material = inactiveMaterial;
        }
    }

    public void ActivateCheckpoint()
    {
        // Prevent activating the same checkpoint repeatedly
        if (activated)
        {
            return;
        }

        activated = true;

        // Change from red to green
        if (activeMaterial != null)
        {
            checkpointRenderer.material = activeMaterial;
        }
        // A brief green flash and sound make the new respawn point unmistakable.
        GameObject flare = new GameObject("CheckpointFlash");
        flare.transform.position = transform.position + Vector3.up;
        Light flash = flare.AddComponent<Light>();
        flash.type = LightType.Point;
        flash.color = new Color(0.25f, 1f, 0.5f);
        flash.range = 5f;
        flash.intensity = 3f;
        Destroy(flare, 0.7f);
        AudioManager.Instance?.PlaySFX(Resources.Load<AudioClip>("CheckpointChime"), 0.7f);

        Debug.Log("Checkpoint activated! Color changed to green.");
    }
}
