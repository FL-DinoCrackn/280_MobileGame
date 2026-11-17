using UnityEngine;

/*
 * Feng Lee
 * 11/12/26
 * Create code for Mobile Game project
*/

public enum TileType { empty, wall, egg, }
public class Tile : MonoBehaviour
{
    public TileType tileType;

    [SerializeField] private Color emptyColor;
    [SerializeField] private Color wallColor;
    [SerializeField] private Color eggColor;

    private SpriteRenderer renderer;

    // Before ANYTHING else, store the ref to the Sprite Renderer
    private void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
        SetTileType(TileType.empty);
    }

    public void SetTileType(TileType type)
    {
        switch (type)
        {
            case TileType.empty:
                tileType = TileType.empty;
                renderer.color = emptyColor;
                break;
            case TileType.wall:
                tileType = TileType.wall;
                renderer.color = wallColor;
                break;
            case TileType.egg:
                tileType = TileType.egg;
                renderer.color = eggColor;
                break;
            default:
                print("Invalid tile type set");
                break;
        }
    }
}
