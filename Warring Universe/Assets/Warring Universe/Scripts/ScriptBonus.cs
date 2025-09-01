using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptBonus : MonoBehaviour {

	public int Health;
	public GameObject[] Bonuses;
	public bool isDead = false;
	public SoundManager sm;

	void Start() {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
	}
	void Update() {
		if(Health == 0 && !isDead) {
			Boom();
		}
	}


	void Boom() {
		isDead = true;
		GameObject bonus = Bonuses[Random.Range(0,Bonuses.Length)];
		GameObject b = Instantiate(bonus,transform.position,transform.rotation) as GameObject;
		Destroy(gameObject);
		sm.PlaySound(0);
	}
	
	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("shipB")) {
			Health--;
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("shipR")) {
			Health = 0;
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("enemyB")) {
			Health--;
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
	}
}
