using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour {

    public TestMapGenerator testMapGenerator;

    public static bool[,] mapSolids;
    public static Vector2Int mapSize;
    public static float mapScale;
    public static Vector2 mapOrigin;

    // ===== Calculation Refrences =====

    private static int uncheckedFCost = 10000;
    private static Vector2[,] mapFCost;
    private static List<Vector2Int> discoveredCells;

    public void UpdateMapBasicInfo() //Call this to obtain current Map Data. Even at start of scene.
    {
        mapSolids = testMapGenerator.map.solid;
        mapSize = new Vector2Int(testMapGenerator.map.width, testMapGenerator.map.height);
        mapScale = testMapGenerator.map.scale;
        mapOrigin = testMapGenerator.map.origin;
    }

    private static void RefreshFMap() //Yada yada i know this way produces alot of garbage, but quick and easy is the way to go for a game jam yo
    {
        mapFCost = new Vector2[mapSize.x, mapSize.y];
        for (int y = 0; y < mapSize.y; y++)
        {
            for (int x = 0; x < mapSize.x; x++)
            {
                mapFCost[x, y] = new Vector2(10000, 0);
            }
        }
        discoveredCells = new List<Vector2Int>();
    } 

	public static List<Vector2Int> GetAStarPath(Vector2Int _from, Vector2Int _to) {

        mapFCost = new Vector2[mapSize.x, mapSize.y];
        for (int y = 0; y < mapSize.y; y++)
        {
            for (int x = 0; x < mapSize.x; x++)
            {
                mapFCost[x, y] = new Vector2(uncheckedFCost, 0);
            }
        }
        discoveredCells = new List<Vector2Int>();
        //if(mapScale <= 0) //Debug.Log("Please Set TileSize. If you can see this and unity didnt crash tho"); 
        //RefreshFMap();
        ////Debug.Log(mapFCost.GetLength(0) + " || " + _from);

        mapFCost[_from.x, _from.y] = new Vector2((_to - _from).magnitude * mapScale, 0);
        discoveredCells.Add(_from);

        float _lowestCost = uncheckedFCost;
        bool _toFound = false;

        while (!_toFound)
        {
            _lowestCost = GetDiscoveredCellsLowestFCost();
            for (int i = 0; i < discoveredCells.Count; i++)
            {
                if (discoveredCells[i] == _to)
                {
                    _toFound = true;
                    break;
                }
                if (mapFCost[discoveredCells[i].x, discoveredCells[i].y].x == _lowestCost)
                {
                    ////Debug.Log(discoveredCells[i]);
                    DiscoverAdjacentCells(new Vector2Int(discoveredCells[i].x, discoveredCells[i].y), _to);
                    discoveredCells.RemoveAt(i);
                    break;
                }
            }
        }
        //build back the path.

        List<Vector2Int> _path = new List<Vector2Int>();
        Vector2Int _checkCell = _to;
        while (_checkCell != _from)
        {
            _path.Add(_checkCell);
            switch ((int)mapFCost[_checkCell.x, _checkCell.y].y)
            {
                case 1:
                    _checkCell += Vector2Int.up;
                    break;
                case 2:
                    _checkCell += Vector2Int.right;
                    break;
                case 3:
                    _checkCell += Vector2Int.down;
                    break;
                case 4:
                    _checkCell += Vector2Int.left;
                    break;
                default:
                    //Debug.Log("Error");
                    break;
            }
        }
        _path.Reverse();
        return _path;
    }

    private static float GetDiscoveredCellsLowestFCost()
    {
        float lowestCost = uncheckedFCost;
        for (int i = 0; i < discoveredCells.Count; i++)
        {
            if (lowestCost > mapFCost[discoveredCells[i].x, discoveredCells[i].y].x) lowestCost = mapFCost[discoveredCells[i].x, discoveredCells[i].y].x;
        }
        return lowestCost;
    }

    private static void DiscoverAdjacentCells(Vector2Int _coord, Vector2Int _targetCoord)
    {
        float _thisCellFCost = mapFCost[_coord.x, _coord.y].x;
        DiscoverCell(_coord.x, _coord.y + 1, _thisCellFCost + 1, 3, _targetCoord);
        DiscoverCell(_coord.x + 1, _coord.y, _thisCellFCost + 1, 4, _targetCoord);
        DiscoverCell(_coord.x, _coord.y - 1, _thisCellFCost + 1, 1, _targetCoord);
        DiscoverCell(_coord.x - 1, _coord.y, _thisCellFCost + 1, 2, _targetCoord);
    }

    private static void DiscoverCell(int _x, int _y, float _travelCost, int _fromDir, Vector2Int _targetCoord)
    {
        if (_x < 0 || _y < 0 || _x >= mapSize.x || _y >= mapSize.y || mapSolids[_x, _y] == true) return;
        Vector2Int _coord = new Vector2Int(_x, _y);
        float _fCost = _travelCost + (_targetCoord - _coord).magnitude;

        ////Debug.Log(_x + " , " + _y + " || " + cellFCost.GetLength(0) + " , " + cellFCost.GetLength(1));
        if (mapFCost[_x, _y].x > _fCost)
        {
            mapFCost[_x, _y] = new Vector2(_fCost, _fromDir);
            discoveredCells.Add(_coord);
        }
    }
}
