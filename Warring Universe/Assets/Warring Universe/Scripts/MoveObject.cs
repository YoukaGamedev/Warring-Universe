using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObject : MonoBehaviour {

public GameObject PlayZone;
public float Speed;
public Vector2 Dir;
public GameObject fx;
public int Collider;
private bool isQuit;
public float DestroyLinePlus;
public float DestroyLineMinus;
float DestroyLine = 0.25f;

	void Start() {
		PlayZone = GameObject.Find("PlayZone");
		DestroyLinePlus = PlayerPrefs.GetFloat("DestroyLinePlus", 12);
		DestroyLineMinus = PlayerPrefs.GetFloat("DestroyLineMinus", -12);
		DestroyLine	+= DestroyLinePlus;
	}

	void Update () {
		transform.Translate(Dir*Speed*Time.deltaTime,Space.World);
	}

	void OnApplicationQuit() {
		isQuit = true;
	}

	void OnDestroy() {
		if(transform.position.x < DestroyLinePlus && transform.position.x > DestroyLineMinus) {
		if(!isQuit && Time.timeScale == 1) {
		GameObject p = Instantiate(fx,transform.position,Quaternion.identity) as GameObject;
		p.GetComponent<ParticleSystem>().Play();
		Destroy(p,p.GetComponent<ParticleSystem>().duration);
		}
		}
		if(transform.position.x > DestroyLine && transform.position.x < DestroyLineMinus) {
		if(!isQuit && Time.timeScale == 1) {
		Destroy(gameObject);
		}
		}
	}

}
