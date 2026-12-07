using UnityEngine;

public class LightsOutTile : MonoBehaviour
{
    public int x { get; private set; }
    public int y { get; private set; }
    public bool isOn { get; private set; }

    public Renderer targetRenderer;
    public Material onMaterial;
    public Material offMaterial;
    public Color onColor = new Color(1f, 0.85f, 0.25f, 1f);
    public Color offColor = new Color(0.18f, 0.2f, 0.25f, 1f);

    private LightsOutPuzzle ownerPuzzle;
    private MaterialPropertyBlock mpb;

    public void Initialize(LightsOutPuzzle puzzle, int gridX, int gridY, bool initialState)
    {
        ownerPuzzle = puzzle;
        x = gridX;
        y = gridY;

        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<Renderer>();

        SetState(initialState);
    }

    public void Toggle()
    {
        SetState(!isOn);
    }

    public void SetState(bool state)
    {
        isOn = state;
        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        if (targetRenderer == null)
            return;

        if (isOn && onMaterial != null)
        {
            targetRenderer.sharedMaterial = onMaterial;
        }
        else if (!isOn && offMaterial != null)
        {
            targetRenderer.sharedMaterial = offMaterial;
        }

        if (mpb == null)
            mpb = new MaterialPropertyBlock();

        targetRenderer.GetPropertyBlock(mpb);
        Color c = isOn ? onColor : offColor;
        mpb.SetColor("_BaseColor", c);
        mpb.SetColor("_Color", c);
        targetRenderer.SetPropertyBlock(mpb);
    }

    public void OnTileClicked()
    {
        if (ownerPuzzle != null)
        {
            ownerPuzzle.PressTile(x, y);
        }
    }
}