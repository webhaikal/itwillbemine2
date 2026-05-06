using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles player movement and perhaps camera too?
/// </summary>
public class PlayerController : MathfExtras {

    public bool alive = true;
    public bool softAlive;

    public GameManager gameManager;
    public PlayerHistoryManager playerHistoryManager;
    public Sprite deathSprite;

    public Vector2 velocity;

    public float acceleration;
    public float velocityLoss;

    public float walkingSpeed = 1.0f;
    public float crouchSpeed = 0.5f;
    public float runningSpeed = 1.5f;

    public List<Objective> sideObjectives = new List<Objective>();

    public Vector2 position;
    public float angle;

    new Rigidbody2D rigidbody;
    new Transform transform;

    [Header("Unfinal Death")]

    public float cameraDeathHoverDuration = 2;
    public SpeechBubble speechBubble;
    public ChromaticAberrationEffect glitchEffect;
    public AnimationCurve glitchCurve;
    public float glitchMaxIntensity;
    public bool isCompleted = false;

    [Header("Normal Sprites")]

    public Sprite[] normalSprites;
    public Sprite[] diamondHoldingSprites;

    CharacterAnimator animator;

    void Start () {

        if (rigidbody == null) rigidbody = GetComponent<Rigidbody2D>();
        if (transform == null) transform = GetComponent<Transform>();
        if (animator == null) animator = GetComponent<CharacterAnimator>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();

        glitchEffect.enabled = false;

        alive = true;

    }

    public void SetSpriteType (bool normal) {

        for (int i = 0; i < animator.frames.Length; i++) animator.frames[i] = normal ? normalSprites[i] : diamondHoldingSprites[i];

    }

    public void Update()
    {
        float dt = Time.deltaTime;

        // Movement
        if (alive) {
            Move(dt);
        } else {
            velocity -= velocity * (velocityLoss * dt);
        }

        rigidbody.linearVelocity = velocity;

        position = transform.position;

        // Vector2 mouseDelta = MainCamera.mousePosition - position;
        // angle = Mathf.Atan2(mouseDelta.y,mouseDelta.x) * Mathf.Rad2Deg;

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            playerHistoryManager.StartNewPlaythrough();
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            playerHistoryManager.SaveAndEndCurrentPlaythroughRecording();
            playerHistoryManager.PlaybackAllRecordings();
        }

        if (Input.GetKey(KeyCode.T)) Kill();

    }

    void Move (float dt) {

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(h,v).normalized;

        velocity = Vector2.ClampMagnitude(velocity - velocity * (velocityLoss * dt) + input * acceleration,walkingSpeed);
        angle = Mathf.Atan2(velocity.y,velocity.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0,0,angle);

        if (Mathf.Abs(h) < Mathf.Epsilon && Mathf.Abs(v) < Mathf.Epsilon) {
            animator.Halt();
        } else animator.Move(position,dt);

    }

    public void PickupItem(Objective item)
    {
        sideObjectives.Add(item);
        gameManager.pickupText.gameObject.SetActive(false);
        SetSpriteType(false);

        item.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void ResetPlayer()
    {
        GameManager.playerStats.ResetStats();
        int _randInt = Random.Range(0,TestMapGenerator.playerSpawns.Count);
        transform.position = (Vector2)TestMapGenerator.playerSpawns[_randInt] * GameManager.pathfinder.testMapGenerator.scale + Pathfinder.mapOrigin;
        SetSpriteType(true);
    }

    public void Kill () {

        if (!alive) return;
        alive = false;
        StartCoroutine(Die());
    }

    public IEnumerator Die () {
        this.isCompleted = false;
        GameManager.playerHistoryManager.SaveAndEndCurrentPlaythroughRecording();

        animator.SetSprite(deathSprite);
        

        if (GameManager.playerStats.totalLives > 0) {

            float t = 0;
            glitchEffect.enabled = true;

            while (t < cameraDeathHoverDuration) {

                t += Time.deltaTime;

                glitchEffect.mainIntensity = glitchCurve.Evaluate(t / cameraDeathHoverDuration) * glitchMaxIntensity;

                yield return null;

            }

            glitchEffect.enabled = false;

            if (sideObjectives.Count > 0) {
                var o = GetObjective(true);
                o.transform.position = this.transform.position;
                o.GetComponent<SpriteRenderer>().enabled = true;

                this.sideObjectives.Remove(o);
            }

            alive = true;

            gameManager.itWillBeMineBool = true;
            gameManager.itWillBeMine.gameObject.SetActive(true);
            gameManager.itWillBeMine.GetComponent<Typewriter>().StartTypewriter();

            gameManager.SoftResetStage();
            yield break;
        }
        else
        {
            //major gltch effect
            alive = false;
            gameManager.gameOverPanel.SetActive(true);
            yield break;
        }
    }

    Objective GetObjective(bool main, Objective required = null)
    {
        for(int i = 0; i < sideObjectives.Count; i++)
        {
            if (sideObjectives[i].isMain && main)
            {
                return sideObjectives[i];
            }else if(required != null && sideObjectives[i] == required)
            {
                return sideObjectives[i];
            }
        }

        return null;
    }

}