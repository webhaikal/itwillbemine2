using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInstanceData
{
    public Vector3 position;
    public float rotation;
    public float playbackTime;
    //public bool hasDied;
}

public class PlayerHistoryManager : MathfExtras
{
    // ===== Inspector Values ======

    public GameObject playerCloneGO;
    public PlayerController currentPlayer;
    public float playerDataSamplingInterval;

    // ===== Runtime Values =====

    private static float currentPlaythroughStartTime;
    private static List<List<PlayerInstanceData>> allPlayerPlaythroughData;
    public static List<PlayerShadowController> playerShadows = new List<PlayerShadowController>();

    private static IEnumerator currentRecording;
    private static List<IEnumerator> playingPlaybackRecordings;
    private static List<PlayerInstanceData> currentPlaythroughData;

    // ===== Functions ======
    public void Awake()
    {
        ResetAllHistory();
        StartNewPlaythrough();
    }

    public void ResetAllHistory() //also setups everything
    {
        if (currentRecording != null) StopCoroutine(currentRecording);
        currentRecording = null;
        EndAndResetAllPlaybackRecordings();
        allPlayerPlaythroughData = new List<List<PlayerInstanceData>>();

        PlayerShadowController.PoolAll();
        playerShadows.Clear();

    }

    public void StartNewPlaythrough()
    {
        // if(currentRecording != null) SaveAndEndCurrentPlaythroughRecording();
        currentRecording = StartNewPlaythroughRecording();
        currentPlaythroughStartTime = Time.time;
        StartCoroutine(currentRecording);
        EndAllPlaybackRecording();

        PlayerShadowController.PoolAll();
        playerShadows.Clear();

        PlaybackAllRecordings();
    }

    public void SaveAndEndCurrentPlaythroughRecording () {

        RecordCurrentInstanceData();

        //Debug.Log(Time.time + ": Save and end current playthrough recording.");

        allPlayerPlaythroughData.Add(currentPlaythroughData);
        StopCoroutine(currentRecording);
    }

    public void EndAllPlaybackRecording()
    {
        for (int i = 0; i < playingPlaybackRecordings.Count; i++)
        {
            StopCoroutine(playingPlaybackRecordings[i]);
        }
    }

    public void EndAndResetAllPlaybackRecordings()
    {
        if(playingPlaybackRecordings != null) EndAllPlaybackRecording();
        playingPlaybackRecordings = new List<IEnumerator>();

    }
    
    private IEnumerator StartNewPlaythroughRecording()
    {
        currentPlaythroughData = new List<PlayerInstanceData>();

        while (true)
        {
            RecordCurrentInstanceData();
            yield return new WaitForSeconds(playerDataSamplingInterval);
        }      
    }

    private void RecordCurrentInstanceData()
    {
        PlayerInstanceData _curPInstanceData = new PlayerInstanceData
        {
            position = currentPlayer.position,
            rotation = currentPlayer.angle,
            playbackTime = Time.time - currentPlaythroughStartTime,
            //hasDied = GameManager.playerStats.hasDied,
        };
        currentPlaythroughData.Add(_curPInstanceData);
    }

    public void PlaybackAllRecordings () {

        //Debug.Log(Time.time + ": Start playback of all recordings.");

        PlayerShadowController.PoolAll();
        playerShadows.Clear();

        for (int i = 0; i < allPlayerPlaythroughData.Count; i++) {
            StartCoroutine(PlaybackRecording(i));
        }

    }

    public IEnumerator PlaybackRecording(int _recordingIndex) {

        currentPlaythroughStartTime = Time.time; //TODO: REMEMBER TO REMOVE ME!
        int _sampleIndex = 0;

        /*
        //Debug.Log(allPlayerPlaythroughData);
        //Debug.Log(allPlayerPlaythroughData[_recordingIndex]);
        */
        PlayerInstanceData _curInstanceData = allPlayerPlaythroughData[_recordingIndex][0];
        PlayerInstanceData _nextInstanceData = allPlayerPlaythroughData[_recordingIndex][1];
        float _progress = 0;

        PlayerShadowController psc = PlayerShadowController.GetFromPool(playerCloneGO);
        psc.Initialize(_curInstanceData.position,_curInstanceData.rotation,40);
        playerShadows.Add(psc);

        while(_sampleIndex < allPlayerPlaythroughData[_recordingIndex].Count)
        {
            _progress = (Time.time - currentPlaythroughStartTime - _curInstanceData.playbackTime) / (_nextInstanceData.playbackTime - _curInstanceData.playbackTime);

            if (psc.ended) {
                playerShadows.Remove(psc);
                yield break;
            }

            psc.MoveTo(Vector3.Lerp(_curInstanceData.position,_nextInstanceData.position,_progress),
                       Mathf.Lerp(_curInstanceData.rotation,_nextInstanceData.rotation,_progress),Time.fixedDeltaTime);

            yield return new WaitForFixedUpdate();
            if(_progress >= 1)
            {
                _sampleIndex++;
                if(_sampleIndex + 1 >= allPlayerPlaythroughData[_recordingIndex].Count)
                {
                    //DIE ANIMATION AND RELATED HERE
                    psc.EndShadow();
                    playerShadows.Remove(psc);
                    yield break;
                }
                _curInstanceData = allPlayerPlaythroughData[_recordingIndex][_sampleIndex];
                _nextInstanceData = allPlayerPlaythroughData[_recordingIndex][_sampleIndex + 1];
            }
        }

    }

}
