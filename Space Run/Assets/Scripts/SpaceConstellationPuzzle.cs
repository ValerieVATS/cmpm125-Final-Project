
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpaceConstellationPuzzle : MonoBehaviour
{
    [Header("Puzzle UI")]
    public GameObject puzzlePanel;
    public RectTransform linesLayer;
    public TMP_Text statusText;
    public RectTransform[] starNodes;

    [Header("Level")]
    public PlayerMovement playerMovement;
    public GameObject exitGate;

    private int nextStar = 0;
    private bool solved = false;

    public bool IsSolved => solved;

    void Awake()
    {
        // The scene's star buttons currently have no Inspector click actions.
        // Connect them to their displayed order in both level scenes at runtime.
        for (int i = 0; i < starNodes.Length; i++)
        {
            int starIndex = i;
            Button button = starNodes[i].GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(() => SelectStar(starIndex));
        }
    }

    public void OpenPuzzle()
    {
        if (solved) return;

        nextStar = 0;
        ClearLines();

        puzzlePanel.SetActive(true);
        playerMovement.enabled = false;

        statusText.text = "Select star 1 to begin";

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void SelectStar(int index)
    {
        if (solved || !puzzlePanel.activeSelf)
            return;

        if (index != nextStar)
        {
            statusText.text =
                "Wrong star! Select star " + (nextStar + 1);
            return;
        }

        // Connect to the previously selected star
        if (nextStar > 0)
        {
            DrawLine(
                starNodes[nextStar - 1],
                starNodes[nextStar]
            );
        }

        nextStar++;

        if (nextStar >= starNodes.Length)
        {
            CompletePuzzle();
        }
        else
        {
            statusText.text =
                "Select star " + (nextStar + 1);
        }
    }

    void DrawLine(RectTransform start, RectTransform end)
    {
        Vector2 a =
            linesLayer.InverseTransformPoint(start.position);

        Vector2 b =
            linesLayer.InverseTransformPoint(end.position);

        GameObject newLine = new GameObject(
            "ConnectionLine",
            typeof(RectTransform),
            typeof(Image)
        );

        newLine.transform.SetParent(linesLayer, false);

        RectTransform rect =
            newLine.GetComponent<RectTransform>();

        Image image = newLine.GetComponent<Image>();
        image.color = Color.yellow;
        image.raycastTarget = false;

        Vector2 direction = b - a;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = (a + b) / 2f;
        rect.sizeDelta =
            new Vector2(direction.magnitude, 8f);

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        rect.localRotation =
            Quaternion.Euler(0, 0, angle);
    }

    void ClearLines()
    {
        for (int i = linesLayer.childCount - 1; i >= 0; i--)
        {
            Destroy(linesLayer.GetChild(i).gameObject);
        }
    }

    void CompletePuzzle()
    {
        solved = true;
        statusText.text = "Constellation complete!";

        Debug.Log("Constellation solved!");

        puzzlePanel.SetActive(false);
        playerMovement.enabled = true;

        if (exitGate != null)
        {
            exitGate.SetActive(true);
        }
    }

    public void ResetPuzzle()
    {
        if (solved) return;

        nextStar = 0;
        ClearLines();

        if (statusText != null)
        {
            statusText.text = "Select star 1 to begin";
        }
    }
}
