using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRocket : MonoBehaviour {

	public SoundManager sm;
	// Player Ship
	public ShipController Ship;
	int NumberSelectShip;
	public int DamageRocket;

	void Start() {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		// Search Ship Player
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip", 1);
		if(Time.timeScale == 1f) {
		if(NumberSelectShip == 1) {
			Ship = GameObject.Find("Hawk").GetComponent<ShipController>();
		}
		if(NumberSelectShip == 2) {
			Ship = GameObject.Find("Osprey").GetComponent<ShipController>();
		}
		if(NumberSelectShip == 3) {
			Ship = GameObject.Find("Eagle").GetComponent<ShipController>();
		}
		if(NumberSelectShip == 4) {
			Ship = GameObject.Find("Falcon").GetComponent<ShipController>();
		}
		}
	}

	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("mine")) {
			Destroy(gameObject);
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("enemyMet")) {
			Destroy(gameObject);
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("shipB")) {
			Destroy(gameObject);
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("shipR")) {
			Destroy(gameObject);
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("Ship")) {
			Ship.Damage(DamageRocket);
			Destroy(gameObject);
			sm.PlaySound(0);
		}
	}
}
