using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

[System.Serializable]
public class EnemyData {

    public Vector2Int[] route;
    public float angle;

    public EnemyData (Vector2Int[] _route, float _angle) {

        route = _route;
        angle = _angle;

    }

}

[System.Serializable]
public class LevelSet {

    public int[,] array;
    public EnemyData[] enemyDatas;
    public int playerLives;

    public LevelSet (int[,] _array, EnemyData[] _enemyDatas, int _playerLives) {

        array = _array;
        enemyDatas = _enemyDatas;
        playerLives = _playerLives;

    }

}

[System.Serializable]
public class LevelDataBundle {

    public int version;
    public LevelSet[] sets;

    public LevelDataBundle (int _version, LevelSet[] _sets) {

        version = _version;
        sets = _sets;

    }

}

public static class SaveLoadManager {

	const string levelEditorFileName = "levelEditor.dat";
    const string levelFileName = "levels.dat";

	// 100 - initial

	const int levelBundleVersion = 100;

    public static void SaveLevelEditorData (LevelSet[] sets) {

        // Please don't add /levels because it's only a single file

        string path = Path.Combine(Application.persistentDataPath,levelEditorFileName);
        Debug.Log(Application.persistentDataPath);

        BinaryFormatter binaryFormatter = new BinaryFormatter();

        SurrogateSelector surrogateSelector = new SurrogateSelector();
        surrogateSelector.AddSurrogate(typeof(Vector2Int),new StreamingContext(StreamingContextStates.All),new Vector2IntSerializationSurrogate());
        // surrogateSelector.AddSurrogate(typeof(Vector3Int),new StreamingContext(StreamingContextStates.All),new Vector3IntSerializationSurrogate());
        // surrogateSelector.AddSurrogate(typeof(Vector3),new StreamingContext(StreamingContextStates.All),new Vector3SerializationSurrogate());
        // surrogateSelector.AddSurrogate(typeof(Vector2),new StreamingContext(StreamingContextStates.All),new Vector2SerializationSurrogate());
        binaryFormatter.SurrogateSelector = surrogateSelector;

        FileStream fileStream;

		if (File.Exists(path)) {

			File.WriteAllText(path,string.Empty);
			fileStream = File.Open(path,FileMode.Open);
		
		} else {
			
			fileStream = File.Create(path);

		}

        binaryFormatter.Serialize(fileStream,new LevelDataBundle(levelBundleVersion,sets));
		fileStream.Close();

	}

    public static bool LoadLevelEditorData (out LevelSet[] sets) {

        string path = Path.Combine(Application.persistentDataPath,levelEditorFileName);
        Debug.Log(Application.persistentDataPath);

        if (File.Exists(path)) {

			BinaryFormatter binaryFormatter = new BinaryFormatter();

            SurrogateSelector surrogateSelector = new SurrogateSelector();
            surrogateSelector.AddSurrogate(typeof(Vector2Int),new StreamingContext(StreamingContextStates.All),new Vector2IntSerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector3Int),new StreamingContext(StreamingContextStates.All),new Vector3IntSerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector3),new StreamingContext(StreamingContextStates.All),new Vector3SerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector2),new StreamingContext(StreamingContextStates.All),new Vector2SerializationSurrogate());
            binaryFormatter.SurrogateSelector = surrogateSelector;

			FileStream fileStream = File.Open(path, FileMode.Open);

            LevelDataBundle bundle = (LevelDataBundle)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();

            sets = bundle.sets;

			if (bundle.version != levelBundleVersion) return false;
			return true;

		}

        sets = new LevelSet[0];
        return false;
			
	}

    public static bool LoadLevelData (out LevelSet[] sets) {

        string path = Path.Combine(Application.streamingAssetsPath,levelFileName);

        if (File.Exists(path)) {

            BinaryFormatter binaryFormatter = new BinaryFormatter();

            SurrogateSelector surrogateSelector = new SurrogateSelector();
            surrogateSelector.AddSurrogate(typeof(Vector2Int),new StreamingContext(StreamingContextStates.All),new Vector2IntSerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector3Int),new StreamingContext(StreamingContextStates.All),new Vector3IntSerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector3),new StreamingContext(StreamingContextStates.All),new Vector3SerializationSurrogate());
            // surrogateSelector.AddSurrogate(typeof(Vector2),new StreamingContext(StreamingContextStates.All),new Vector2SerializationSurrogate());
            binaryFormatter.SurrogateSelector = surrogateSelector;

            FileStream fileStream = File.Open(path, FileMode.Open);

            LevelDataBundle bundle = (LevelDataBundle)binaryFormatter.Deserialize(fileStream);
            fileStream.Close();

            sets = bundle.sets;

            if (bundle.version != levelBundleVersion) return false;
            return true;

        }  

        //Debug.Log("File not found!");

        sets = new LevelSet[0];
        return false;

    }

}