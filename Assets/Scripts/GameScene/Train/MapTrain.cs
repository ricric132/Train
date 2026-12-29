using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class MapTrain : MonoBehaviour
{
    MapGrid map;
    int curTile;
    int nextTile = 1;
    float moveProgress = 0;
    BGScroller bgScroller;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        map = GameManager.Instance.mapGrid;
        bgScroller = GameManager.Instance.bgScroller;
        curTile = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Move(float moveAmount, bool forwards)
    {
        int dir = 1;
        if (!forwards)
        {
            dir = -1;
        }

        moveProgress += Time.deltaTime * moveAmount;

        if (moveProgress >= 1)
        {
            curTile = nextTile;
            nextTile = (nextTile + dir) % map.trainTrack.Count;

            if (map.grid[map.trainTrack[nextTile].x, map.trainTrack[nextTile].y].GetStation())
            {
                GameManager.Instance.PrepareStation(map.grid[map.trainTrack[nextTile].x, map.trainTrack[nextTile].y].GetStation());
            }
            moveProgress = 0;
        }

        Vector2 curPos = map.GridCoordToWorldPos(CurCoords().x, CurCoords().y, centred: true);
        Vector2 nextPos = map.GridCoordToWorldPos(NextCoords().x, NextCoords().y, centred: true);
        transform.position = Vector2.Lerp(curPos, nextPos, Mathf.Clamp(moveProgress, 0, 1));

        bgScroller.UpdateBGScroller(curTile, moveProgress, forwards);
    }

    public void PlaceTrain(int trackNum, bool forwards)
    {
        curTile = trackNum;
        if (forwards)
        {
            nextTile = (curTile + 1) % map.trainTrack.Count;
        }
        else
        {
            nextTile = (curTile - 1) % map.trainTrack.Count;
            if(nextTile < 0)
            {
                Debug.Log("going to negative track number, something gone wrong");
                nextTile = map.trainTrack.Count - 1;
            }
        }
    }

    public void ResetDir(bool forwards)
    {
        if (forwards)
        {
            nextTile = (curTile + 1) % map.trainTrack.Count;
        }
        else
        {
            nextTile = (curTile - 1) % map.trainTrack.Count;
        }
    }

    public Station CheckStation()
    {  
        return map.grid[CurCoords().x, CurCoords().y].GetStation();
    }

    public bool CheckLooped()
    {
        return map.grid[CurCoords().x, CurCoords().y].loopStart;
    }

    Vector2Int CurCoords()
    {
        return map.trainTrack[curTile];
    }
    Vector2Int NextCoords()
    {
        return map.trainTrack[nextTile];
    }

}
