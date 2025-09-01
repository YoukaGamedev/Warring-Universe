using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyGenerator : MonoBehaviour {

public GameObject[] Enemys;
public ShipController Ship;
public GameObject Hawk;
public GameObject Osprey; 
public GameObject Eagle; 
public GameObject Falcon; 
public int minRandomEnemy;
public int maxRandomEnemy;
float minDelay;
float maxDelay;
public float minY;
public float maxY;
int Score;
public int NumberSelectShip;
public float DestroyLinePlus;
public float DestroyLineMinus;
float SpeedShootShipPlayer;
float minDelaySpeed;
float maxDelaySpeed;
float OnFire;
float OffFire;
int PlusScore;
public Text LevelName;
//public Text LevelTEXT;
int LVLNum;
int LVLPlus;
int CoinsBonus;
public Text CoinsBonusLVLText;
public EnemyGenerMiniMeteo GenerMeteo;
public GameObject GenerMiniMeteo;
// Other
int RandomSpawn;
public Animation CoinsBonusBar;
public GameObject CoinsBonusBarOn;
public SoundManager sm;

void Start () {
		Score = 100;
		LVLNum = PlayerPrefs.GetInt("LVLs",1);
		LVLPlus = 1;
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
		
		minRandomEnemy = 0;
		maxRandomEnemy = 0;
		minDelay = 0.7f + SpeedShootShipPlayer;
		maxDelay = 1.2f + SpeedShootShipPlayer;

		DestroyLinePlus = PlayerPrefs.GetFloat("DestroyLinePlus", 10.5f);
		GameObject.Find("GeneratorMES").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorMiniMeteo").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		OnFire = DestroyLinePlus - 1.6f;
		GameObject.Find("GameZoneOn").GetComponent<Transform>().position = new Vector2(OnFire,0);
		DestroyLineMinus = PlayerPrefs.GetFloat("DestroyLineMinus", -10.5f);
		OffFire = DestroyLineMinus + 1.5f;
		GameObject.Find("GameZoneOff").GetComponent<Transform>().position = new Vector2(OffFire,0);
		
		ColorStuff(0); // Purple Stuff
		CoinsBonusBarOn.SetActive(false);
		CoinsBonus = 0;
		PlusScore = 200;
		LevelName.text = "LEVEL 1";
		GenerMiniMeteo.SetActive(true);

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
		// Game Play Start
		// 1
		if(Ship.ScoreC >= Score && maxRandomEnemy <= 6) {
			GenerMeteo.SpawnEnemy = 0;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 200;
			CoinsBonus += 10;
			CoinsBonusBarOn.SetActive(true);
			if(Ship.ScoreC > 0) {
				Ship.CoinsC += CoinsBonus;
				CoinsBonusBar.Play();
				sm.PlaySound(4);
			} 
		}
		// 2
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 7 && maxRandomEnemy <= 13) {
			GenerMeteo.SpawnEnemy = 1;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 400;
			CoinsBonus += 20;
			CoinsBonusBar.Play();
			Ship.CoinsC += CoinsBonus;
			sm.PlaySound(4);
		}
		// 3
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 14 && maxRandomEnemy <= 20) {
			GenerMeteo.SpawnEnemy = 2;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 600;
			CoinsBonus += 30;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// 4
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 21 && maxRandomEnemy <= 27) {
			GenerMeteo.SpawnEnemy = 3;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 800;
			CoinsBonus += 40;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// 5
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 28 && maxRandomEnemy <= 34) {
			GenerMeteo.SpawnEnemy = 4;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 1000;
			CoinsBonus += 50;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// 6
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 35 && maxRandomEnemy <= 41) {
			GenerMeteo.SpawnEnemy = 5;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 1200;
			CoinsBonus += 100;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
			ColorStuff(1); // Purple - Pink Stuff
		}
		// 7
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 42 && maxRandomEnemy <= 48) {
			GenerMeteo.SpawnEnemy = 6;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 2400;
			CoinsBonus += 200;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
			ColorStuff(2); // Pink Stuff
		}
		// 8
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 49 && maxRandomEnemy <= 55) {
			GenerMeteo.SpawnEnemy = 7;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 3600;
			CoinsBonus += 300;
			sm.PlaySound(4);
			CoinsBonusBar.Play();
		}
		// 9
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 56 && maxRandomEnemy <= 62) {
			GenerMeteo.SpawnEnemy = 8;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 4800;
			CoinsBonus += 400;
			sm.PlaySound(4);
			CoinsBonusBar.Play();
		}
		// 10
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 63 && maxRandomEnemy <= 69) {
			GenerMeteo.SpawnEnemy = 9;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 6000;
			CoinsBonus += 500;
			sm.PlaySound(4);
			CoinsBonusBar.Play();
		}
		// 11
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 70 && maxRandomEnemy <= 76) {
			GenerMeteo.SpawnEnemy = 10;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 12000;
			CoinsBonus += 1000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
			ColorStuff(3); // Pink - Red Stuff
		}
		// 12
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 77 && maxRandomEnemy <= 83) {
			GenerMeteo.SpawnEnemy = 11;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 18000;
			CoinsBonus += 2000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
			ColorStuff(4); // Red Stuff
		}
		// 13
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 84 && maxRandomEnemy <= 90) {
			GenerMeteo.SpawnEnemy = 12;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 24000;
			CoinsBonus += 3000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// 14
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 91 && maxRandomEnemy <= 97) {
			GenerMeteo.SpawnEnemy = 13;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 30000;
			CoinsBonus += 4000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// 15
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 98 && maxRandomEnemy < 99 && maxRandomEnemy <= 104) {
			GenerMeteo.SpawnEnemy = 14;
			minRandomEnemy++;
			maxRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 36000;
			CoinsBonus += 5000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		}
		// Endless Game
		if(Ship.ScoreC >= Score && maxRandomEnemy >= 99 && minRandomEnemy < 104 && maxRandomEnemy == 104) {
			GenerMiniMeteo.SetActive(false);
			minRandomEnemy++;
			LVLPlus++;
			Score += PlusScore;
			PlusScore += 72000;
			CoinsBonus += 10000;
			CoinsBonusBar.Play();
			sm.PlaySound(4);
		} 
		// Endless Game
		if(minRandomEnemy == 104 && maxRandomEnemy == 104) {
			LevelName.text = "ENDLESS GAME";
			CoinsBonusLVLText.text = "+ " + CoinsBonus;
		}  
		if(LVLNum < LVLPlus) {
			PlayerPrefs.SetInt("LVLs",LVLPlus);
			CoinsBonusLVLText.text = "+ " + CoinsBonus;
		}
		if(minRandomEnemy < 104 && maxRandomEnemy <= 104) {
			LevelName.text = "LEVEL " + LVLPlus;
			CoinsBonusLVLText.text = "+ " + CoinsBonus;
		}  
		if(minRandomEnemy == 104 && maxRandomEnemy == 104) {
			LevelName.text = "ENDLESS GAME";
			CoinsBonusLVLText.text = "+ " + CoinsBonus;
		} 
		StartCoroutine(Spawn()); 
}

void ColorStuff(int Colors) {
		//Colors Stuff
		if(Colors == 0) {
		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum1 = 0;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum1 = 0;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum1 = 0;

		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum2 = 0;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum2 = 0;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum2 = 0;
		}
		if(Colors == 1) {
		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum1 = 0;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum1 = 0;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum1 = 0;

		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum2 = 3;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum2 = 3;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum2 = 3;
		}
		if(Colors == 2) {
		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum1 = 3;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum1 = 3;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum1 = 3;

		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum2 = 3;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum2 = 3;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum2 = 3;
		}
		if(Colors == 3) {
		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum1 = 3;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum1 = 3;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum1 = 3;

		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum2 = 6;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum2 = 6;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum2 = 6;
		}
		if(Colors == 4) {
		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum1 = 6;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum1 = 6;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum1 = 6;

		GameObject.Find("GeneratorStar").GetComponent<StuffGenerator>().ColorNum2 = 6;
		GameObject.Find("GeneratorStars_Up").GetComponent<StuffGenerator>().ColorNum2 = 6;
		GameObject.Find("GeneratorStars_Down").GetComponent<StuffGenerator>().ColorNum2 = 6;
		}

}

IEnumerator Spawn() {
		yield return new WaitForSeconds(Random.Range(minDelay,maxDelay));
		RandomSpawn = Random.Range(0,100);
		if(RandomSpawn < 25) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(minY,-1));
		GameObject e = Instantiate(Enemys[Random.Range(minRandomEnemy,maxRandomEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 26 && RandomSpawn < 50) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(-3,0.5f));
		GameObject e = Instantiate(Enemys[Random.Range(minRandomEnemy,maxRandomEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 51 && RandomSpawn < 75) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(-0.5f,3));
		GameObject e = Instantiate(Enemys[Random.Range(minRandomEnemy,maxRandomEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		if(RandomSpawn > 76) {
		Vector2 pos = new Vector2(transform.position.x,Random.Range(1,maxY));
		GameObject e = Instantiate(Enemys[Random.Range(minRandomEnemy,maxRandomEnemy)],pos,Quaternion.identity) as GameObject;
		Vector2 Bonuspos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		}
		Repeat();
}

}