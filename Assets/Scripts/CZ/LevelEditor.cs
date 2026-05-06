using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class EditorObjectDescription {

    public Sprite sprite;
    public Vector2 scale;
    public Color color;

}

public class LevelEditor : MonoBehaviour {

    [Header("Map")]

    public List<Vector3Int> points;

    [Header("Objects")]

    public int brush;
    public EditorObjectDescription[] objectDescriptions;

    int playerLives; // not used yet

    [Header("Enemies")]

    public List<EnemyData> enemyDatas = new List<EnemyData>();
    public List<Vector2Int> currentEnemyRoute = new List<Vector2Int>();
    public int currentEnemyData;
    public bool isEditingEnemyData;

    public EditorObjectDescription enemyDescription;
    public EditorObjectDescription enemyPathfindDescription;

    [Header("Enemy Path")]

    public Sprite lineSprite;
    public Color lineCurrentColor;
    public Color lineColor;
    public float lineWidth;

    [Header("Displays")]

    public GameObject displayPrefab;
    public List<LevelEditorDisplay> displays = new List<LevelEditorDisplay>();

    [Header("Level Selector")]

    public List<LevelSet> sets = new List<LevelSet>();
    public int editingSet;

    [Header("Visuals")]

    public TextMeshProUGUI setIndicator;
    // public TextMeshProUGUI enemyIndicator;

    [Header("Cursor")]

    public LevelEditorCursor cursor;

    public Sprite deleteSprite;
    public Color deleteColor;

    public Sprite addSprite;
    public Color addColor;

    public Sprite editSprite;
    public Color editColor;

    Vector2Int roundedMousePosition;
    int selectedRoutePoint;
    int selectedEnemyData;
    int selectedPoint;

    // Use this for initialization
    void Start () {

        cursor.Initialize(Vector2.zero,editSprite,editColor,"");

        LevelSet[] arrset;

        if (SaveLoadManager.LoadLevelEditorData(out arrset)) {

            sets = new List<LevelSet>(arrset);

        } else {

            //Debug.Log("No save found");
            sets = new List<LevelSet>();

        }

        if (sets.Count <= 0) {
            sets.Add(new LevelSet(new int[0,0],new EnemyData[0],0));
        }

        editingSet = 0;
        Load(); 
        setIndicator.text = "Editing level " + (editingSet + 1);

    }
	
    public void SetEditorMode (bool _isEditingEnemyData) {

        isEditingEnemyData = _isEditingEnemyData;

        if (isEditingEnemyData) {

            currentEnemyData = 0;

            if (enemyDatas.Count <= 0) {
                enemyDatas.Add(new EnemyData(new Vector2Int[0],0));
            }

            StartEditingEnemyData();

        } else {

            SaveCurrentEnemyData();
            RefreshDisplay();

        }


    }

    void Update () {

        Vector2 mp = LevelEditorCamera.mousePosition;
        Vector2Int mpr = new Vector2Int(Mathf.RoundToInt(mp.x),Mathf.RoundToInt(mp.y));

        if (roundedMousePosition != mpr) {

            roundedMousePosition = mpr;
            UpdateCursorStatus();

        }

        if (Input.GetKeyDown(KeyCode.Space)) {

            brush = (brush + 1) % objectDescriptions.Length;

        }

        if (Input.GetKeyDown(KeyCode.B)) {

            SetEditorMode(!isEditingEnemyData);
            UpdateCursorStatus();

        }

        if (Input.GetMouseButtonDown(0)) {

            if (isEditingEnemyData) {

                if (selectedRoutePoint >= 0) {

                    currentEnemyRoute.RemoveAt(selectedRoutePoint);

                } else if (selectedEnemyData < 0 && selectedPoint < 0) {

                    currentEnemyRoute.Add(roundedMousePosition);

                } else if (selectedEnemyData >= 0) {

                    SaveCurrentEnemyData();
                    currentEnemyData = selectedEnemyData;
                    StartEditingEnemyData();

                } else {

                    SetEditorMode(false);

                }

            } else {

                if (selectedPoint >= 0) {

                    points.RemoveAt(selectedPoint);

                } else if (selectedEnemyData >= 0) {

                    SetEditorMode(true);

                } else {

                    points.Add(new Vector3Int(mpr.x,mpr.y,brush + 1));

                }

            }

            UpdateCursorStatus();
            RefreshDisplay();

        }

        if (Input.GetMouseButtonDown(1)) {

            // move changing enemy to edit, and adding new enemy here

        }

        if (Input.GetKeyDown(KeyCode.E)) {

            if (editingSet + 1 < sets.Count) {

                Save();
                editingSet++;
                //setIndicator.text = "Editing level " + (editingSet + 1);
                Load();
            
            }

        }

        if (Input.GetKeyDown(KeyCode.Q)) {

            if (editingSet > 0) {

                Save();
                editingSet--;
                //setIndicator.text = "Editing level " + (editingSet + 1);
                Load();

            }

        }

        if (Input.GetKeyDown(KeyCode.L) && isEditingEnemyData) {

            SaveCurrentEnemyData();

            enemyDatas.Add(new EnemyData(new Vector2Int[0],0));
            currentEnemyData = enemyDatas.Count - 1;

            UpdateCursorStatus();
            StartEditingEnemyData();

        }

        if (Input.GetKeyDown(KeyCode.F)) {

            Save();

        }

        if (Input.GetKeyDown(KeyCode.Escape)) {

            SceneManager.LoadScene(0);

        }

        if (Input.GetKeyDown(KeyCode.N)) {

            Save();
            sets.Insert(editingSet + 1,new LevelSet(new int[0,0],new EnemyData[0],0));
            editingSet++;
            Load();

        }

        if (Input.GetKeyDown(KeyCode.K) && isEditingEnemyData) {

            enemyDatas[currentEnemyData].angle = Mathf.Repeat(enemyDatas[currentEnemyData].angle + 45f,360f);
            RefreshDisplay();

        }

        cursor.SetPosition(mpr);

    }

    void UpdateCursorStatus () {

        selectedEnemyData = -1;

        for (int i = 0; i < enemyDatas.Count; i++) {

            Vector2Int[] r = enemyDatas[i].route;
            if (r.Length <= 0) continue;

            if (roundedMousePosition == r[0]) {

                selectedEnemyData = i;
                break;

            }

        }

        selectedPoint = -1;

        for (int i = 0; i < points.Count; i++) {

            if (roundedMousePosition.x == points[i].x && roundedMousePosition.y == points[i].y) {
                selectedPoint = i;
                break;
            }

        }

        selectedRoutePoint = -1;

        if (isEditingEnemyData) {

            for (int i = 0; i < currentEnemyRoute.Count; i++) {

                if (roundedMousePosition == currentEnemyRoute[i]) {
                    selectedRoutePoint = i;
                    break;
                }

            }

            if (selectedRoutePoint >= 0) {

                cursor.SetAppearance(deleteSprite,deleteColor,"");

            } else if (selectedEnemyData < 0 && selectedPoint < 0) {

                cursor.SetAppearance(addSprite,addColor,"");

            } else {

                cursor.SetAppearance(editSprite,editColor,"");

            }

        } else {

            if (selectedPoint >= 0) {

                cursor.SetAppearance(deleteSprite,deleteColor,"");

            } else if (selectedEnemyData >= 0) {

                cursor.SetAppearance(editSprite,editColor,"");

            } else {

                cursor.SetAppearance(addSprite,addColor,"");

            }

        }

        cursor.SetPosition(roundedMousePosition);

    }

    public void Load () {

        int[,] map = sets[editingSet].array;

        int mapWidth = map.GetLength(0);
        int mapHeight = map.GetLength(1);

        //Debug.Log("size: " + mapWidth + "," + mapHeight);
        setIndicator.text = "Editing level " + (editingSet + 1);

        points.Clear();

        for (int x = 0; x < mapWidth; x++) {
            for (int y = 0; y < mapHeight; y++) {

                if (map[x,y] > 0) points.Add(new Vector3Int(x,y,map[x,y]));

            }
        }

        enemyDatas = new List<EnemyData>(sets[editingSet].enemyDatas);
        playerLives = sets[editingSet].playerLives;

        currentEnemyData = -1;
        currentEnemyRoute.Clear();
        isEditingEnemyData = false;

        RefreshDisplay();
        UpdateCursorStatus();

    }

    bool DeletePoint (Vector2Int p) {

        for (int i = 0; i < points.Count; i++) {

            if (p.x == points[i].x && p.y == points[i].y) {
                points.RemoveAt(i);
                return true;
            }

        }

        return false;

    }

    void SaveCurrentEnemyData () {

        enemyDatas[currentEnemyData].route = currentEnemyRoute.ToArray();

    }

    void StartEditingEnemyData () {

        currentEnemyRoute = new List<Vector2Int>(enemyDatas[currentEnemyData].route);
        RefreshDisplay();

    }

    void RefreshDisplay () {

        for (int i = 0; i < displays.Count; i++) {

            displays[i].Pool();

        }

        displays.Clear();

        for (int i = 0; i < points.Count; i++) {

            LevelEditorDisplay led = LevelEditorDisplay.GetFromPool(displayPrefab);
            //led.Initialize(new Vector2(points[i].x,points[i].y),1f,Color.white,sprites[points[i].z - 1],points[i].z.ToString());
            led.Initialize(new Vector2(points[i].x, points[i].y),objectDescriptions[points[i].z - 1],0);
            displays.Add(led);

        }

        for (int i = 0; i < enemyDatas.Count; i++) {

            EnemyData data = enemyDatas[i];

            if (isEditingEnemyData && i == currentEnemyData) {

                for (int j = 0; j < currentEnemyRoute.Count; j++) {

                    LevelEditorDisplay led = LevelEditorDisplay.GetFromPool(displayPrefab);
                    led.Initialize(currentEnemyRoute[j],j == 0 ? enemyDescription : enemyPathfindDescription,enemyDatas[currentEnemyData].angle);
                    displays.Add(led);

                    LevelEditorDisplay lined = LevelEditorDisplay.GetFromPool(displayPrefab);
                    lined.Initialize(currentEnemyRoute[j],currentEnemyRoute[(j + 1) % currentEnemyRoute.Count],lineSprite,lineCurrentColor,lineWidth);
                    displays.Add(lined);

                }

            } else {

                for (int j = 0; j < data.route.Length; j++) {

                    LevelEditorDisplay led = LevelEditorDisplay.GetFromPool(displayPrefab);
                    led.Initialize(data.route[j],j == 0 ? enemyDescription : enemyPathfindDescription,enemyDatas[i].angle);
                    displays.Add(led);

                    LevelEditorDisplay lined = LevelEditorDisplay.GetFromPool(displayPrefab);
                    lined.Initialize(data.route[j],data.route[(j + 1) % data.route.Length],lineSprite,lineColor,lineWidth);
                    displays.Add(lined);

                }

            }

        }

    }

    void Save () {

        int minX, maxX, minY, maxY;
        minX = maxX = minY = maxY = 0;

        if (points.Count > 0) {

            minX = maxX = points[0].x;
            minY = maxY = points[0].y;

            for (int i = 1; i < points.Count; i++) {

                if (points[i].x < minX) minX = points[i].x;
                if (points[i].x > maxX) maxX = points[i].x;
                if (points[i].y < minY) minY = points[i].y;
                if (points[i].y > maxY) maxY = points[i].y;

            }

        }

        for (int i = 0; i < enemyDatas.Count; i++) {

            EnemyData ed = enemyDatas[i];

            for (int j = 0; j < ed.route.Length; j++) {

                Vector2Int rp = ed.route[j];

                if (rp.x < minX) minX = rp.x;
                if (rp.x > maxX) maxX = rp.x;
                if (rp.y < minY) minY = rp.y;
                if (rp.y > maxY) maxY = rp.y;

            }

        }

        int width = maxX - minX + 1;
        int height = maxY - minY + 1;

        //Debug.Log("size: " + width + "," + height);

        int[,] map = new int[width,height];

        for (int i = 0; i < points.Count; i++) {

            //Debug.Log((points[i].x - minX) + "," + (points[i].y - minY));
            map[points[i].x - minX,points[i].y - minY] = points[i].z;

        }

        if (currentEnemyData < enemyDatas.Count && currentEnemyData >= 0) SaveCurrentEnemyData();

        for (int i = enemyDatas.Count - 1; i >= 0; i--) {

            EnemyData ed = enemyDatas[i];

            if (ed.route.Length <= 0) {

                enemyDatas.RemoveAt(i);

            } else {

                for (int j = 0; j < ed.route.Length; j++) {

                    ed.route[j] -= new Vector2Int(minX,minY);

                }

            }
        }

        sets[editingSet] = new LevelSet(map,enemyDatas.ToArray(),playerLives);
        SaveLoadManager.SaveLevelEditorData(sets.ToArray());

    }

    string GetName(int i)
    {
        switch (i)
        {
            case 1:
                {
                    return "wall";
                }
            case 2:
                {
                    return "glass";
                }
            case 3:
                {
                    return "spawn";
                }
            case 4:
                {
                    return "diamond";
                }
            case 5:
                {
                    return "5";
                }
            case 6:
                {
                    return "6";
                }
            default:
                {
                    return "";
                }
        }
    }

}
