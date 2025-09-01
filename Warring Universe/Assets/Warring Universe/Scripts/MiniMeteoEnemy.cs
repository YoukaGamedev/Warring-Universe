using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMeteoEnemy : MonoBehaviour {

public int Health;
public int MeteorDmg;
int AddScore;
public ShipController Ship;
public bool isDead = false;
public SoundManager sm;
public GameObject[] Bonus;
int NumberSelectShip;
int KillsEnemy;
int RandomniySurp;

void Start () {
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
		AddScore = MeteorDmg*2;
		RandomniySurp = Random.Range(0,100);
}

void Update() {
		if(Health == 0) {
			Boom();
		}
}

void Boom() {
		isDead = true;
		Destroy(gameObject);
		sm.PlaySound(0);
		Ship.AddScore(AddScore);
		KillsEnemy = PlayerPrefs.GetInt("KillsEnemy",0);
		KillsEnemy++;
		PlayerPrefs.SetInt("KillsEnemy",KillsEnemy);
		if(RandomniySurp < 50) {
			SpawnSurprise();
		}
		
}

void Damage(int dmg) {
		Health -= dmg;
		if(Health <= 0) {
			Health = 0;
		}
}

void SpawnSurprise() {
		GameObject b = Bonus[Random.Range(0,Bonus.Length)];
		GameObject c = Instantiate(b,transform.position,Quaternion.identity) as GameObject;
}

void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("shipB")) {
			Destroy(coll.gameObject);
			Damage(Ship.DamageBullet);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("shipR")) {
			Destroy(coll.gameObject);
			Damage(Ship.DamageRocket);
		}
		if(coll.gameObject.CompareTag("Ship")) {
			Ship.Damage(MeteorDmg);
			Boom();
		}
}

}
