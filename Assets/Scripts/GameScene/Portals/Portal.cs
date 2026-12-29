using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Portal : MonoBehaviour
{
    public PortalLink link;
    private int x;
    private int y;
    public bool active;
    public MapTile occupyingTile;

    public void MovePortalToTile(int x, int y)
    {
        MovePortalToTile(GameManager.Instance.mapGrid.grid[x, y]); 
    }


    public void MovePortalToTile(MapTile tile)
    {
        occupyingTile.RemovePortal(this);
        SetPos(tile.x, tile.y);
        occupyingTile = tile;
        tile.AddPortal(this);
    }

    public void SetPos(int x, int y)
    {
        this.x = x;
        this.y = y;
    }


    public Vector2Int GetPos()
    {
        return new Vector2Int(x, y);
    }
}
