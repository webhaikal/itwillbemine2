using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour {

    public bool inPool;
    public static List<Projectile> pool = new List<Projectile>();
    public static List<Projectile> all = new List<Projectile>();
    // Projectile p = Projectile.GetFromPool(projectilePrefab);
    // p.Initialize(...);
    public static Projectile GetFromPool (GameObject fallback) {

        Projectile result;

        if (pool.Count > 0) {
            result = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
        } else {
            result = Instantiate(fallback).GetComponent<Projectile>();
            all.Add(result);
        }

        return result;
    }

    [Header("Movement")]

    public float speed;
    public float length;
    public float width;

    public Vector2 basePosition;

	Vector2 unit;
	float angle;
	LayerMask mask;

    float distanceTravelled;
    float damage;
    bool hasHit;

	[Header("Particles")]

	public int particleCount;
	public GameObject particlePrefab;
	public float particleAngleSpread;

	public Range particleDuration;
	public Range particleLength;
	public float particleWidth;
	public Range particleSpeed;

	[Header("SFX")]
	public GameObject audioPrefab;
	public AudioClip hitClip;
	public float hitVolume;

    new Transform transform;
    new SpriteRenderer renderer;
    Color color;

    // Use this for initialization
    public void Initialize (Vector3 _position, float _angle, float _damage, Color _color, LayerMask _mask) {

		inPool = false;

		angle = _angle;
        unit = RadianToVector2(angle * Mathf.Deg2Rad);

        basePosition = _position;

        if (renderer == null) renderer = GetComponent<SpriteRenderer>();
        color = _color;
		renderer.color = color;
        renderer.enabled = true;

        if (transform == null) transform = GetComponent<Transform>();
        transform.position = basePosition;
        transform.localScale = new Vector3(Mathf.Min(length,distanceTravelled),width,1f);
		transform.eulerAngles = new Vector3(0,0,angle);

		mask = _mask;

        distanceTravelled = 0;

        damage = _damage;

        hasHit = false;

    }
	
	// Update is called once per frame
	void Update () {

        if (inPool) return;
        float dt = Time.deltaTime;

        if (hasHit) {

            distanceTravelled -= speed * dt;

            if (distanceTravelled <= 0) {

                inPool = true;
                pool.Add(this);

                renderer.enabled = false;

            } else {

                transform.localScale = new Vector3(distanceTravelled,width,1f);
                transform.position = basePosition - unit * (distanceTravelled / 2f);

            }

            return;

        }

        Vector2 oldPosition = basePosition + unit * distanceTravelled;

        distanceTravelled += speed * dt;
        Vector2 endPosition = basePosition + unit * distanceTravelled;

        float actualLength = Mathf.Min(length,distanceTravelled);
        transform.localScale = new Vector3(actualLength,width,1f);
        transform.position = basePosition + unit * (distanceTravelled - actualLength / 2f);

        RaycastHit2D hit = Physics2D.Linecast(oldPosition,endPosition,mask);

        if (hit) {

            basePosition = hit.point;
            distanceTravelled = actualLength;

            for (int i = 0; i < particleCount; i++) {

                Particle.GetFromPool(particlePrefab).Initialize(basePosition,
                                                                180 + angle + Random.Range(-particleAngleSpread,particleAngleSpread),
                                                                particleDuration.Get(Random.value),particleLength.Get(Random.value),
                                                                particleWidth,particleSpeed.Get(Random.value),color,true);

            }

            AudioClipPlayer.Play(hitClip,1f,hitVolume,basePosition,audioPrefab);

            if (hit.collider.CompareTag("Player")) {

                // hit.collider.GetComponent<PlayerController>().Kill();
                hit.collider.GetComponent<PlayerController>().gameManager.I_playerStats.DamagePlayer(10);
            }

            if (hit.collider.CompareTag("PlayerShadow")) {

                // hit.collider.GetComponent<PlayerController>().Kill();
                hit.collider.GetComponent<PlayerShadowController>().Damage(10);
            }

            hasHit = true;

		}
		
	}

	Vector2 RadianToVector2 (float radian) {

		return new Vector2(Mathf.Cos(radian),Mathf.Sin(radian));

	}

    public static void PoolAll()
    {
        for (int i = 0; i < all.Count; i++)
        {
            if (!all[i].inPool)
            {
                all[i].inPool = true;
                pool.Add(all[i]);

                all[i].renderer.enabled = false;
            }
        }
    }

}
