using UnityEngine;
using UnityEngine.Tilemaps;

public class PathBlockers : MonoBehaviour
{
    public Tilemap ground;
    public Tilemap paths;
    public TileBase dirtTile;

    public bool allowCattlePen = true;

    public Vector2 penMin = new Vector2(10f, -8f);
    public Vector2 penMax = new Vector2(18f, 2f);

    public int minX = -20;
    public int maxX = 24;
    public int minY = -27;
    public int maxY = 4;

    void Start()
    {
        if (ground == null || paths == null || dirtTile == null)
        {
            Debug.LogError("Assign Ground, Paths and Dirt Tile.");
            return;
        }

        for (int x = minX; x < maxX; x++)
        {
            for (int y = minY; y < maxY; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                Vector3 center = ground.GetCellCenterWorld(cell);

                TileBase tile = paths.GetTile(
                    paths.WorldToCell(center)
                );

                if (tile == dirtTile)
                    continue;

                bool insidePen =
                    center.x >= penMin.x &&
                    center.x <= penMax.x &&
                    center.y >= penMin.y &&
                    center.y <= penMax.y;

                if (allowCattlePen && insidePen)
                    continue;

                BoxCollider2D blocker =
                    gameObject.AddComponent<BoxCollider2D>();

                blocker.offset =
                    transform.InverseTransformPoint(center);

                blocker.size = Vector2.one;
            }
        }
    }
}
