using UnityEngine;

[CreateAssetMenu(fileName = "ScreenTileVisualSO", menuName = "ScriptableObjects/ScreenTiles/ScreenTileVisualSO")]
public class ScreenTileVisualSO : ScriptableObject
{
    public BuildingTemplateSO building;
    public TerrainType terrain;
    

    public GameObject prefab;
}
