using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;
using Unity.VisualScripting;

public class StationPath : MonoBehaviour
{
    public List<Station> path = new List<Station>();
    public int stationNumber;


    public PassengerGenerator passengerGenerator;

    [SerializeField] Transform stationParent;
    [SerializeField] GameObject upgradeStation;
    Station curStation;


    public List<Transform> queueSpots; 

    public CanvasManager canvasManager;

    public MapCanvas mapCanvas;

    public GameManager gameManager;

    public List<BuildingTemplateSO> randomStartingStationPool;

    int startingLength = 3; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.Instance;
        canvasManager = gameManager.canvasManager;
        //GenerateRandomStartingPath();
        //GoToStation(0);
    }

    public void GenerateRandomStartingPath()
    {
        path.Clear();
        for (int i = 0; i < startingLength; i++)
        {
            AddStation(GetRandomStation());
        }
    }

    public BuildingTemplateSO GetRandomStation()
    {
        int options = randomStartingStationPool.Count;
        return randomStartingStationPool[UnityEngine.Random.Range(0, options)]; //add other pools later
    }


    public void ClearStation(Station station)
    {
        if (station != null)
        {
            station.RemovePassengers();
        }

        upgradeStation.SetActive(false);
    }

   
    public void GenerateUpgradeStation()
    {
        upgradeStation.SetActive(true);
    }

    public void GenerateStation(Station station)
    {
        /*
        if (curStation != null)
        {
            curStation.RemovePassengers();
        }
        */

        curStation = station;
        curStation.gameObject.SetActive(true);
        curStation.GeneratePassengers();
    }

    public Station AddStation(BuildingTemplateSO stationTemplate)
    {
        GameObject newStation = Instantiate(stationTemplate.prefab, stationParent);
        newStation.SetActive(false);
        path.Add(newStation.GetComponent<Station>());
        mapCanvas.UpdateQueueVisual(path);
        return newStation.GetComponent<Station>();
    }

    public Station GetCurStation()
    {
        return curStation;
    }
}

public class StationPoolParams
{
    float basePool = 1;
}
