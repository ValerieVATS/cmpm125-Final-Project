
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ConstellationStarButton : MonoBehaviour
{
    public SpaceConstellationPuzzle puzzle;
    public int starIndex;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(
            () => puzzle.SelectStar(starIndex)
        );
    }
}
