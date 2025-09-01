using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour {

public GameObject PlayZone;
public GameObject GeneratorMES;
public float DestroyLinePlus;
public float DestroyLineMinus;
float DestroyLine = 0.25f;

	void Start () {
		PlayZone = GameObject.Find("PlayZone");
		DestroyLinePlus = PlayerPrefs.GetFloat("DestroyLinePlus", 10.5f);
		DestroyLineMinus = PlayerPrefs.GetFloat("DestroyLineMinus", -10.5f);
		DestroyLinePlus += 0.01f;
		DestroyLineMinus -= 0.01f;
	}
	
	void Update () {
		if(transform.position.x > DestroyLinePlus) {
				Destroy(gameObject);
		}
		if(transform.position.x < DestroyLineMinus) {
				Destroy(gameObject);
			}
	}
}
