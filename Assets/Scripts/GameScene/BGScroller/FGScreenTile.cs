using UnityEngine;

public class FGScreenTile : ScreenTile
{
    public Station renderedStation;

    public override void RenderTile(Vector2Int coords, Vector2Int backDir)
    {
        if (coords == curCoord)
        {
            return;
        }

        MapTile curTile = GameManager.Instance.mapGrid.grid[coords.x, coords.y];

        Station curStation = curTile.GetStation();
        if (renderedStation && renderedStation != curStation)
        {
            renderedStation.gameObject.SetActive(false);
        }

        if (curStation)
        {
            curStation.transform.SetParent(transform);
            curStation.transform.localPosition = Vector3.zero;
            curStation.gameObject.SetActive(true);
            renderedStation = curStation;
        }
    }

    public override void CleanUp()
    {
        if (renderedStation)
        {
            renderedStation.transform.SetParent(bgScroller.stationsParent);
        }

        base.CleanUp();
    }
}
