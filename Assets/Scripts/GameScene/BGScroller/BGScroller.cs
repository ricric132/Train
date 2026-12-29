using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BGScroller : MonoBehaviour
{
    float curOffset = 0;

    [SerializeField] float tileSpacing;

    [SerializeField] List<ScreenTile> fgScreensTiles;
    [SerializeField] List<ScreenTile> mgScreensTiles;
    [SerializeField] List<ScreenTile> bgScreensTiles;
    Dictionary<Vector2Int, ScreenTile> coordToScreenTile; // not implemented yet do later consider linking same tiles tgth, would then need to find way to keep them both consistent

    [SerializeField] Transform fgParent;
    
    [SerializeField] Transform mgParent;
    float mgScale = 0.7f;
    [SerializeField] Transform bgParent;
    float bgScale = 0.5f;


    [SerializeField] GameObject screenTilePrefab;
    [SerializeField] GameObject fgScreenTilePrefab;

     public Transform stationsParent;

    [SerializeField] List<ScreenTileVisualSO> screenTileSOs; 
    [SerializeField] List<ScreenTileVisualSO> fgscreenTileSOs;

    [SerializeField] Transform upgradeStationTileStart;
    [SerializeField] Transform upgradeStationTileEnd;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void GenerateScreenTiles(List<Vector2Int> tracks, bool forwards) // should probably overshoot the ends of the tracks
    {
        ClearAllScreenTiles();

        for (int i = 0; i < tracks.Count; i++)
        {
            Vector2Int trackDir;
            if (forwards) { 
                if (i != 0)
                {
                    trackDir = tracks[i] - tracks[i - 1];
                }
                else
                {
                    trackDir = new Vector2Int(1, 0);
                }
            }
            else
            {
                if (i != tracks.Count - 1)
                {
                    trackDir = tracks[i] - tracks[i + 1];
                }
                else
                {
                    trackDir = new Vector2Int(-1, 0);
                }
            }

            Vector2Int windowDir = new Vector2Int(trackDir.y, trackDir.x);

            for (int j = 0; j < 3; j++)
            {

                ScreenTile curScreenTile = CreateScreenTile(j == 0);
                Vector2Int curCoords = new Vector2Int(tracks[i].x + windowDir.x * j, tracks[i].y + windowDir.y * j);
                if (GameManager.Instance.mapGrid.InBounds(curCoords.x, curCoords.y))
                {
                    curScreenTile.RenderTile(curCoords, windowDir);
                }
                else
                {
                    //render some default or just copy the last rendered terrain
                }

                if (j == 0)
                {
                    curScreenTile.transform.SetParent(fgParent);
                    fgScreensTiles.Add(curScreenTile);
                }
                if (j == 1)
                {
                    curScreenTile.transform.SetParent(mgParent);
                    mgScreensTiles.Add(curScreenTile);
                }
                if (j == 2)
                {
                    curScreenTile.transform.SetParent(bgParent);
                    bgScreensTiles.Add(curScreenTile);
                }

                curScreenTile.transform.localScale = Vector3.one;
                Utils.SetLayerRecursively(curScreenTile.gameObject, curScreenTile.transform.parent.gameObject.layer);
            }
        }

        OrganiseScreenTiles();
    }

    public ScreenTile CreateScreenTile(bool fg = false)
    {
        ScreenTile curScreenTile;
        if (fg)
        {
           curScreenTile = Instantiate(fgScreenTilePrefab).GetComponent<ScreenTile>();
        }
        else
        {
            curScreenTile = Instantiate(screenTilePrefab).GetComponent<ScreenTile>();
        }
        
        curScreenTile.bgScroller = this;

        return curScreenTile;
    }

    public void OrganiseScreenTiles()
    {
        for (int i = 0; i < fgScreensTiles.Count; i++) {
            fgScreensTiles[i].transform.localPosition = new Vector3(tileSpacing * i, 0, 0);
            mgScreensTiles[i].transform.localPosition = new Vector3(tileSpacing * i, 0, 0);
            bgScreensTiles[i].transform.localPosition = new Vector3(tileSpacing * i, 0, 0);
        }
    }

    public void ClearAllScreenTiles()
    {
        ClearScreenTiles(fgScreensTiles);
        ClearScreenTiles(mgScreensTiles);
        ClearScreenTiles(bgScreensTiles);
    }

    public void ClearScreenTiles(List<ScreenTile> l)
    {
        for (int i = 0; i < l.Count; i++)
        {
            l[i].CleanUp();
            Destroy(l[i].gameObject);
        }

        l.Clear();
    }

    public void UpdateBGScroller(int tileNum, float progress, bool forwards)
    {
        //float fullLength = screensTiles.Count * tileSpacing;

        float processedProcess = progress;
        int processedTileNum = tileNum;

        if (!forwards)
        {
            processedProcess = progress;
            processedTileNum = GameManager.Instance.mapGrid.trainTrack.Count - tileNum - 1;
        }

        fgParent.localPosition = new Vector3(-(processedTileNum + processedProcess) * tileSpacing, 0, 0);
        mgParent.localPosition = new Vector3(-(processedTileNum + processedProcess) * tileSpacing * mgScale, -3, 0);
        bgParent.localPosition = new Vector3(-(processedTileNum + processedProcess) * tileSpacing * bgScale, -1, 0);

        //Debug.Log(tileNum +" "+ progress);
    }

    public ScreenTileVisualSO GetVisualSO(TerrainType terrain, BuildingTemplateSO building, bool fg)
    {
        if (fg)
        {
            foreach(ScreenTileVisualSO tile in fgscreenTileSOs)
            {
                if (tile.terrain == terrain && tile.building == building)
                {
                    return tile;
                }
            }
        }
        else
        {
            foreach (ScreenTileVisualSO tile in screenTileSOs)
            {
                if (tile.terrain == terrain && tile.building == building)
                {
                    return tile;
                }
            }
        }

        return null;
    }
}
