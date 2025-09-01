using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyGenerMiniMeteo : MonoBehaviour {

public GameObject[] Enemys;
public ShipController Ship;
public GameObject Hawk;
public GameObject Osprey; 
public GameObject Eagle; 
public GameObject Falcon; 
public float minSpeed;
public float maxSpeed;
public int SpawnEnemy;
float minDelay;
float maxDelay;
public float minY;
public float maxY;
public int NumberSelectShip;
float SpeedShootShipPlayer;
// Other
int RandomSpawn;

void Start () {
		SpeedShootShipPlayer = PlayerPrefs.GetFloat("ShipSpeedShoot",1f);
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip", 1);
		if(NumberSelectShip == 1) {
			Ship = Hawk.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 2) {
			Ship = Osprey.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 3) {
			Ship = Eagle.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 4) {
			Ship = Falcon.GetComponent<ShipController>();
		}
		
		minDelay = 0.7f + SpeedShootShipPlayer;
		maxDelay = 1.2f + SpeedShootShipPlayer;

		Enemys[SpawnEnemy].GetComponent<MoveObject>().Speed = Random.Range(minSpeed,maxSpeed);

		StartCoroutine(Spawn());
}

void Repeat() {
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip", 1);
		if(NumberSelectShip == 1) {
			Ship = Hawk.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 2) {
			Ship = Osprey.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 3) {
			Ship = Eagle.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 4) {
			Ship = Falcon.GetComponent<ShipController>();
		}
		
		Enemys[SpawnEnemy].GetComponent<MoveObject>().Speed = Random.Range(minSpeed,maxSpeed);

		StartCoroutine(Spawn()); 
}

IEnumerator Spawn() {
		yield return new WaitForSeconds(Random.Range(minDelay,maxDelay));
		RandomSpawn = Random.Range(0,100);
		if(RandomSpawn < 25) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(minY,-1));
		GameObject e = Instantiate(Enemys[Random.Range(SpawnEnemy,SpawnEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 26 && RandomSpawn < 50) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(-3,0.5f));
		GameObject e = Instantiate(Enemys[Random.Range(SpawnEnemy,SpawnEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 51 && RandomSpawn < 75) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(-0.5f,3));
		GameObject e = Instantiate(Enemys[Random.Range(SpawnEnemy,SpawnEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 76) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(1,maxY));
		GameObject e = Instantiate(Enemys[Random.Range(SpawnEnemy,SpawnEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		Repeat();
}

}