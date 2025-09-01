using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketBonus : MonoBehaviour {

	public int minRocket;
	public int maxRocket;
	public float DistanceResources;
	public float DistancePick;
	float Speed;
	public ShipController Ship;
	public ShipEnemy Enemy;
	public SoundManager sm;
	int NumberSelectShip;
	int RocketPlusikBonusom;
	int NumberColorOutlineMenu;
	int Score;
	int RocketB = 1;

	void Start () {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		NumberColorOutlineMenu = PlayerPrefs.GetInt("SaveSelectedShipMenu", 1);
		DistanceResources = PlayerPrefs.GetFloat("ShipDistanceBonus", 0);
		Speed = 3.85f;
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

		RocketPlusikBonusom = 1;
		Score = 200000;
	}

	void Update() {
		if(Time.timeScale == 1f && DistanceResources > 0) {
		if(Vector2.Distance(transform.position,Ship.transform.position) <= DistanceResources) {
			transform.position = Vector2.MoveTowards(transform.position,Ship.transform.position,Speed*Time.deltaTime);
		}
		if(Vector2.Distance(transform.position,Ship.transform.position) <= DistancePick) {
			Ship.GetComponent<ShipController>();
		}
		}
		if(Ship.ScoreC >= Score && Ship.HealthShip > 0) {
			RocketB += RocketPlusikBonusom;
			Score += 100000;
		}
		if (Ship.HealthShip <= 0) {
		Destroy(gameObject);
		}
	}

	void OnCollisionEnter2D (Collision2D coll) {
		if(coll.gameObject.CompareTag("Ship")) {
		Destroy(gameObject);
		Ship.RocketC+=RocketB;
		Ship.RocketCount.text = Ship.RocketC.ToString();
		sm.PlaySound(6);
		}
	}
}
