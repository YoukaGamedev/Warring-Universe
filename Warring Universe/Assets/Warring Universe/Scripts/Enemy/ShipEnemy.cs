using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipEnemy : MonoBehaviour {

// Main Parameters
public int EnemyHealth;
public int EnemyBulletDamage;
public int EnemyRocketDamage;
public int EnemyDamageShip;
// Parameters
public int AddScore;
public int RANDOM;
public float Interval;
float randomDelay;
public float ranDel1, ranDel2;
float shootDelay;
// Update Enemy - Image and Color
public int numBR;
public Sprite[] SkinEnemy;
public GameObject[] EnemyBullet;
public GameObject[] EnemyRocket;
public GameObject flameEnemy;
public Color[] flameColor;
// Guns
public EnemyBullet BulletPew;
public EnemyRocket RocketPew;
public int OnGunNumber1;
public int OnGunNumber2;
public int OnGunNumber3;
public bool shotP0 = false;
public Transform shootPoint0;
public bool shotP1 = false;
public Transform shootPoint1;
public bool shotP2 = false;
public Transform shootPoint2;
// Main
public SoundManager sm;
public ShipController Ship;
// BOOMs
public bool isDead = false;
public GameObject[] Bonus;
int NumberSelectShip;
int KillsEnemy;
float SpeedShoot;

	void Start () {
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip",1);
		SpeedShoot = PlayerPrefs.GetFloat("ShipSpeedShoot",1f);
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
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		UpdateEnemy(numBR);
		BulletPew = EnemyBullet[numBR].GetComponent<EnemyBullet>();
		RocketPew = EnemyRocket[numBR].GetComponent<EnemyRocket>();
		GetComponent<MoveObject>().Collider = 1;
		randomDelay = Random.Range(ranDel1, ranDel2);
		shootDelay = randomDelay*SpeedShoot;
		AddScore = EnemyBulletDamage*6;
		EnemyRocketDamage = EnemyBulletDamage*3;
		EnemyDamageShip = EnemyHealth/2;
	}

	void Update() {
		if(EnemyHealth == 0 && !isDead) {
			Boom();
		}
	}

	void Shoot() {
		BulletPew.DamageBullet = EnemyBulletDamage;
		GameObject Bullet = EnemyBullet[numBR];
		int Rd = Random.Range(1,100);
		if(Rd > RANDOM) {
		if(shotP0 == true) {
		GameObject b0 = Instantiate(Bullet,shootPoint0.position,Quaternion.identity) as GameObject; 
		}
		}
		if(shotP1 == true) {
		GameObject b1 = Instantiate(Bullet,shootPoint1.position,Quaternion.identity) as GameObject;
		}
		if(shotP2 == true) {
		GameObject b2 = Instantiate(Bullet,shootPoint2.position,Quaternion.identity) as GameObject; 
		}
		if(Rd <= RANDOM) {
		RocketPew.DamageRocket = EnemyRocketDamage;
		GameObject Rocket = EnemyRocket[numBR];
		GameObject r = Instantiate(Rocket,shootPoint0.position,Quaternion.identity) as GameObject;
		}
	}

	public void Damage(int Dmg) {
		EnemyHealth -= Dmg;
		if(EnemyHealth <= 0) {
			EnemyHealth = 0;
		}
	}

	void Boom() {
		KillsEnemy = PlayerPrefs.GetInt("KillsEnemy",0);
		KillsEnemy++;
		PlayerPrefs.SetInt("KillsEnemy",KillsEnemy);
		isDead = true;
		Destroy(gameObject);
		Ship.AddScore(AddScore);
		sm.PlaySound(0);
		SpawnSurprise();
	}

	void SpawnSurprise() {
		GameObject b = Bonus[Random.Range(0,Bonus.Length)];
		GameObject c = Instantiate(b,transform.position,Quaternion.identity) as GameObject;
	}

	public void UpdateEnemy(int numBRUP) {
		if(numBRUP == 0) {
			GetComponent<SpriteRenderer>().sprite = SkinEnemy[0];
			flameEnemy.GetComponent<ParticleSystem>().startColor = flameColor[0];
			numBR = 0;
			OnOffGun(OnGunNumber1);
		}
		if(numBRUP == 1) {
			GetComponent<SpriteRenderer>().sprite = SkinEnemy[1];
			flameEnemy.GetComponent<ParticleSystem>().startColor = flameColor[1];
			numBR = 1;
			OnOffGun(OnGunNumber2);
		}
		if(numBRUP == 2) {
			GetComponent<SpriteRenderer>().sprite = SkinEnemy[2];
			flameEnemy.GetComponent<ParticleSystem>().startColor = flameColor[2];
			numBR = 2;
			OnOffGun(OnGunNumber3);
		}
	}

	void OnCollisionEnter2D(Collision2D coll) {
		if(coll.gameObject.CompareTag("shipB")) {
			Damage(Ship.DamageBullet);
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("shipR")) {
			Damage(Ship.DamageRocket);
			Destroy(coll.gameObject);
			Ship.AddScore(AddScore);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("Ship")) {
			EnemyHealth = 0;
			Ship.Damage(EnemyDamageShip);
			Ship.AddScore(AddScore);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("enemyB")) {
			Destroy(coll.gameObject);
			sm.PlaySound(1);
		}
		if(coll.gameObject.CompareTag("enemyR")) {
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("GameZoneOn")) {
			InvokeRepeating("Shoot",0,shootDelay);
		}
		if(coll.gameObject.CompareTag("GameZoneOff")) {
			InvokeRepeating("Shoot",1000,1000);
		}
	}

	void OnOffGun(int gun) {
		if(gun == 1) {
			shotP0 = true;
			shotP1 = false;
			shotP2 = false;
		}
		if(gun == 2) {
			shotP0 = false;
			shotP1 = true;
			shotP2 = true;
		}
		if(gun == 3) {
			shotP0 = true;
			shotP1 = true;
			shotP2 = true;
		}
	}

}
