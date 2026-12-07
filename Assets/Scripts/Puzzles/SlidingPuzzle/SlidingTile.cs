using UnityEngine;
using TMPro;

public class SlidingTile : MonoBehaviour
{
    public int targetIndex { get; private set; }
    public int gridX { get; private set; }
    public int gridY { get; private set; }

    public float moveSpeed = 14f;

    public TextMeshPro label3D;

    private SlidingPuzzle ownerPuzzle;
    private Vector3 targetLocalPos;

    public void Initialize(SlidingPuzzle puzzle, int index, int x, int y, Vector3 localPos, bool instant = true)
    {
        ownerPuzzle = puzzle;
        targetIndex = index;
        SetGridPosition(x, y, localPos, instant);

        if (label3D == null)
            label3D = GetComponentInChildren<TextMeshPro>();

        if (label3D != null)
            label3D.text = (targetIndex + 1).ToString();
    }

    public void SetGridPosition(int x, int y, Vector3 localPos, bool instant = false)
    {
        gridX = x;
        gridY = y;
        targetLocalPos = localPos;

        if (instant)
            transform.localPosition = targetLocalPos;
    }

    void Update()
    {
        if (transform.localPosition != targetLocalPos)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                targetLocalPos,
                moveSpeed * Time.deltaTime
            );
        }
    }

    public void OnTileClicked()
    {
        if (ownerPuzzle != null)
            ownerPuzzle.TrySlideTile(this);
    }
}