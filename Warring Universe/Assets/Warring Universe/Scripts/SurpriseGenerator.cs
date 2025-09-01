using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurpriseGenerator : MonoBehaviour {

	public GameObject[] Surprise;
	public float minDelay;
	public float maxDelay;
	public float minY;
	public float maxY;

	void Start () {
		StartCoroutine(Spawn());
	}

	void Repeat() {
		StartCoroutine(Spawn());
	}

	IEnumerator Spawn() {
		yield return new WaitForSeconds(Random.Range(minDelay,maxDelay));
		Vector2 pos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		GameObject e = Instantiate(Surprise[Random.Range(0,Surprise.Length)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		Repeat();
	}
}
