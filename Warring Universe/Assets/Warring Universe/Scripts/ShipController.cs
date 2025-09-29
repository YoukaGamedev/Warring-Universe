using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShipController : MonoBehaviour {

public Text HealthCount;
public Text ArmorPoint;
public Text ArmorCount;
public Text RocketCount;
public Text CoinsCount;
public Text ScoreCount;
public Text ScoreCountOver;
public string NameSkin1;
public string NameSkin2;
public string NameSkin3;
public Sprite[] SkinShip;
public GameObject[] Bullet;
public GameObject[] Rocket;
public GameObject flameShip;
public Color[] flameColor;
int ScoreShoot;
public int RocketC;
public int CoinsC;
int CoinsD;
public int ScoreC;
int ScoreSave;
public GameObject SM;
public SoundManager sm;
// Shoot Points
public bool shotP0 = false;
public Transform shootPoint0;
public bool shotP1 = false;
public Transform shootPoint1;
public bool shotP2 = false;
public Transform shootPoint2;
public bool isFire;
public bool isReadytoFire;
// Second Parameters
public float minY;
public float maxY;
public float minX;
public float maxX;
public bool isOver;
public GameObject GameOverMenu;
public GameObject BestScore;
public GameObject GeneratorMES;
public GameObject GeneratorMiniMeteo;
// public RewardedAdsPlay RewAds; // Death?
// Upgrade Parameters Ship
public int NumShip;
public string NameSelectedShipScript;
public int HealthShip;
public int HealthShipMax;
public float SpeedShip;
public int HealthRocket;
public float SpeedShoot;
public int DamageBullet;
public int DamageRocket;
public int PointArmor;
public int ArmorC;
public int ArmorOnShip;
public int PickCoinsPlus;
public int HealthBonus;
public float DistanceResources;
// Parameters Ship, Bullet and Rocket
public int numBR;
//public ShipEnemy Enemy;
public ShipEnemy Enemy;
// Off or On Fire and Armor Button
public GameObject ShootRocketBtn;
public GameObject UseArmorBtn;
public Color[] ColorsBtn;
// Double Coins Menu
public Text CoinsForGameCount;
int Connected;
int CoinsForGameC;
int MaxAds;
public GameObject DoubleCoinsMenu;
public GameObject DoubleCoinBtn;
public GameObject NeDoubleCoinBtn;
public GameObject DoubleNextBtn;
// Armor 
public GameObject ArmorPointer;
float TimerArmor;
public Text TimerArmorTXT;
public GameObject TimerArmorText;
public float TimerDouble;
public GPSPlay GPSPlay;
int ArmMax;
public PauseMenu PauseMenu;

void Start() {
		sm = SM.GetComponent<SoundManager>();
		MaxAds = PlayerPrefs.GetInt("MaximumWatchAds",0);
		Connected = PlayerPrefs.GetInt("Connected", 0);

		// Parameters Fly Ship
		minY = PlayerPrefs.GetFloat("minY_FlyShip",-3.2f);
		maxY = PlayerPrefs.GetFloat("maxY_FlyShip",3.2f);
		minX = PlayerPrefs.GetFloat("minX_FlyShip",-7.8f);
		maxX = PlayerPrefs.GetFloat("maxX_FlyShip",7.8f);

		NumShip = PlayerPrefs.GetInt("SelectedShip",1);
		NameSelectedShipScript = PlayerPrefs.GetString("NameSelectedShipScript","Hawk1");
		// Selected Ship
		if(NameSelectedShipScript == NameSkin1) {
			GetComponent<SpriteRenderer>().sprite = SkinShip[0];
			flameShip.GetComponent<ParticleSystem>().startColor = flameColor[0];
			numBR = 0;
			OnOffGun(1);
		}
		if(NameSelectedShipScript == NameSkin2) {
			GetComponent<SpriteRenderer>().sprite = SkinShip[1];
			flameShip.GetComponent<ParticleSystem>().startColor = flameColor[1];
			numBR = 1;
			OnOffGun(2);
		}
		if(NameSelectedShipScript == NameSkin3) {
			GetComponent<SpriteRenderer>().sprite = SkinShip[2];
			flameShip.GetComponent<ParticleSystem>().startColor = flameColor[2];
			numBR = 2;
			OnOffGun(3);
		}
		GeneratorMES.SetActive(true);
		GeneratorMiniMeteo.SetActive(true);
		ArmorOnShip = 0;
		// RewAds = GameObject.Find("Main Camera").GetComponent<RewardedAdsPlay>();
		isReadytoFire = true;
		isFire = false;
		
		// Loading Parameters
		HealthShip = PlayerPrefs.GetInt("ShipHealthShip",250);
		HealthShipMax = PlayerPrefs.GetInt("ShipHealthShip",250);
		SpeedShip = PlayerPrefs.GetFloat("ShipSpeedShip",2.55f);
		DamageBullet = PlayerPrefs.GetInt("ShipDamageBullet",25);
		SpeedShoot = PlayerPrefs.GetFloat("ShipSpeedShoot",1f);
		HealthRocket = PlayerPrefs.GetInt("ShipHealthRocket",1);
		DamageRocket = PlayerPrefs.GetInt("ShipDamageRocket",250);
		PointArmor = PlayerPrefs.GetInt("ShipPointArmor",25);
		HealthBonus = PlayerPrefs.GetInt("ShipHealthBonus",25);
		PickCoinsPlus = PlayerPrefs.GetInt("ShipCoinBonus",1);
		DistanceResources = PlayerPrefs.GetFloat("ShipDistanceBonus",0);

		ArmMax = HealthShipMax;

		ArmorC = PlayerPrefs.GetInt("Armor",0);
		HealthCount.text = HealthShip.ToString();
		ArmorPoint.text = ArmorOnShip.ToString();
		ArmorCount.text = ArmorC.ToString();
		CoinsC = PlayerPrefs.GetInt("Coins",0);
		CoinsD = PlayerPrefs.GetInt("Coins",0);
		CoinsCount.text = CoinsC.ToString();
		RocketC = PlayerPrefs.GetInt("Rocket",5);
		RocketCount.text = RocketC.ToString();
		ScoreSave = PlayerPrefs.GetInt("HighScore",0);
		ScoreCount.text = ScoreC.ToString();
		ScoreCountOver.text = ScoreC.ToString();

		if(ArmorC > 0) {
			UseArmorBtn.GetComponent<Image>().color = ColorsBtn[0];
		}
		if(ArmorC <= 0) {
			UseArmorBtn.GetComponent<Image>().color = ColorsBtn[1];
		}
		
		if(RocketC > 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[0];
		}
		if(RocketC <= 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[1];
		}
}

void Update() {
		HealthCount.text = HealthShip.ToString();
		ArmorPoint.text = ArmorOnShip.ToString();
		ArmorCount.text = ArmorC.ToString();
		CoinsCount.text = CoinsC.ToString();
		RocketCount.text = RocketC.ToString();
		ScoreCount.text = ScoreC.ToString();
		ScoreCountOver.text = ScoreC.ToString();

		// 🚀 GERAK PAKAI WASD
		float moveX = 0f;
		float moveY = 0f;

		if (Input.GetKey(KeyCode.W)) moveY = 1f;
		if (Input.GetKey(KeyCode.S)) moveY = -1f;
		if (Input.GetKey(KeyCode.A)) moveX = -1f;
		if (Input.GetKey(KeyCode.D)) moveX = 1f;

		Vector2 moveDir = new Vector2(moveX, moveY).normalized;
		transform.Translate(moveDir * SpeedShip * Time.deltaTime, Space.World);

    	Vector2 curPos = transform.localPosition;
    	curPos.y = Mathf.Clamp(curPos.y, minY, maxY);
    	curPos.x = Mathf.Clamp(curPos.x, minX, maxX);
    	transform.localPosition = curPos;

		// 🔫 SHOOT SAAT KLIK KIRI
    	if (Input.GetMouseButton(0) && isReadytoFire) {
        	isFire = true;
    	} else {
        	isFire = false;
    	}

		// 💣 ROCKET SAAT KLIK KANAN
    	if (Input.GetMouseButtonDown(1)) {
        RocketShoot();
    	}

		if(ArmorC > 0) {
		if(ArmorOnShip < ArmMax) {
			UseArmorBtn.GetComponent<Image>().color = ColorsBtn[0];
		}
		if(ArmorOnShip >= ArmMax) {
			UseArmorBtn.GetComponent<Image>().color = ColorsBtn[1];
		}
		}
		if(ArmorC <= 0) {
			UseArmorBtn.GetComponent<Image>().color = ColorsBtn[1];
		}

		if(RocketC > 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[0];
		}
		if(RocketC <= 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[1];
		}

		TimerArmorTXT.text = TimerArmor.ToString("F0");
		if(TimerArmor > 0) {
			TimerArm();
		}

		TimerDouble = PlayerPrefs.GetFloat("TimerDouble", 0);
		if(TimerDouble > 0) {
			TimerDoubleCoins();
		}

		if(isFire && isReadytoFire) {
			Shoot();
		}

		if(HealthShip <= 0 && !isOver) {
			DeathShip();
		}
}

void TimerDoubleCoins() {
		TimerDouble -= Time.deltaTime;
		PlayerPrefs.SetFloat("TimerDouble", TimerDouble);
}	

void DoubleCoins() {
		DoubleCoinBtn.SetActive(true);
		NeDoubleCoinBtn.SetActive(true);
		DoubleNextBtn.SetActive(false);
		Time.timeScale = 0.5f;
		GeneratorMES.SetActive(false);
		CoinsForGameC = CoinsC - CoinsD;
		PlayerPrefs.SetInt("CoinsForGame", CoinsForGameC);
		CoinsForGameCount.text = CoinsForGameC.ToString();
		Save();	
} 

public void NeDoubleBtn() {
		ScoreC = PlayerPrefs.GetInt("ScoreOver",0);
		HealthCount.text = HealthShip.ToString();
		ArmorPoint.text = ArmorOnShip.ToString();
		CoinsC = PlayerPrefs.GetInt("Coins",0);
		CoinsCount.text = CoinsC.ToString();
		RocketC = PlayerPrefs.GetInt("Rocket",5);
		RocketCount.text = RocketC.ToString();
		ScoreSave = PlayerPrefs.GetInt("HighScore",0);
		ScoreCount.text = ScoreC.ToString();
		ScoreCountOver.text = ScoreC.ToString();
		DoubleCoinsMenu.SetActive(false);
		GameOverMenu.SetActive(true);
		PauseMenu.TimeOkButton();
		if(ScoreSave >= ScoreC) {
			BestScore.SetActive(false);
		}
		if(ScoreSave <= ScoreC) {
			BestScore.SetActive(true);
		}
}

void GameOver() {
		ScoreC = PlayerPrefs.GetInt("ScoreOver",0);
		DoubleCoinsMenu.SetActive(false);
		ScoreCountOver.text = ScoreC.ToString();
		GeneratorMES.SetActive(false);
		GeneratorMiniMeteo.SetActive(false);
		isOver = true;
		GameOverMenu.SetActive(true);
		Time.timeScale = 0.5f;
		CoinsCount.text = CoinsC.ToString();
		Save();	
		if(ScoreSave >= ScoreC) {
			BestScore.SetActive(false);
		}
		if(ScoreSave <= ScoreC) {
			BestScore.SetActive(true);
		}
		ScoreManagerGINVO.Instance.SubmitPlayerScore(ScoreC);
}

void OnOffGun(int gun) {
	HealthRocket = PlayerPrefs.GetInt("ShipHealthRocket",1);
		if(gun == 1) {
			shotP0 = true;
			shotP1 = false;
			shotP2 = false;
			ScoreShoot = 1*HealthRocket;
		}
		if(gun == 2) {
			shotP0 = false;
			shotP1 = true;
			shotP2 = true;
			ScoreShoot = 2*HealthRocket;
		}
		if(gun == 3) {
			shotP0 = true;
			shotP1 = true;
			shotP2 = true;
			ScoreShoot = 3*HealthRocket;
		}
}

public void Move(Vector2 dir) {
		transform.Translate(dir*SpeedShip*Time.deltaTime,Space.World);
}

public void Shoot() {
		GameObject bullet = Bullet[numBR];
		if(shotP0 == true) {
		GameObject b0 = Instantiate(bullet,shootPoint0.position,Quaternion.identity) as GameObject; 
		StartCoroutine(ShootDelay());
		}
		if(shotP1 == true) {
		GameObject b1 = Instantiate(bullet,shootPoint1.position,Quaternion.identity) as GameObject;
		StartCoroutine(ShootDelay());
		}
		if(shotP2 == true) {
		GameObject b2 = Instantiate(bullet,shootPoint2.position,Quaternion.identity) as GameObject; 
		StartCoroutine(ShootDelay());
		}
		sm.PlaySound(3);
		AddScore(ScoreShoot);
}

public void RocketShoot() {
	if(RocketC>0) {
		GameObject R = Rocket[numBR];
		GameObject rocket = Instantiate(R,transform.position,Quaternion.identity) as GameObject;
		GameObject r = Instantiate(rocket,transform.position,Quaternion.identity) as GameObject;
		RocketC--;
		sm.PlaySound(2);
		AddScore(HealthRocket*50);
		if(RocketC > 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[0];
		}
		if(RocketC <= 0) {
			ShootRocketBtn.GetComponent<Image>().color = ColorsBtn[1];
			sm.PlaySound(8);
		}
	}
}

public void AddArmor() {
	if(ArmorC > 0 && TimerArmor <= 0 && ArmorOnShip < ArmMax) {
		ArmorOnShip += PointArmor;
		ArmorC--;
		sm.PlaySound(5);
		AddScore(PointArmor/10);
		TimerArmor = 5;
		TimerArm();
		if(ArmorOnShip >= ArmMax) {
			ArmorOnShip = ArmMax;
		}
		return;
	}
	ArmorCount.text = ArmorC.ToString();
}

void TimerArm() {
	if(TimerArmor > 0) {
		TimerArmorText.SetActive(true);
		TimerArmor -= Time.deltaTime;
		UseArmorBtn.GetComponent<Image>().color = ColorsBtn[1];
	}
	if(TimerArmor <= 0) {
		TimerArmorText.SetActive(false);
		UseArmorBtn.GetComponent<Image>().color = ColorsBtn[0];
	}
}	

IEnumerator ShootDelay() {
		isReadytoFire = false;
		yield return new WaitForSeconds(SpeedShoot);
		isReadytoFire = true;
}

public void Fire(bool fire) {
		isFire = fire;
}

public void Damage(int Dmg) {
		if(ArmorOnShip > 0) {
			ArmorOnShip -= Dmg;
		}
		if(ArmorOnShip <= 0) {
			HealthShip -= ArmorOnShip;
			ArmorOnShip = 0;
		}
		if(ArmorOnShip == 0) {
			HealthShip -= Dmg;
			if(HealthShip <= 0) {
			HealthShip = 0;
		}
		}
}

public void AddScore(int ScoreToAdd) {
		ScoreC += ScoreToAdd;
}

void DeathShip() {
	PlayerPrefs.SetInt("ScoreOver",ScoreC);
	sm.PlaySound(0);
	Destroy(gameObject);
	GPSPlay.StartAchivments();
	GeneratorMES.SetActive(false);
	GeneratorMiniMeteo.SetActive(false);
	TimerDouble = PlayerPrefs.GetFloat("TimerDouble", 0);
	if(Connected == 1 && TimerDouble <= 0) {
		Save();
		DoubleCoinsMenu.SetActive(true);
		DoubleCoins();
	}
	if(Connected == 0) {
		GameOver();
	}
	if(TimerDouble > 0) {
		GameOver();
	}
}

void Save() {
		if(ScoreSave >= ScoreC) {
			PlayerPrefs.SetInt("HighScore",ScoreSave);
		}
		if(ScoreSave <= ScoreC) {
			PlayerPrefs.SetInt("HighScore",ScoreC);
		}
		PlayerPrefs.SetInt("Coins",CoinsC);
		PlayerPrefs.SetInt("Rocket",RocketC);
		PlayerPrefs.SetInt("Armor",ArmorC);
}

}
