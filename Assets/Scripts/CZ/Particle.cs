using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Particle : MonoBehaviour {

	public static List<Particle> pool = new List<Particle>();
	public bool inPool;

	public static Particle GetFromPool (GameObject fallback) {

		Particle result;

		if (pool.Count > 0) {
			result = pool[pool.Count - 1];
			pool.RemoveAt(pool.Count - 1);
		} else {
			result = ((GameObject)Instantiate(fallback)).GetComponent<Particle>();
		}

		return result;

	}

	public float increment;
	public float life;

	public float length;
	public float width;

	public Vector3 velocity;

	public SpriteRenderer _renderer;

	public void Initialize (Vector3 _position, float _angle, float _duration, float _length, float _width, float _speed, Color color, bool offset) {

		inPool = false;
		life = 1;

		length = _length;
		width = _width;

		Vector3 unit = RadianToVector3(_angle * Mathf.Deg2Rad); 
		velocity = unit * _speed;

		if (offset) {
			transform.position = _position + (unit * (length/2));
		} else {
			transform.position = _position;
		}

		transform.eulerAngles = new Vector3(0,0,_angle);
		increment = 1/_duration;

		transform.localScale = new Vector3(length,width,1);

		if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
		_renderer.enabled = true;
		_renderer.color = color;

	}

	void Update () {

		if (!inPool) {

			life -= increment * Time.deltaTime;
			transform.localScale = new Vector3(length * life,width * life,1);
			transform.position += velocity * Time.deltaTime;

			if (life <= 0) {
				
				pool.Add(this);
				inPool = true;

				_renderer.enabled = false;

			}

		}

	}

	Vector3 RadianToVector3 (float radian) {
		return new Vector3(Mathf.Cos(radian),Mathf.Sin(radian));
	}

}
