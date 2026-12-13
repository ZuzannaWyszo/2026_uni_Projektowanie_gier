using UnityEngine;

public class SlidingPuzzle : BasePuzzle
{
    public bool spawnInMainRoomOnStart = false;
    public Transform mainRoomSpawnPoint;

    [Header("Size")]
    public int width = 3;
    public int height = 3;
    public float boardWidth = 0.9f;
    public float localZ = -0.52f;
    public float tileScaleMultiplier = 0.88f;
    public bool invertX = true;
    public GameObject tilePrefab;
    public int scrambleMoves = 14;

    public Color normalTileColor = new Color(0.28f, 0.32f, 0.38f, 1f);
    public Color correctSpotColor = new Color(0.22f, 0.58f, 0.36f, 1f);

    private SlidingTile[,] grid;
    private Vector2Int emptyPos;
    private float localTileSize;
    private float startX;
    private float startY;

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
        scrambleMoves = 150;
            break;

        case GameDifficulty.Normal:
  width = 6;
        height = 6;
        scrambleMoves = 150;
            break;

        case GameDifficulty.Hard:
  width = 6;
        height = 6;
        scrambleMoves = 150;
            break;
    }
   
}
    public void GeneratePuzzle()
    {
        ApplyDifficultySettings();
        if (grid != null)
        {
            for (int x = 0; x < grid.GetLength(0); x++)
            {
                for (int y = 0; y < grid.GetLength(1); y++)
                {
                    if (grid[x, y] != null)
                        Destroy(grid[x, y].gameObject);
                }
            }
        }

        isSolved = false;
        grid = new SlidingTile[width, height];

        float maxDim = Mathf.Max(1, Mathf.Max(width, height));
        localTileSize = boardWidth / maxDim;
        startX = -((width - 1) * localTileSize) / 2f;
        startY = ((height - 1) * localTileSize) / 2f;

        int totalSlots = width * height;
        int tileIndex = 0;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (tileIndex >= totalSlots - 1)
                {
                    emptyPos = new Vector2Int(x, y);
                    grid[x, y] = null;
                    continue;
                }

                GameObject tileObj = tilePrefab != null
                    ? Instantiate(tilePrefab, transform)
                    : GameObject.CreatePrimitive(PrimitiveType.Cube);

                if (tilePrefab == null)
                    tileObj.transform.SetParent(transform, false);

                tileObj.name = $"SlideTile_{tileIndex + 1}";
                tileObj.transform.localRotation = Quaternion.identity;
                tileObj.transform.localScale = new Vector3(
                    localTileSize * tileScaleMultiplier,
                    localTileSize * tileScaleMultiplier,
                    0.05f
                );

                SlidingTile tile = tileObj.GetComponent<SlidingTile>();
                if (tile == null)
                    tile = tileObj.AddComponent<SlidingTile>();

                tile.Initialize(this, tileIndex, x, y, GetSlotLocalPosition(x, y), instant: true);
                grid[x, y] = tile;
                tileIndex++;
            }
        }

        ScrambleBoard();
        RefreshTileVisuals();
    }

    private Vector3 GetSlotLocalPosition(int x, int y)
    {
        float xPos = startX + (x * localTileSize);
        if (invertX)
            xPos = -xPos;

        return new Vector3(
            xPos,
            startY - (y * localTileSize),
            localZ
        );
    }

    private void ScrambleBoard()
    {
        int moves = Mathf.Max(1, scrambleMoves);
        Vector2Int lastEmpty = new Vector2Int(-1, -1);

        Vector2Int[] dirs =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        for (int i = 0; i < moves; i++)
        {
            System.Collections.Generic.List<Vector2Int> candidates = new System.Collections.Generic.List<Vector2Int>();
            foreach (Vector2Int d in dirs)
            {
                Vector2Int candidate = emptyPos + d;
                if (candidate.x >= 0 && candidate.x < width &&
                    candidate.y >= 0 && candidate.y < height &&
                    candidate != lastEmpty)
                {
                    candidates.Add(candidate);
                }
            }

            if (candidates.Count == 0)
                continue;

            Vector2Int chosenTilePos = candidates[Random.Range(0, candidates.Count)];
            SlidingTile tileToMove = grid[chosenTilePos.x, chosenTilePos.y];

            lastEmpty = emptyPos;
            MoveTileToEmpty(tileToMove, instant: true);
        }

        if (IsBoardSolved())
        {
            foreach (Vector2Int d in dirs)
            {
                Vector2Int c = emptyPos + d;
                if (c.x >= 0 && c.x < width && c.y >= 0 && c.y < height && grid[c.x, c.y] != null)
                {
                    MoveTileToEmpty(grid[c.x, c.y], instant: true);
                    break;
                }
            }
        }
    }

    public void TrySlideTile(SlidingTile tile)
    {
        if (isSolved || tile == null || grid == null)
            return;

        int dx = Mathf.Abs(tile.gridX - emptyPos.x);
        int dy = Mathf.Abs(tile.gridY - emptyPos.y);

        if ((dx == 1 && dy == 0) || (dx == 0 && dy == 1))
        {
            MoveTileToEmpty(tile, instant: false);
            RefreshTileVisuals();
            CheckWinCondition();
        }
    }

    private void MoveTileToEmpty(SlidingTile tile, bool instant)
    {
        Vector2Int oldPos = new Vector2Int(tile.gridX, tile.gridY);

        grid[emptyPos.x, emptyPos.y] = tile;
        grid[oldPos.x, oldPos.y] = null;

        tile.SetGridPosition(emptyPos.x, emptyPos.y, GetSlotLocalPosition(emptyPos.x, emptyPos.y), instant);
        emptyPos = oldPos;
    }

    private void RefreshTileVisuals()
    {
        if (grid == null)
            return;

        MaterialPropertyBlock mpb = new MaterialPropertyBlock();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                SlidingTile tile = grid[x, y];
                if (tile == null)
                    continue;

                int expectedIndex = y * width + x;
                bool isInRightPlace = (tile.targetIndex == expectedIndex);

                Renderer rend = tile.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    rend.GetPropertyBlock(mpb);
                    Color c = isInRightPlace ? correctSpotColor : normalTileColor;
                    mpb.SetColor("_BaseColor", c);
                    mpb.SetColor("_Color", c);
                    rend.SetPropertyBlock(mpb);
                }
            }
        }
    }

    public bool IsBoardSolved()
    {
        if (grid == null)
            return false;

        int totalSlots = width * height;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int slotIndex = y * width + x;
                SlidingTile tile = grid[x, y];

                if (slotIndex == totalSlots - 1)
                {
                    if (tile != null)
                        return false;
                }
                else
                {
                    if (tile == null || tile.targetIndex != slotIndex)
                        return false;
                }
            }
        }

        return true;
    }

    public void CheckWinCondition()
    {
        
        if (!isSolved && IsBoardSolved())
        {
            Debug.Log("win");
            OnPuzzleSolved();
        }
    }
}