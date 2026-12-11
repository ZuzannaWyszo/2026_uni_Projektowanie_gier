using UnityEngine;

public class LightsOutPuzzle : BasePuzzle
{
    public bool spawnInMainRoomOnStart = true;
    public Transform mainRoomSpawnPoint;

    [Header("Size")]
    public int width = 3;
    public int height = 3;
    public float boardWidth = 0.9f;
    public float localZ = -0.52f;
    public float tileScaleMultiplier = 0.9f;

    public GameObject tilePrefab;
    public int scrambleMoves = 6;

    private LightsOutTile[,] grid;

    void Start()
    {
        GeneratePuzzle();
        //instance_on_board(mainRoomSpawnPoint);
    }
    private void ApplyDifficultySettings()
{
    if (GameSessionConfig.Instance == null)
        return;
     switch (GameSessionConfig.Instance.currentDifficulty)
    {
        
        case GameDifficulty.Easy:
        width = 3;
        height = 4;
        scrambleMoves = 6;
            break;

        case GameDifficulty.Normal:
              width = 3;
        height = 4;
        scrambleMoves = 10;
            break;

        case GameDifficulty.Hard:
             width = 5;
        height = 5;
        scrambleMoves = 15;
            break;
    }
}
    public void instance_on_board(Transform pos)
    {
        transform.position = pos.position+new Vector3(0f,0f,-0.5f);
        transform.rotation = pos.rotation;
        transform.Rotate(new Vector3(0, 180, 0));
        GeneratePuzzle();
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
        grid = new LightsOutTile[width, height];

        float localTileSize = boardWidth / Mathf.Max(1, Mathf.Max(width, height));
        float startX = -((width - 1) * localTileSize) / 2f;
        float startY = ((height - 1) * localTileSize) / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject tileObj;
                if (tilePrefab != null)
                {
                    tileObj = Instantiate(tilePrefab, transform);
                }
                else
                {
                    tileObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    tileObj.transform.SetParent(transform, false);
                }

                tileObj.name = $"LightTile_{x}_{y}";
                tileObj.transform.localPosition = new Vector3(
                    startX + (x * localTileSize),
                    startY - (y * localTileSize),
                    localZ
                );
                tileObj.transform.localRotation = Quaternion.identity;
                tileObj.transform.localScale = new Vector3(
                    localTileSize * tileScaleMultiplier,
                    localTileSize * tileScaleMultiplier,
                    0.08f
                );

                LightsOutTile tile = tileObj.GetComponent<LightsOutTile>();
                if (tile == null)
                    tile = tileObj.AddComponent<LightsOutTile>();

                tile.Initialize(this, x, y, false);
                grid[x, y] = tile;
            }
        }

        ScrambleBoard();
    }

    private void ScrambleBoard()
    {
        int moves = Mathf.Max(1, scrambleMoves);
        for (int i = 0; i < moves; i++)
        {
            int rx = Random.Range(0, width);
            int ry = Random.Range(0, height);
            ApplyTogglePattern(rx, ry);
        }

        if (AreAllLightsOff())
        {
            ApplyTogglePattern(0, 0);
        }
    }

    public void PressTile(int x, int y)
    {
        if (isSolved || grid == null)
            return;

        if (x < 0 || x >= width || y < 0 || y >= height)
            return;

        ApplyTogglePattern(x, y);
        CheckWinCondition();
    }

    private void ApplyTogglePattern(int x, int y)
    {
        ToggleIfValid(x, y);
        ToggleIfValid(x + 1, y);
        ToggleIfValid(x - 1, y);
        ToggleIfValid(x, y + 1);
        ToggleIfValid(x, y - 1);
    }

    private void ToggleIfValid(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height && grid[x, y] != null)
        {
            grid[x, y].Toggle();
        }
    }

    public bool AreAllLightsOff()
    {
        if (grid == null)
            return false;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] != null && grid[x, y].isOn)
                    return false;
            }
        }

        return true;
    }

    public void CheckWinCondition()
    {
        if (!isSolved && AreAllLightsOff())
        {
            OnPuzzleSolved();
        }
    }
    

}