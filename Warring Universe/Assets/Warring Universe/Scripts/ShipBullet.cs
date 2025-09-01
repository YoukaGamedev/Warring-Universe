using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipBullet : MonoBehaviour {

	public SoundManager sm;
	public int DamageBullet;

	void Start() {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
	}

	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("enemyB")) {
			Destroy(coll.gameObject);
			Destroy(gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("enemyR")) {
			Destroy(coll.gameObject);
			Destroy(gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("GameZoneOn")) {
			transform.position = new Vector2(20,0);
		}
	}
}
