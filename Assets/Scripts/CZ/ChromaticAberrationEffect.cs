using UnityEngine;
using System.Collections;

public class ChromaticAberrationEffect : MonoBehaviour {

	public Shader shader;

	public float mainIntensity;

	public Range intensity;
	public Range duration;

	private float currentIntensity;
	private Vector2 unit;
	private float currentDuration;

	private float t;

	private Material material;

	void Awake () {

		material = new Material(shader);

	}

	void Update () {

		t += Time.deltaTime / currentDuration;

		if (t >= 1) {

			t = 0;
			currentDuration = duration.Get(Random.value);
			currentIntensity = intensity.Get(Random.value) * mainIntensity;

			bool mode = Random.value > 0.5f;
			int index = Random.Range(0,3);

			int[] result = new int[3];

			result[index] = 1;
			result[(index + ( mode ? 1 : 2 ) ) % 3] = -1;
			result[(index + ( mode ? 2 : 1 ) ) % 3] = Random.Range(-1,2);

			material.SetFloat("_redAberrationDirection",result[0]);
			material.SetFloat("_greenAberrationDirection",result[1]);
			material.SetFloat("_blueAberrationDirection",result[2]);

            float rad = Random.value * 2 * Mathf.PI;
            unit = new Vector2(Mathf.Cos(rad),Mathf.Sin(rad));

		}

	}

	void OnRenderImage (RenderTexture sourceTexture, RenderTexture destTexture) {

		Vector2 offset = unit * currentIntensity * Mathf.PingPong(t,0.5f);

		material.SetFloat("_AberrationOffsetX",offset.x);
		material.SetFloat("_AberrationOffsetY",offset.y);

		Graphics.Blit(sourceTexture, destTexture, material);



	}

}