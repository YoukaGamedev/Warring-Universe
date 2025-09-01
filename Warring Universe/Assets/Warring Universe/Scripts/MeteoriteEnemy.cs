using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteoriteEnemy : MonoBehaviour {

int MeteorDmg;
public float distToFire;
int AddScore;
public ShipController Ship;
public ShipEnemy Enemy;
public Mine Mine;
public bool isDead = false;
public SoundManager sm;
public GameObject[] Bonus;
int NumberSelectShip;
int HealthShipBoom;
int BangMeteorites;

	void Start () {
		HealthShipBoom = PlayerPrefs.GetInt("ShipHealthShip",250);
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip",1);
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
		MeteorDmg = (HealthShipBoom/2);
		AddScore = (HealthShipBoom/2);
	}

	void Boom() {
		BangMeteorites = PlayerPrefs.GetInt("BangMeteorites",0);
		BangMeteorites++;
		PlayerPrefs.GetInt("BangMeteorites",BangMeteorites);
		isDead = true;
		Destroy(gameObject);
		sm.PlaySound(0);
		Ship.AddScore(AddScore);
		SpawnSurprise();
	}

	void SpawnSurprise() {
		GameObject b = Bonus[Random.Range(0,Bonus.Length)];
		GameObject c = Instantiate(b,transform.position,Quaternion.identity) as GameObject;
	}

	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("shipB")) {
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("shipR")) {
			Destroy(coll.gameObject);
			Boom();
		}
		if(coll.gameObject.CompareTag("enemyR")) {
			Destroy(coll.gameObject);
			Destroy(gameObject);
		}
		if(coll.gameObject.CompareTag("Ship")) {
			Ship.Damage(MeteorDmg);
			Destroy(gameObject);
			Boom();
		}
		if(coll.gameObject.CompareTag("Enemy")) {
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("mine")) {
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
	}
}
