
using UnityEngine;
using TMPro;

public class PlayerInteractions : MonoBehaviour
{
    [Header("Star Collection")]
    public int starsCollected = 0;
    public int requiredStars = 3;

    [Header("UI")]
    public TMP_Text starCounterText;

    [Header("Level Progression")]
    public GameObject exitGate;

    private PlayerMovement movement;
    private SpaceConstellationPuzzle puzzle;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        puzzle = FindFirstObjectByType<SpaceConstellationPuzzle>();

        // Keep total stars between scene loads, even when the first scene is played directly.
        if (GameManager.Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>();

        UpdateStarCounter();

        if (exitGate != null)
        {
            exitGate.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Star"))
        {
            other.GetComponent<StarPickupVFX>()?.PlayPickupBurst();
            AudioManager.Instance?.PlaySFX(Resources.Load<AudioClip>("StarChime"), 0.65f);
            starsCollected++;
            GameManager.Instance?.AddStars(1);

            UpdateStarCounter();

            Debug.Log("Stars: " +
                starsCollected + "/" + requiredStars);

            Destroy(other.gameObject);

            if (starsCollected == requiredStars)
            {
                Debug.Log("All stars collected! Complete the constellation to open the exit.");
                if (puzzle != null) puzzle.OpenPuzzle();
                else if (exitGate != null) exitGate.SetActive(true);
            }
        }

        if (other.CompareTag("Checkpoint"))
        {
            // Save the checkpoint as the new respawn position
            movement.SetCheckpoint(
                other.transform.position + Vector3.up * 1.5f
            );

            // Change the checkpoint color to green
            CheckpointColor checkpoint =
                other.GetComponent<CheckpointColor>();

            if (checkpoint != null)
            {
                checkpoint.ActivateCheckpoint();
            }
        }

        if (other.CompareTag("Hazard"))
        {
            AlienHazard alien = other.GetComponentInParent<AlienHazard>();
            if (alien != null) alien.Hit(movement);
            else movement.Respawn();
        }

        if (other.CompareTag("Finish"))
        {
            if (starsCollected >= requiredStars && (puzzle == null || puzzle.IsSolved))
            {
                Debug.Log("LEVEL COMPLETE!");
                GameManager.Instance?.CompleteLevel();
            }
        }
    }
    // Updates the visible star counter
    void UpdateStarCounter()
    {
        GameManager.Instance?.SetStarsRemaining(requiredStars - starsCollected);
        if (starCounterText != null)
        {
            starCounterText.text =
                "Stars left: " + Mathf.Max(0, requiredStars - starsCollected);
        }
    }
}
