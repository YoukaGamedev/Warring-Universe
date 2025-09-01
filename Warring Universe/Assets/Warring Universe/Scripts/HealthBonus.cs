using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBonus : MonoBehaviour {

	public int HealthBonusX;
	public float DistanceResources;
	public float DistancePick;
	float Speed;
	public ShipController Ship;
	public SoundManager sm;
	int NumberSelectShip;

	void Start () {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		DistanceResources = PlayerPrefs.GetFloat("ShipDistanceBonus", 0);
		Speed = 3.85f;
		HealthBonusX = PlayerPrefs.GetInt("ShipHealthBonus", 10);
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
		if (Ship.HealthShip <= 0) {
			Destroy(gameObject);
		}
	}

	void OnCollisionEnter2D (Collision2D coll) {
		if(coll.gameObject.CompareTag("Ship")) {
		Destroy(gameObject);
		Ship.HealthCount.text = Ship.HealthShip.ToString();
		sm.PlaySound(5);
			if(Ship.HealthShip < Ship.HealthShipMax) {
				Ship.HealthShip += HealthBonusX;
			if (Ship.HealthShip > Ship.HealthShipMax) {
				Ship.HealthShip = Ship.HealthShipMax;
				}	
			}
		}
	}
}
