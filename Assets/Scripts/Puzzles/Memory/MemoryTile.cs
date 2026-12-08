using UnityEngine;
using TMPro;

public class MemoryTile : MonoBehaviour
{
    public int pairId { get; private set; }
    public bool isMatched { get; private set; }
    public bool isRevealed { get; private set; }

    [Header("Card sign")]
    public TextMeshPro label3D;

    private MemoryPuzzle ownerPuzzle;
    private Color pairColor;
    private Color hiddenColor;
    private string symbolText;

    public void Initialize(MemoryPuzzle puzzle, int id, Color revealColor, Color coverColor, string symbol = "")
    {
        ownerPuzzle = puzzle;
        pairId = id;
        pairColor = revealColor;
        hiddenColor = coverColor;
        symbolText = symbol;
        isMatched = false;
        isRevealed = false;

        if (label3D == null)
            label3D = GetComponentInChildren<TextMeshPro>();

        ApplyVisualState();
    }

    public void SetRevealed(bool revealed)
    {
        if (isMatched)
            return;

        isRevealed = revealed;
        ApplyVisualState();
    }

    public void SetMatched()
    {
        isMatched = true;
        isRevealed = true;
        ApplyVisualState();
    }

    private void ApplyVisualState()
    {
        Color targetColor = (isRevealed || isMatched) ? pairColor : hiddenColor;

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            rend.GetPropertyBlock(mpb);
            mpb.SetColor("_BaseColor", targetColor);
            mpb.SetColor("_Color", targetColor);
            rend.SetPropertyBlock(mpb);
        }

        if (label3D != null)
        {
            if (isRevealed || isMatched)
                label3D.text = !string.IsNullOrEmpty(symbolText) ? symbolText : (pairId + 1).ToString();
            else
                label3D.text = "?";
        }
    }

    public void OnTileClicked()
    {
        if (ownerPuzzle != null)
            ownerPuzzle.OnTileSelected(this);
    }
}