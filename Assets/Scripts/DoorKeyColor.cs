using UnityEngine;

public class DoorKeyColor : MonoBehaviour
{
    public int requiredKey = -1;
    public Renderer doorRenderer;
    public Color[] keyColors;
    public Color unlockedOrDefaultColor = Color.white;

    private MaterialPropertyBlock propBlock;

    void Awake()
    {
        if (doorRenderer == null)
            doorRenderer = GetComponentInChildren<Renderer>(true);

        propBlock = new MaterialPropertyBlock();
        ApplyColor();
    }

    void OnValidate()
    {
        if (doorRenderer == null)
            doorRenderer = GetComponentInChildren<Renderer>(true);

        if (propBlock == null)
            propBlock = new MaterialPropertyBlock();

        ApplyColor();
    }

    public void SetRequiredKey(int newKey)
    {
        requiredKey = newKey;
        ApplyColor();
    }

    public void ApplyColor()
    {
        if (doorRenderer == null) return;

        Color targetColor = unlockedOrDefaultColor;
        if (requiredKey >= 0 && keyColors != null && requiredKey < keyColors.Length)
        {
            targetColor = keyColors[requiredKey];
            targetColor.a = 1f;
        }

        doorRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor("_BaseColor", targetColor);
        propBlock.SetColor("_Color", targetColor);
        doorRenderer.SetPropertyBlock(propBlock);
    }
}