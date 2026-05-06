using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMapGenerator : MonoBehaviour {

    public Map map;
    public GameObject wallPrefab;
    public GameObject glassPrefab;
    public GameObject enemyPrefab;
    public GameObject diamondsPrefab;
    new public Light2D light;

    public int width;
    public int height;

    public float scale;

    public float glassWidth;

    public Transform player;

    public Transform floorTransform;
    SpriteRenderer floorRenderer;
    public static List<Vector2Int> playerSpawns;

    public GameObject exitPrefab;

    Singleton singleton;
    LevelSet set;

    // Use this for initialization
    void Awake () {

        singleton = Singleton.instance;

        if (singleton == null) {
            Singleton.LoadScene(Scene.Menu);
            return;
        }

        set = singleton.levels[singleton.selectedLevel];
        int[,] array = set.array;

        width = array.GetLength(0);
        height = array.GetLength(1);

        map = new Map(width,height,scale,transform.position);

        // map.Generate();

        playerSpawns = new List<Vector2Int>();

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {

                map.solid[x,y] = array[x,y] == 1 || array[x,y] == 2;

                if (array[x,y] == 3) {

                    playerSpawns.Add(new Vector2Int(x,y));
                    Instantiate(exitPrefab,new Vector3(map.origin.x + x * map.scale,map.origin.y + y * map.scale),Quaternion.identity,transform);
                }
                if (array[x, y] == 4)
                {
                    Instantiate(diamondsPrefab, new Vector2(x, y) * scale + Pathfinder.mapOrigin, Quaternion.identity, null);
                }
            }
        }
        if (playerSpawns.Count == 0) Debug.Log("No Player Spawn Found! Please Add A Player Spawn");

        map.UpdateAdjacence();

        map.PlaceOtherWallTypes(array);

        map.PlaceColliders(transform,wallPrefab,Vector2.one,0);

        map.PlaceColliders(transform,glassPrefab,new Vector2(1f,glassWidth),1);
        map.PlaceColliders(transform,glassPrefab,new Vector2(glassWidth,1f),2);

        GameManager.pathfinder.UpdateMapBasicInfo();
        SpawnEnemies();

        int _randInt = Random.Range(0, playerSpawns.Count);
        player.position = new Vector3(transform.position.x + playerSpawns[_randInt].x * scale,transform.position.y + playerSpawns[_randInt].y * scale);

        light.radius = 10;

        floorTransform.position = map.origin + new Vector2(map.width * 0.5f * map.scale,map.height * 0.5f * map.scale);
        floorRenderer = floorTransform.GetComponent<SpriteRenderer>();

        float floorScale = 225f / 55f * map.scale;

        floorRenderer.size = new Vector2(map.width * floorScale,map.height * floorScale);

        LightBoxCollider2D.UpdateStaticMesh();

    }

    public void SpawnEnemies()
    {
        for (int i = 0; i < set.enemyDatas.Length; i++)
        {

            BasicEnemyAI bea = BasicEnemyAI.GetFromPool(enemyPrefab);
            bea.Initialize(set.enemyDatas[i]);


        }
    }

}
