using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryPuzzle : BasePuzzle
{
    public bool spawnInMainRoomOnStart = false;
    public Transform mainRoomSpawnPoint;

    [Header("Size")]
    public int width = 4;
    public int height = 3;
    public float boardWidth = 1.1f;
    public float localZ = -0.52f;
    public float tileScaleMultiplier = 0.88f;
    public bool invertX = true;

    public GameObject tilePrefab;
    public float mismatchHideDelay = 0.75f;

    public Color hiddenTileColor = new Color(0.24f, 0.28f, 0.34f, 1f);
    public Color[] pairColors = new Color[]
    {
        new Color(0.85f, 0.25f, 0.25f, 1f), 
        new Color(0.20f, 0.65f, 0.35f, 1f), 
        new Color(0.22f, 0.50f, 0.88f, 1f), 
        new Color(0.92f, 0.72f, 0.18f, 1f), 
        new Color(0.68f, 0.32f, 0.85f, 1f), 
        new Color(0.18f, 0.75f, 0.78f, 1f)  
    };

    private readonly List<MemoryTile> spawnedTiles = new List<MemoryTile>();
    private MemoryTile firstSelected;
    private MemoryTile secondSelected;
    private bool isBusy;
    private int matchedPairsCount;
    private int totalPairsCount;

    void Start()
    {
        GeneratePuzzle();
        if (spawnInMainRoomOnStart)
        {
            if (mainRoomSpawnPoint != null)
            {
                transform.position = mainRoomSpawnPoint.position;
                transform.rotation = mainRoomSpawnPoint.rotation;
            }

            GeneratePuzzle();
        }
    }
private void ApplyDifficultySettings()
{
    if (GameSessionConfig.Instance == null)
        return;
     switch (GameSessionConfig.Instance.currentDifficulty)
    {
        case GameDifficulty.Easy:
        
        width = 4;
        height = 4;
            break;

        case GameDifficulty.Normal:
            
        width = 6;
        height = 6;
            break;

        case GameDifficulty.Hard:
             
        width = 8;
        height = 8;
            break;
    }
   
}
    public void GeneratePuzzle()
    {
        ApplyDifficultySettings();
        StopAllCoroutines();
        firstSelected = null;
        secondSelected = null;
        isBusy = false;
        isSolved = false;
        matchedPairsCount = 0;

        for (int i = 0; i < spawnedTiles.Count; i++)
        {
            if (spawnedTiles[i] != null)
                Destroy(spawnedTiles[i].gameObject);
        }
        spawnedTiles.Clear();

        int totalSlots = Mathf.Max(2, width * height);
        int usableSlots = (totalSlots % 2 == 0) ? totalSlots : totalSlots - 1;
        totalPairsCount = usableSlots / 2;

        List<int> deck = new List<int>(usableSlots);
        for (int pair = 0; pair < totalPairsCount; pair++)
        {
            deck.Add(pair);
            deck.Add(pair);
        }

        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }

        float maxDim = Mathf.Max(1, Mathf.Max(width, height));
        float localTileSize = boardWidth / maxDim;
        float startX = -((width - 1) * localTileSize) / 2f;
        float startY = ((height - 1) * localTileSize) / 2f;

        int slotCounter = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (slotCounter >= usableSlots)
                    continue;

                GameObject tileObj = tilePrefab != null
                    ? Instantiate(tilePrefab, transform)
                    : GameObject.CreatePrimitive(PrimitiveType.Cube);

                if (tilePrefab == null)
                    tileObj.transform.SetParent(transform, false);

                float xPos = startX + (x * localTileSize);
                if (invertX)
                    xPos = -xPos;

                tileObj.name = $"MemoryTile_{x}_{y}";
                tileObj.transform.localPosition = new Vector3(
                    xPos,
                    startY - (y * localTileSize),
                    localZ
                );
                tileObj.transform.localRotation = Quaternion.identity;
                tileObj.transform.localScale = new Vector3(
                    localTileSize * tileScaleMultiplier,
                    localTileSize * tileScaleMultiplier,
                    0.05f
                );

                MemoryTile tile = tileObj.GetComponent<MemoryTile>();
                if (tile == null)
                    tile = tileObj.AddComponent<MemoryTile>();

                int id = deck[slotCounter];
                Color color = (pairColors != null && pairColors.Length > 0)
                    ? pairColors[id % pairColors.Length]
                    : Color.HSVToRGB((id * 0.17f) % 1f, 0.7f, 0.9f);

                tile.Initialize(this, id, color, hiddenTileColor, (id + 1).ToString());
                spawnedTiles.Add(tile);
                slotCounter++;
            }
        }
    }

    public void OnTileSelected(MemoryTile tile)
    {
        if (isSolved || isBusy || tile == null || tile.isMatched || tile.isRevealed)
            return;

        tile.SetRevealed(true);

        if (firstSelected == null)
        {
            firstSelected = tile;
            return;
        }

        secondSelected = tile;

        if (firstSelected.pairId == secondSelected.pairId)
        {
            firstSelected.SetMatched();
            secondSelected.SetMatched();
            firstSelected = null;
            secondSelected = null;
            matchedPairsCount++;

            if (matchedPairsCount >= totalPairsCount)
            {
                OnPuzzleSolved();
            }
        }
        else
        {
            StartCoroutine(HideMismatchedPair());
        }
    }

    private IEnumerator HideMismatchedPair()
    {
        isBusy = true;
        yield return new WaitForSeconds(mismatchHideDelay);

        if (firstSelected != null)
            firstSelected.SetRevealed(false);

        if (secondSelected != null)
            secondSelected.SetRevealed(false);

        firstSelected = null;
        secondSelected = null;
        isBusy = false;
    }
    
}