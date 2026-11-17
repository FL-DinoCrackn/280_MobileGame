using UnityEngine;

/*
 * Feng Lee
 * 11/12/26
 * Create code for Mobile Game project
*/

public class BoardManager : MonoBehaviour
{
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private Vector2 startingCorner;
    [SerializeField] private int boardWidth = 35;
    [SerializeField] private int boardHeight = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid();
    }

    /// <summary>
    /// Generates a grid of tiles or a boarder boundary
    /// </summary>
    private void GenerateGrid()
    {
        // This 'spawnPos' stores the x,y location of where to spawn the next tile
        Vector2 spawnPos = startingCorner;

        // This for statement will generate a full grid of tiles, shifting to the right for each column
        for (int x = 0; x < boardWidth; x++)
        {
            // Reset the y value of 'spawnPos' back to the top for each column spawned
            spawnPos.y = startingCorner.y;

            // Generates a full column of tiles
            for (int y = 0; y < boardHeight; y++)
            {
                // This will spawn a tile
                GameObject tile = Instantiate(tilePrefab, transform);
                tile.transform.position = spawnPos;

                if (y == 0 || x == 0 || y == boardHeight - 1 || x == boardWidth - 1)
                {
                    tile.GetComponent<Tile>().SetTileType(TileType.wall);
                }

                // Shift the 'spawnPos' down 1 unit for the next spawned tile
                spawnPos.y--;
            }

            // Shift the 'spawnPos' right 1 unit for the next spawned column
            spawnPos.x++;
        }
        


    }
}
