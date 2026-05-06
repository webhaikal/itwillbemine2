using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles player movement and perhaps camera too?
/// </summary>
public class PlayerShadowController : MonoBehaviour {

    public static List<PlayerShadowController> pool = new List<PlayerShadowController>();
    public static List<PlayerShadowController> all = new List<PlayerShadowController>();
    public bool inPool;

    public static PlayerShadowController GetFromPool (GameObject fallback) {

        PlayerShadowController result;

        if (pool.Count > 0) {
            result = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
        } else {
            result = Instantiate(fallback).GetComponent<PlayerShadowController>();
            all.Add(result);
        }

        return result;

    }

    public static void PoolAll () {

        for (int i = 0; i < all.Count; i++) {
            all[i].Pool();
        }

    }

    public Sprite deathSprite;

    public AudioClip hitAudioClip;
    public float hitVolume;
    public GameObject audioClipPlayerPrefab;

    public Vector2 position;
    new Transform transform;
    CharacterAnimator animator;

    public float health;
    public bool ended;

    public void Initialize (Vector2 _position, float _angle, float _health) {

        inPool = false;

        if (transform == null) transform = GetComponent<Transform>();
        position = _position;
        transform.position = _position;
        transform.eulerAngles = new Vector3(0,0,_angle);

        if (animator == null) animator = GetComponent<CharacterAnimator>();
        animator.enabled = true;
        animator.Halt();

        health = _health;
        ended = false;

    }

    public void MoveTo (Vector2 _position, float _angle, float dt) {

        Vector2 delta = _position - position;
        transform.eulerAngles = new Vector3(0,0,_angle);

        position = _position;
        transform.position = _position;

        if (Mathf.Abs(delta.x) < Mathf.Epsilon && Mathf.Abs(delta.y) < Mathf.Epsilon) {
            animator.Halt();
        } else animator.Move(position,dt);

    }

    public void Damage (float damage) {

        health -= damage;

        AudioClipPlayer.Play(hitAudioClip,Random.Range(0.9f,1.1f),hitVolume,position,audioClipPlayerPrefab);

        if (health <= 0) {

            EndShadow();

        }

    }

    public void EndShadow () {

        if (ended) return;

        ended = true;

        animator.SetSprite(deathSprite);
        animator.enabled = false;

    }

    public void Pool () {

        if (inPool) return;

        EndShadow();

        inPool = true;
        pool.Add(this);

        // TODO hide renderer

    }

}