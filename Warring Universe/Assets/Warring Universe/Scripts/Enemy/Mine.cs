using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mine : MonoBehaviour {

	public int Health;
	public int minMineDmg;
	public int maxMineDmg; 
	public int AddScore;
	public GameObject[] Bonus;
	public float Speed;
	public float distToActive;
	public float distToFire;
	public bool isDead = false;
	public ShipController Ship;
	public SoundManager sm;
	int NumberSelectShip;
	public string BorR1;
	public string BorR2;
	public EnemyBullet BulletPew;
	public EnemyRocket RocketPew;
	// Random Bonus or Bullet (Rocket)
	public GameObject[] BorR;
	int Randomnik;
	public int RandomnikChance;
	public MoveObject GameZone;
	public int OnOffFunction;
	int KillsEnemy;

	void Start () {
		AddScore = minMineDmg*2;
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip", 1);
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
		if(BorR1 == "B" && BorR2 == "B") {
		BulletPew = BorR[0].GetComponent<EnemyBullet>();
		}
		if(BorR1 == "B" && BorR2 == "R") {
		BulletPew = BorR[0].GetComponent<EnemyBullet>();
		RocketPew = BorR[1].GetComponent<EnemyRocket>();
		}
		if(BorR1 == "R" && BorR2 == "R") {
		RocketPew = BorR[0].GetComponent<EnemyRocket>();
		}
	}

	void Update () {
		if(Time.timeScale == 1f) {
		if(Vector2.Distance(transform.position,Ship.transform.position) <= distToActive) {
			transform.position = Vector2.MoveTowards(transform.position,Ship.transform.position,Speed*Time.deltaTime);
		}
		if(Vector2.Distance(transform.position,Ship.transform.position) <= distToFire) {
			Ship.GetComponent<ShipController>().Damage(Random.Range(minMineDmg,maxMineDmg));
			Destroy(gameObject);
			SpawnSurprise();
			Ship.GetComponent<ShipController>().AddScore(AddScore);
			sm.PlaySound(0);
		}
		}
		if(Health <= 0 && !isDead) {
			Boom();
		}
	}

	void Boom() {
		KillsEnemy = PlayerPrefs.GetInt("KillsEnemy",0);
		KillsEnemy++;
		PlayerPrefs.SetInt("KillsEnemy",KillsEnemy);
		isDead = true;
		Destroy(gameObject);
		sm.PlaySound(0);
		Ship.GetComponent<ShipController>().AddScore(AddScore);
		SpawnSurprise();
	}

	public void Damage(int Dmg) {
		Health -= Dmg;
		if(Health < 0) {
			Health = 0;
		}
	}
		void SpawnSurprise() {
		if(BorR1 == "B" && BorR2 == "B") {
		BulletPew.DamageBullet = Random.Range(minMineDmg,maxMineDmg);
		}
		if(BorR1 == "B" && BorR2 == "R") {
		BulletPew.DamageBullet = Random.Range(minMineDmg,maxMineDmg);
		RocketPew.DamageRocket = Random.Range(minMineDmg,maxMineDmg);
		}
		if(BorR1 == "R" && BorR2 == "R") {
		RocketPew.DamageRocket = Random.Range(minMineDmg,maxMineDmg);
		}
		Randomnik = Random.Range(0,100);
		if(Randomnik < RandomnikChance) {
		GameObject r = BorR[Random.Range(0,BorR.Length)];
		GameObject g = Instantiate(r,transform.position,Quaternion.identity) as GameObject;
		}
		if(Randomnik >= RandomnikChance) {
		GameObject b = Bonus[Random.Range(0,Bonus.Length)];
		GameObject c = Instantiate(b,transform.position,Quaternion.identity) as GameObject;
		}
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
			sm.PlaySound(0);
		}
		if(coll.gameObject.CompareTag("enemyB")) {
			Destroy(coll.gameObject);
			sm.PlaySound(0);
		}
	}
}
