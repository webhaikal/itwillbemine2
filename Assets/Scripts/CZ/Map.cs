using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map {

    public int width;
    public int height;

    // edges always solid
    public bool[,] solid;
    public bool[,][] adjacents;
    public int[,] neighbourCount;

    public int[,] type; // 0 - normal, 1 - horizontal glass, 2 - vertical glass, 3 - horizontal door, 4 - vertical door

    readonly Vector2Int[] cardinals = {new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(-1,0), new Vector2Int(0,-1) };
    readonly Vector2Int[] diagonals = { new Vector2Int(1,1),new Vector2Int(-1,1),new Vector2Int(-1,-1),new Vector2Int(1,-1) };

    public float scale;
    public Vector2 origin;

    public Map (int _width, int _height, float _scale, Vector2 _origin) {
		
        width = _width;
        height = _height;

        solid = new bool[width,height];

        neighbourCount = new int[width,height];
        adjacents = new bool[width,height][];

        scale = _scale;
        origin = _origin;

        type = new int[width,height];


    }

    public bool CheckSolid (int x, int y) {

        if (x >= 0 && x < width && y >= 0 && y < height) {
            return solid[x,y];
        }

        return true;
    }

    public Vector2Int GetRandomNonSolidCell()
    {
        int _x = Random.Range(1, width);
        int _y = Random.Range(1, height);

        while (CheckSolid(_x, _y))
        {
            _x = Random.Range(1, width);
            _y = Random.Range(1, height);
        }
        return new Vector2Int(_x, _y);
    }

    public void UpdateAdjacence () {

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {

                adjacents[x,y] = new bool[8];
                UpdateAdjacence(x,y);

            }
        }

    }

    public void PlaceOtherWallTypes (int[,] array) {

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {

                if (!solid[x,y] && array[x,y] <= 1) continue;

                int state = 0;

                if (!adjacents[x,y][2] && !adjacents[x,y][6] && adjacents[x,y][0] && adjacents[x,y][4]) {
                    state = 1;
                } else if (!adjacents[x,y][0] && !adjacents[x,y][4] && adjacents[x,y][2] && adjacents[x,y][6]) {
                    state = 2;
                }

                if (state <= 0) continue;

                switch (array[x,y]) {

                    case 2: // glass
                        type[x,y] = state > 1 ? 2 : 1;
                        break;

                }

            }
        }

    }

    public void UpdateAdjacence (int x,int y) {

        if (x < 0 || x >= width || y < 0 || y >= height) return;

        neighbourCount[x,y] = 0;

        for (int i = 0; i < 4; i++) {

            bool a = CheckSolid(x + cardinals[i].x,y + cardinals[i].y);

            adjacents[x,y][i * 2] = a;
            if (a) neighbourCount[x,y]++;

        }

        for (int i = 0; i < 4; i++) {

            bool a = CheckSolid(x + diagonals[i].x,y + diagonals[i].y);

            adjacents[x,y][1 + i * 2] = a;
            if (a) neighbourCount[x,y]++;

        }

    }

    public void PlaceColliders (Transform parent, GameObject prefab, Vector2 objectScale, int typeToPlace) {

        List<Vector2Int> stack = new List<Vector2Int>();

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {

                if (solid[x,y] && neighbourCount[x,y] < 8 && type[x,y] == typeToPlace) stack.Add(new Vector2Int(x,y));

            }
        }

        while (stack.Count > 0) {

            Vector2Int current, starting;
            current = starting = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);

            for (int i = 0; i < 4; i++) {

                int distance = 0;
                int result = stack.IndexOf(starting + cardinals[i] * (distance + 1));
                if (result < 0) continue;
                // continue;

                if (result >= 0) {

                    while (result >= 0) {

                        distance++;
                        stack.RemoveAt(result);
                        result = stack.IndexOf(starting + cardinals[i] * (distance + 1));


                    }

                    current = starting + cardinals[i] * distance;

                    break;

                }

            }

            Transform t = Object.Instantiate(prefab).transform;
            t.position = new Vector3(origin.x + (starting.x + current.x) * scale / 2f,origin.y + (starting.y + current.y) * scale / 2f);
            t.localScale = new Vector3((Mathf.Abs(starting.x - current.x) + 1) * scale * objectScale.x,
                                       (Mathf.Abs(starting.y - current.y) + 1) * scale * objectScale.y,1);

            t.SetParent(parent);

        }

    }

}
