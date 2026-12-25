using System.Collections.Generic;
using UnityEngine;

public class BuildOn : BuildRule
{
    //by default these conditions are OR conditions, to make an AND condition add 2 seperate BuildOn components with the different conditions 
    public List<BuildingTemplateSO> requiredBuildings;
    public List<TerrainType> requiredTerrains;

    public bool requireTrack;

    public override bool Check(MapTile[,] grid, Vector2Int coords)
    {
        for(int i = 0; i < requiredBuildings.Count; i++)
        {
            if(grid[coords.x, coords.y].buildingSO == requiredBuildings[i])
            {
                return true;
            }
        }

        for (int i = 0; i < requiredTerrains.Count; i++)
        {
            if (grid[coords.x, coords.y].terrain == requiredTerrains[i])
            {
                return true;
            }
        }

        if(requireTrack && grid[coords.x, coords.y].track)
        {
            return true;
        }

        return false;
    }
}
