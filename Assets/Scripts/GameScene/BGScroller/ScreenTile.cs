using System.Collections.Generic;
using UnityEngine;

public class ScreenTile : MonoBehaviour
{
    public BGScroller bgScroller;

    [SerializeField] protected Transform visualParent;

    [SerializeField] protected Sprite defaultTrack;


    protected Vector2Int curCoord;

    public virtual void RenderTile(Vector2Int coords, Vector2Int backDir)
    {
        if (coords == curCoord)
        {
            return;
        }
        MapTile curTile = GameManager.Instance.mapGrid.grid[coords.x, coords.y];

        ScreenTileVisualSO so = bgScroller.GetVisualSO(curTile.terrain, curTile.buildingSO, false);
        if (so)
        {
            GameObject obj = Instantiate(so.prefab, visualParent);
            obj.transform.localPosition = Vector3.zero;
        }
    }

    public virtual void CleanUp()
    {

    }

}
