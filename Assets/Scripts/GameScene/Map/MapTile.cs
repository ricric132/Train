using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class MapTile
{
    public int x;
    public int y;
    public bool inside;
    public bool track;
    public bool empty;
    public bool loopStart;

    public BuildingTemplateSO buildingSO { get; private set; }
    public GameObject builtObject { get; private set; }

    public void SetBuiltObject(BuildingTemplateSO so, GameObject built)
    {
        buildingSO = so;
        if (builtObject)
        {
            Object.Destroy(builtObject);
            Debug.Log("builtObject Overwritten");
        }
        builtObject = built;
    }

    public TerrainType terrain { get; private set; }
    public GameObject terrainObject { get; private set; }


    public void SetTerrain(TerrainType terrain, GameObject obj)
    {

        if (terrainObject)
        {
            GameObject.Destroy(terrainObject);
            Debug.Log("terrainObject Overwritten");

        }
        this.terrain = terrain;
        terrainObject = obj;
    }



    private GameObject trackTile;
    public GameObject TrackTile
    {
        get
        {
            return trackTile;
        }
        set
        {
            if (trackTile)
            {
                Object.Destroy(trackTile);
                Debug.Log("trackObject Overwritten");
            }
            track = true;
            trackTile = value;
        }
    }

    public List<Portal> portals { get; private set; }

    public void AddPortal(Portal portal)
    {
        portals.Add(portal);
    }

    public void RemovePortal(Portal portal)
    {
        portals.Remove(portal);
    }

    public MapTile(int _x, int _y)
    {
        x = _x;
        y = _y;
        inside = false;
        track = false;
        loopStart = false;
    }


    public Station GetStation()
    {
        if (builtObject && builtObject.tag == "Station")
        {
           // Debug.Log(go);
            return builtObject.GetComponent<StationTile>().station;
        }

        return null;
    }

    public string GetTag()
    {
        if (builtObject)
        {
            return builtObject.tag;
        }

        return null;
    }
}


