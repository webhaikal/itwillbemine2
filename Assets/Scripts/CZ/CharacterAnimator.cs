using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimator : MonoBehaviour {

    public Sprite[] frames;
    public int idleFrame;

    public float footstepVolume;
    public AudioClip footstepClip;

    public bool[] playFootstep;

    public GameObject audioClipPlayerPrefab;

    public float timePerFrame;

    new SpriteRenderer renderer;

    bool isMoving;

    float t;
    int currentFrame; // 4 states 0 - 3

    public void Awake () {

        renderer = GetComponent<SpriteRenderer>();
        Halt();

    }

    public void Move (Vector2 position, float dt) {

        if (!isMoving) {

            isMoving = true;
            SetFrame((currentFrame + 1) % frames.Length,position);

        }

        t += dt;
        if (t >= timePerFrame) {

            t = 0;
            SetFrame((currentFrame + 1) % frames.Length,position);

        }

    }

    public void Halt () {

        isMoving = false;
        SetFrame(idleFrame,Vector2.zero);

    }

    public void SetFrame (int f, Vector2 position) {

        currentFrame = f;
        renderer.sprite = frames[f];

        if (playFootstep[f]) AudioClipPlayer.Play(footstepClip,Random.Range(0.9f,1.1f),footstepVolume,position,audioClipPlayerPrefab);

    }

    public void SetSprite (Sprite sprite) {

        currentFrame = idleFrame;
        renderer.sprite = sprite;
        isMoving = false;

    }

}