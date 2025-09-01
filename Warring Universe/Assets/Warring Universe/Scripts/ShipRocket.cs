using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipRocket : MonoBehaviour {

	public SoundManager sm;
	int HealthRocket;

	void Start() {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		HealthRocket = PlayerPrefs.GetInt("ShipHealthRocket", 1);
	}

	public void Damage(int Dmg) {
		HealthRocket -= Dmg;
		if(HealthRocket < 0) {
			HealthRocket = 0;
			Destroy(gameObject);
			sm.PlaySound(0);
		}
	}

	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("enemyB")) {
			Damage(1);
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("enemyR")) {
			Destroy(gameObject);
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("GameZoneOn")) {
			transform.position = new Vector2(20,0);
		}
	}
}
