using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyAI : MathfExtras {

    public bool inPool;
    public static List<BasicEnemyAI> all = new List<BasicEnemyAI>();
    public static List<BasicEnemyAI> pool = new List<BasicEnemyAI>();

    public static BasicEnemyAI GetFromPool (GameObject fallback) {

        BasicEnemyAI result;

        if (pool.Count > 0) {
            result = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
        } else {
            result = Instantiate(fallback).GetComponent<BasicEnemyAI>();//
            all.Add(result);
        }

        return result;
    }

    [Header("Movement")]

    public float moveSpeed;
    public float turnSpeed;

    public float shootAngle;
    public float angle;
    public float targetAngle;
    public float startAngle;

    public Vector2 position;
    public Vector2 targetPosition;

    [Header("Shooting")]

    public GameObject projectilePrefab;
    public LayerMask projectileLayerMask;
    public float fireAngleSpread;
    public Sprite gunAimSprite;
    public Vector2 markOffsetPosition;
    public Color projectileColor;

    public AudioClip shootAudioClip;
    public float shootVolume;
    public GameObject audioClipPlayerPrefab;

    [Header("Other Shit")]

    public float pauseDuration;
    
    public bool IsPatrolling = true;
    private bool IsOnPatrolPath = true;
    private bool IsFiring = false;
    private bool lastActionWasFiring = false;

    [Tooltip("Element 0 is ! and Element 1 is ?")]
    public Sprite[] enemyCuriosityLevel;

    public float enemyMinDistanceFromWall = 0; //prevents bumping into wall. checks from center of tranform.

    
    public List<Vector2Int> movePath;

    public List<Vector2Int> patrolNodes;
    private List<Vector2Int> patrolPath;
    public int patrolPathIndex = 0;

    public float detectionRange;
    public float fireRange;
    public float fieldOfViewAngle;

    private Vector2Int curIndexLocation;
    private IEnumerator lookAroundCoroutine;
    private Transform closestNoticedPlayer;

    private float lastFireTime = 0;
    public float fireInterval = 0.5f;

    new Transform transform;
    CharacterAnimator animator;
    new SpriteRenderer renderer;
    float curiosityTimer = 10.0f;

    Transform markTransform;
    SpriteRenderer exclamationMark;
    private float initializeTime;

    public void Initialize (EnemyData data) {

        inPool = false;
        initializeTime = Time.time;

        movePath = new List<Vector2Int>();
        curiosityTimer = 10f;
        IsPatrolling = true;
        IsOnPatrolPath = true;

        position = (Vector2)data.route[0] * Pathfinder.mapScale + Pathfinder.mapOrigin;
        startAngle = data.angle;
        angle = startAngle;

        patrolNodes = new List<Vector2Int>(data.route);

        targetPosition = (Vector2)patrolNodes[0] * Pathfinder.mapScale + Pathfinder.mapOrigin;
        CreatePatrolPath();
        patrolPathIndex = 0;

        if (transform == null) transform = GetComponent<Transform>();
        if (patrolPath != null && patrolPath.Count > 0) this.transform.position = Pathfinder.mapOrigin + (Vector2)patrolPath[0] * Pathfinder.mapScale;
        transform.position = position;
        transform.eulerAngles = new Vector3(0,0,angle);

        lastFireTime = 0;
        lastActionWasFiring = false;
        IsFiring = false;
        closestNoticedPlayer = null;

        if (renderer == null) renderer = GetComponent<SpriteRenderer>();
        renderer.enabled = true;

        if (animator == null) animator = GetComponent<CharacterAnimator>();

        if (markTransform == null) markTransform = transform.GetChild(0);
        if (exclamationMark == null) exclamationMark = markTransform.GetComponent<SpriteRenderer>();
        exclamationMark.enabled = false;
        if (lookAroundCoroutine != null)
        {
            StopCoroutine(lookAroundCoroutine);
            lookAroundCoroutine = null;
        }
    }

    public void Pool () {

        if (inPool) return;

        inPool = true;
        pool.Add(this);

        renderer.enabled = false;

    }

    public static void PoolAll() {
        Debug.Log("pool all called");
        for (int i = 0; i < all.Count; i++) {

            all[i].Pool();

        }

    }

    void FixedUpdate() {

        if (inPool) return;
        SmartMove();

        markTransform.rotation = Quaternion.identity;
        markTransform.position = position + markOffsetPosition;

    }

    public void CreatePatrolPath()
    {
        patrolNodes.Add(patrolNodes[0]);
        patrolPath = new List<Vector2Int>();
        for (int i = 0; i < patrolNodes.Count - 1; i++)
        {
            List<Vector2Int> pathBetweenNodes = Pathfinder.GetAStarPath(patrolNodes[i], patrolNodes[i + 1]);
           
            for (int a = 0; a < pathBetweenNodes.Count - 2;)
            {
                if (HasDirectLineOFSight(Pathfinder.mapOrigin + (Vector2)pathBetweenNodes[a] * Pathfinder.mapScale, Pathfinder.mapOrigin + (Vector2)pathBetweenNodes[a + 2] * Pathfinder.mapScale, enemyMinDistanceFromWall)) pathBetweenNodes.RemoveAt(a + 1);//
                else a++;
            }  
            patrolPath.AddRange(pathBetweenNodes);
        }
        patrolPath.Add(patrolNodes[0]);
    }

    private void Patrol()
    {
        if (patrolNodes.Count <= 2 || patrolPath.Count <= 1)
        {
            if (IsOnPatrolPath) targetAngle = startAngle;
            else ReturnToPatrolPath();
        }
        else if (IsOnPatrolPath) PatrolAlongPatrolPath();
        else ReturnToPatrolPath();

    }

    private void PatrolAlongPatrolPath() 
    {
        exclamationMark.enabled = false;
        if ((position - targetPosition).sqrMagnitude <= 1)//
        {
            patrolPathIndex++;
            if (patrolPathIndex >= patrolPath.Count) patrolPathIndex = 0;
            //Debug.Log("Sucessful Patrol Path Reached! Next Node: " + patrolPath[patrolPathIndex] + " || " + (Pathfinder.mapOrigin + (Vector2)patrolPath[patrolPathIndex] * Pathfinder.mapScale));
            SetTargetPosition(Pathfinder.mapOrigin + (Vector2)patrolPath[patrolPathIndex] * Pathfinder.mapScale);
        }
    }

    private void SetTargetPosition(Vector2 _pos)
    {
        targetPosition = _pos;
        Vector2 delta = targetPosition - position;
        targetAngle = Mathf.Rad2Deg * Mathf.Atan2(delta.y,delta.x);

        Debug.DrawLine(position,targetPosition);

    }

    private void ReturnToPatrolPath()
    {
        if (movePath == null || movePath.Count == 0)
        {

            //Debug.Log("max size: " + patrolPath.Count + ", requested " + patrolPathIndex);
            if (patrolPathIndex >= patrolPath.Count) patrolPathIndex = 0;
            ForceMove(patrolPath[patrolPathIndex]);

            if (movePath.Count == 0)
            {
                IsOnPatrolPath = true;
                SetTargetPosition(Pathfinder.mapOrigin + (Vector2)patrolPath[patrolPathIndex] * Pathfinder.mapScale);
                return;
            }
        }
        else Chase(); 
    }

    void ForceMove (Vector2Int _pos) {

        movePath = Pathfinder.GetAStarPath(curIndexLocation, _pos);

        for (int a = 0; a < movePath.Count - 2;)
        {
            if (HasDirectLineOFSight(Pathfinder.mapOrigin + (Vector2)movePath[a] * Pathfinder.mapScale, Pathfinder.mapOrigin + (Vector2)movePath[a + 2] * Pathfinder.mapScale, enemyMinDistanceFromWall)) movePath.RemoveAt(a + 1);//
            else a++;
        }

        if (movePath.Count <= 0) targetAngle = startAngle;
        else if (movePath.Count == 1) targetAngle = Get2DLookRotAngle(this.transform.position, Pathfinder.mapOrigin + (Vector2)_pos * Pathfinder.mapScale) -90;
        else SetTargetPosition(Pathfinder.mapOrigin + (Vector2)movePath[1] * Pathfinder.mapScale);
    }

    private void Chase()
    {
        if ((position - targetPosition).sqrMagnitude <= 1)
        {
            movePath.RemoveAt(0);
            if (movePath.Count > 0) SetTargetPosition(Pathfinder.mapOrigin + (Vector2)movePath[0] * Pathfinder.mapScale);    
        }
    }

    private IEnumerator LookAround(float _pauseDur)
    {
        //???? anim if needed
        EnemyCuriosity(false);
        Vector2 toPlayerDelta = GameManager.playerMovement.position - position;
        targetAngle = Mathf.Round(Mathf.Atan2(toPlayerDelta.y, toPlayerDelta.x) * Mathf.Rad2Deg); /// 90f) * 90f;

        yield return new WaitUntil(LookingAtTarget);
        yield return new WaitForSeconds(_pauseDur);

        targetAngle -= 180;

        yield return new WaitUntil(LookingAtTarget);
        yield return new WaitForSeconds(_pauseDur);

        IsPatrolling = true;
        lookAroundCoroutine = null;
    }

    void TryFire (bool validity) {

        if (Time.time - lastFireTime < fireInterval) return;
        lastFireTime = Time.time;

        lastActionWasFiring = true;

        animator.SetSprite(gunAimSprite);

        IsFiring = validity;

        if (!IsFiring) {
            angle = shootAngle;
            return;
        }

        Vector2 toPlayerDelta = (Vector2)closestNoticedPlayer.position - position;
        shootAngle = Mathf.Atan2(toPlayerDelta.y,toPlayerDelta.x) * Mathf.Rad2Deg; /// 90f) * 90f;

        AudioClipPlayer.Play(shootAudioClip,Random.Range(0.9f,1.1f),shootVolume,position,audioClipPlayerPrefab);

        Projectile _projectile = Projectile.GetFromPool(projectilePrefab);
        _projectile.Initialize(position,shootAngle + Random.Range(-fireAngleSpread,fireAngleSpread), 1,projectileColor,projectileLayerMask);

    }

    private void SmartMove()
    {
        if (Time.time - initializeTime < 0.5f) return;
        closestNoticedPlayer = GetClosestNoticedPlayer();
        if (closestNoticedPlayer != null)
        {
            if (!IsPatrolling)
            {
                //!!
                EnemyCuriosity(true);
            }

            ForceMove(GetIndexLocation(closestNoticedPlayer.position));

            if (lookAroundCoroutine != null)
            {
                StopCoroutine(lookAroundCoroutine);
                lookAroundCoroutine = null;
            }
            IsPatrolling = false;
            IsOnPatrolPath = false;
        }
        else if (IsPatrolling && curiosityTimer > 0)
        {
            curiosityTimer -= Time.deltaTime;
            if (exclamationMark.sprite != enemyCuriosityLevel[1])
                exclamationMark.sprite = enemyCuriosityLevel[1];

        }
        else if (IsPatrolling)
        {
            curiosityTimer = 10.0f;
            exclamationMark.enabled = false;
        }

        if (IsPatrolling) Patrol();
        else if (movePath.Count > 0) Chase();
        else if (lookAroundCoroutine == null)
        {
            lookAroundCoroutine = LookAround(pauseDuration);
            StartCoroutine(lookAroundCoroutine);
        }

        if (!LookingAtTarget()) {

            angle = Mathf.MoveTowardsAngle(angle,targetAngle,turnSpeed * Time.fixedDeltaTime);
            transform.eulerAngles = new Vector3(0,0,angle);
            //transform.rotation = Quaternion.Euler(Vector3.forward * targetAngle);
            if (!lastActionWasFiring) animator.Halt();

        } else {

            bool validFireTarget = closestNoticedPlayer != null && PositionIsWithinRange(fireRange,closestNoticedPlayer.position) && movePath.Count <= 2;
            IsFiring |= validFireTarget;

            if (IsFiring) {

                TryFire(validFireTarget);

            } else {
                if (Mathf.Abs(position.x - targetPosition.x) < Mathf.Epsilon && Mathf.Abs(position.y - targetPosition.y) < Mathf.Epsilon) animator.Halt();
                else animator.Move(position,Time.fixedDeltaTime);

                lastActionWasFiring = false;

                position = Vector2.MoveTowards(position,targetPosition,moveSpeed * Time.fixedDeltaTime);
                transform.position = position;
            }

        }

        if (IsFiring) {

            transform.eulerAngles = new Vector3(0,0,shootAngle);

        } else {

            transform.eulerAngles = new Vector3(0,0,angle);

        }

        curIndexLocation = GetIndexLocation(position);
    }

    Transform GetClosestNoticedPlayer () {

        Transform result = null;
        float closestSqDist = -1;

        PlayerController pc = GameManager.playerMovement;

        if (PositionIsWithinRange(detectionRange,pc.position) && PositionIsWithinFOV(pc.position) && pc.alive) {

            closestSqDist = (pc.position - position).sqrMagnitude;
            result = pc.transform;

        }

        for (int i = 0; i < PlayerHistoryManager.playerShadows.Count; i++) {

            Vector2 shadowPosition = PlayerHistoryManager.playerShadows[i].position;

            if (PositionIsWithinRange(detectionRange,shadowPosition) && PositionIsWithinFOV(shadowPosition)) {

                float sqDist = (shadowPosition - position).sqrMagnitude;

                if (closestSqDist < 0 || sqDist < closestSqDist) {
                    result = PlayerHistoryManager.playerShadows[i].transform;
                    closestSqDist = sqDist;
                }

            }
        }

        return result;
    }


    private bool LookingAtTarget()
    {
        return Mathf.Abs(Mathf.DeltaAngle(angle,targetAngle)) < 0.5f;
    }

    public bool HasDirectLineOFSight(Vector2 _pos1, Vector2 _pos2, float _radius) {
        float _magnitude = Mathf.Sqrt(Vector2.SqrMagnitude(_pos2 - _pos1));
        if (_radius <= 0) return !Physics2D.Raycast(_pos1, _pos2 - _pos1, _magnitude, LayerMask.GetMask("Wall"));
        else return !(Physics2D.Raycast(_pos1 + Vector2.up * _radius, _pos2 - _pos1, _magnitude, LayerMask.GetMask("Wall")) || Physics2D.Raycast(_pos1 - Vector2.up * _radius, _pos2 - _pos1, _magnitude, LayerMask.GetMask("Wall")) || Physics2D.Raycast(_pos1 + Vector2.left * _radius, _pos2 - _pos1, _magnitude, LayerMask.GetMask("Wall")) || Physics2D.Raycast(_pos1 + Vector2.right * _radius, _pos2 - _pos1, _magnitude, LayerMask.GetMask("Wall")));
    }

    private Vector2Int GetIndexLocation(Vector2 _worldPos)
    {
        return RoundToVector2Int((_worldPos - Pathfinder.mapOrigin) / Pathfinder.mapScale);
    }

    
    bool PositionIsWithinRange (float _range, Vector2 _position) {
        return (position - _position).magnitude <= _range * Pathfinder.mapScale;
    }

    private bool PositionIsWithinFOV (Vector2 _position) {

        Vector2 delta = _position - position;
        float deltaAngle = Mathf.Rad2Deg * Mathf.Atan2(delta.y,delta.x);

        if (Mathf.Abs(Mathf.DeltaAngle(deltaAngle,angle)) > fieldOfViewAngle) return false;

        // Debug.DrawLine(this.transform.position, _other.transform.position, Color.yellow);

        return HasDirectLineOFSight(position,_position,enemyMinDistanceFromWall);

    }

    private void EnemyCuriosity(bool value)
    {
        switch (value)
        {
            case true:
                {
                    //!!
                    exclamationMark.sprite = enemyCuriosityLevel[0];
                    exclamationMark.enabled = true;
                    break;
                }
            case false:
                {
                    //??
                    exclamationMark.sprite = enemyCuriosityLevel[1];
                    exclamationMark.enabled = true;
                    break;
                }
        }
    }

}
