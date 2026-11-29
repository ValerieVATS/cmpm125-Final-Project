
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

        Debug.Log("Checkpoint activated! Color changed to green.");
    }
}
