using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu : MonoBehaviour {

// Parameters
public int CoinsC;
public int NumShip;
public SoundManager sm;
public Text CoinsShip;
public Text CoinsCount;
public Text	CoinsCountGS;
public Text CoinsCountUpdate;
// Information Text
public string Language;
public Text UPParametersShip;
public Text UpgradeShipOrBonusText;
public Text InformationUpgradeText;
// Upgrade Level Text
public Text HealthShip;
public Text SpeedShip;
public Text HealthRocket;
public Text SpeedShoot;
public Text DamageShip;
public Text DamageRocket;
public Text PointArmor;
public Text PickCoinsPlus;
public Text HealthBonus;
public Text DistanceResources;
// Upgrade Page
public GameObject PanelUpgradeShip;
public GameObject PanelUpgradeBonus;
// Parameters Ship
int Hawk1HealthShip, Hawk2HealthShip, Hawk3HealthShip, Osprey1HealthShip, Osprey2HealthShip, Osprey3HealthShip, Eagle1HealthShip, Eagle2HealthShip, Eagle3HealthShip, Falcon1HealthShip, Falcon2HealthShip, Falcon3HealthShip;
float Hawk1SpeedShip, Hawk2SpeedShip, Hawk3SpeedShip, Osprey1SpeedShip, Osprey2SpeedShip, Osprey3SpeedShip, Eagle1SpeedShip, Eagle2SpeedShip, Eagle3SpeedShip, Falcon1SpeedShip, Falcon2SpeedShip, Falcon3SpeedShip;
int Hawk1HealthRocket, Hawk2HealthRocket, Hawk3HealthRocket, Osprey1HealthRocket, Osprey2HealthRocket, Osprey3HealthRocket, Eagle1HealthRocket, Eagle2HealthRocket, Eagle3HealthRocket, Falcon1HealthRocket, Falcon2HealthRocket, Falcon3HealthRocket;
int Hawk1DamageBullet, Hawk2DamageBullet, Hawk3DamageBullet, Osprey1DamageBullet, Osprey2DamageBullet, Osprey3DamageBullet, Eagle1DamageBullet, Eagle2DamageBullet, Eagle3DamageBullet, Falcon1DamageBullet, Falcon2DamageBullet, Falcon3DamageBullet;
float Hawk1SpeedShoot, Hawk2SpeedShoot, Hawk3SpeedShoot, Osprey1SpeedShoot, Osprey2SpeedShoot, Osprey3SpeedShoot, Eagle1SpeedShoot, Eagle2SpeedShoot, Eagle3SpeedShoot, Falcon1SpeedShoot, Falcon2SpeedShoot, Falcon3SpeedShoot;
int Hawk1DamageRocket, Hawk2DamageRocket, Hawk3DamageRocket, Osprey1DamageRocket, Osprey2DamageRocket, Osprey3DamageRocket, Eagle1DamageRocket, Eagle2DamageRocket, Eagle3DamageRocket, Falcon1DamageRocket, Falcon2DamageRocket, Falcon3DamageRocket;
int Hawk1PointArmor, Hawk2PointArmor, Hawk3PointArmor, Osprey1PointArmor, Osprey2PointArmor, Osprey3PointArmor, Eagle1PointArmor, Eagle2PointArmor, Eagle3PointArmor, Falcon1PointArmor, Falcon2PointArmor, Falcon3PointArmor;
int Hawk1HealthBonus, Hawk2HealthBonus, Hawk3HealthBonus, Osprey1HealthBonus, Osprey2HealthBonus, Osprey3HealthBonus, Eagle1HealthBonus, Eagle2HealthBonus, Eagle3HealthBonus, Falcon1HealthBonus, Falcon2HealthBonus, Falcon3HealthBonus;
int Hawk1CoinBonus, Hawk2CoinBonus, Hawk3CoinBonus, Osprey1CoinBonus, Osprey2CoinBonus, Osprey3CoinBonus, Eagle1CoinBonus, Eagle2CoinBonus, Eagle3CoinBonus, Falcon1CoinBonus, Falcon2CoinBonus, Falcon3CoinBonus;
float Hawk1DistanceBonus, Hawk2DistanceBonus, Hawk3DistanceBonus, Osprey1DistanceBonus, Osprey2DistanceBonus, Osprey3DistanceBonus, Eagle1DistanceBonus, Eagle2DistanceBonus, Eagle3DistanceBonus, Falcon1DistanceBonus, Falcon2DistanceBonus, Falcon3DistanceBonus;
// Upgrade Parameters Ship
int HealthShipUp;
float SpeedShipUp;
int HealthRocketUp;
float SpeedShootUp;
int DamageBulletUp;
int DamageRocketUp;
int PointArmorUp;
int PickCoinsPlusUp;
int HealthBonusUp;
float DistanceResourcesUp;
// Parameters for Upgrade
int HealthShipUpgrade;
float SpeedShipUpgrade;
int HealthRocketUpgrade;
float SpeedShootUpgrade;
int DamageBulletUpgrade;
int DamageRocketUpgrade;
int PointArmorUpgrade;
int PickCoinsPlusUpgrade;
int HealthBonusUpgrade;
float DistanceResourcesUpgrade;
// Upgrade Price
int HealthShipUpPRICE;
int SpeedShipUpPRICE;
int HealthRocketUpPRICE;
int SpeedShootUpPRICE;
int DamageBulletUpPRICE;
int DamageRocketUpPRICE;
int PointArmorUpPRICE;
int PickCoinsPlusUpPRICE;
int HealthBonusUpPRICE;
int DistanceResourcesUpPRICE;
// Upgrade Price in TEXT
public Text HealthShipPriceTEXT;
public Text SpeedShipPriceTEXT;
public Text HealthRocketPriceTEXT;
public Text SpeedShootPriceTEXT;
public Text DamageBulletPriceTEXT;
public Text DamageRocketPriceTEXT;
public Text PointArmorPriceTEXT;
public Text PickCoinsPlusPriceTEXT;
public Text HealthBonusPriceTEXT;
public Text DistanceResourcesPriceTEXT;
// MAX Parameters for Upgrade
int HealthShipMAX;
float SpeedShipMAX;
int HealthRocketMAX;
float SpeedShootMAX;
int DamageBulletMAX;
int DamageRocketMAX;
int PointArmorMAX;
int PickCoinsPlusMAX;
int HealthBonusMAX;
float DistanceResourcesMAX;
// MAX Parameters for Upgrade in TEXT
public Text HealthShipMaxTEXT;
public Text SpeedShipMaxTEXT;
public Text HealthRocketMaxTEXT;
public Text SpeedShootMaxTEXT;
public Text DamageBulletMaxTEXT;
public Text DamageRocketMaxTEXT;
public Text PointArmorMaxTEXT;
public Text PickCoinsPlusMaxTEXT;
public Text PickCoinsPlusMaxTEXTMenu;
public Text HealthBonusMaxTEXT;
public Text DistanceResourcesMaxTEXT;
//Maximum Upgrade
public GameObject[] HealthMaxUp;
public GameObject[] SpeedShipMaxUp;
public GameObject[] HPRocketMaxUp;
public GameObject[] SpeedShootMaxUp;
public GameObject[] DMGShipMaxUp;
public GameObject[] DMGRocketMaxUp;
public GameObject[] PointArmorMaxUp;
public GameObject[] PickCoinMaxUp;
public GameObject[] HPBonusMaxUp;
public GameObject[] DistanceMaxUp;
public Color[] ColorsMaxUp; // 0 - Grey, 1 - White
public Color[] ColorsNoMaxUp;


void Start () {
		UpdateCoinsBug();
		// Blue Ships
		// Hawk 1
		if(NumShip == 1) {
		HealthShipUp = PlayerPrefs.GetInt("Hawk1HealthShip",250);
		SpeedShipUp = PlayerPrefs.GetFloat("Hawk1SpeedShip", 2.75f);
		DamageBulletUp = PlayerPrefs.GetInt("Hawk1DamageBullet", 25);
		SpeedShootUp = PlayerPrefs.GetFloat("Hawk1SpeedShoot", 1f);
		HealthRocketUp = PlayerPrefs.GetInt("Hawk1HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Hawk1DamageRocket", 250);
		PointArmorUp = PlayerPrefs.GetInt("Hawk1PointArmor", 25);
		HealthBonusUp = PlayerPrefs.GetInt("Hawk1HealthBonus", 25);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Hawk1CoinBonus", 1);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Hawk1DistanceBonus", 0);

		HealthShipUpgrade = 250;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 25;
		DamageRocketUpgrade = 250;
		PointArmorUpgrade = 25;
		PickCoinsPlusUpgrade = 1;
		HealthBonusUpgrade = 25;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 2500;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 250;
		DamageRocketMAX = 2500;
		PointArmorMAX = 250;
		PickCoinsPlusMAX = 10;
		HealthBonusMAX = 250;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 500;
		SpeedShipUpPRICE = 200;
		HealthRocketUpPRICE = 1250;
		SpeedShootUpPRICE = 200;
		DamageBulletUpPRICE = 250;
		DamageRocketUpPRICE = 750;
		PointArmorUpPRICE = 350;
		PickCoinsPlusUpPRICE = 1000;
		HealthBonusUpPRICE = 350;
		DistanceResourcesUpPRICE = 1000;

		}
		// Osprey 1
		if(NumShip == 2) {
		HealthShipUp = PlayerPrefs.GetInt("Osprey1HealthShip", 500);
		SpeedShipUp = PlayerPrefs.GetFloat("Osprey1SpeedShip", 2.85f);
		DamageBulletUp = PlayerPrefs.GetInt("Osprey1DamageBullet", 50);
		SpeedShootUp = PlayerPrefs.GetFloat("Osprey1SpeedShoot", 0.9f);
		HealthRocketUp = PlayerPrefs.GetInt("Osprey1HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Osprey1DamageRocket", 500);
		PointArmorUp = PlayerPrefs.GetInt("Osprey1PointArmor", 50);
		HealthBonusUp = PlayerPrefs.GetInt("Osprey1HealthBonus", 50);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Osprey1CoinBonus", 2);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Osprey1DistanceBonus", 0);

		HealthShipUpgrade = 500;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 50;
		DamageRocketUpgrade = 500;
		PointArmorUpgrade = 50;
		PickCoinsPlusUpgrade = 2;
		HealthBonusUpgrade = 50;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 5000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 500;
		DamageRocketMAX = 5000;
		PointArmorMAX = 500;
		PickCoinsPlusMAX = 20;
		HealthBonusMAX = 500;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 750;
		SpeedShipUpPRICE = 300;
		HealthRocketUpPRICE = 1850;
		SpeedShootUpPRICE = 300;
		DamageBulletUpPRICE = 375;
		DamageRocketUpPRICE = 1125;
		PointArmorUpPRICE = 525;
		PickCoinsPlusUpPRICE = 1500;
		HealthBonusUpPRICE = 525;
		DistanceResourcesUpPRICE = 1500;

		}
		// Eagle 1
		if(NumShip == 3) {
		HealthShipUp = PlayerPrefs.GetInt("Eagle1HealthShip", 750);
		SpeedShipUp = PlayerPrefs.GetFloat("Eagle1SpeedShip", 2.95f);
		DamageBulletUp = PlayerPrefs.GetInt("Eagle1DamageBullet", 75);
		SpeedShootUp = PlayerPrefs.GetFloat("Eagle1SpeedShoot", 0.8f);
		HealthRocketUp = PlayerPrefs.GetInt("Eagle1HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Eagle1DamageRocket", 750);
		PointArmorUp = PlayerPrefs.GetInt("Eagle1PointArmor", 75);
		HealthBonusUp = PlayerPrefs.GetInt("Eagle1HealthBonus", 75);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Eagle1CoinBonus", 3);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Eagle1DistanceBonus", 0);
		
		HealthShipUpgrade = 750;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 75;
		DamageRocketUpgrade = 750;
		PointArmorUpgrade = 75;
		PickCoinsPlusUpgrade = 3;
		HealthBonusUpgrade = 75;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 7500;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 750;
		DamageRocketMAX = 7500;
		PointArmorMAX = 750;
		PickCoinsPlusMAX = 30;
		HealthBonusMAX = 750;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 1250;
		SpeedShipUpPRICE = 500;
		HealthRocketUpPRICE = 3250;
		SpeedShootUpPRICE = 500;
		DamageBulletUpPRICE = 625;
		DamageRocketUpPRICE = 1875;
		PointArmorUpPRICE = 875;
		PickCoinsPlusUpPRICE = 2500;
		HealthBonusUpPRICE = 875;
		DistanceResourcesUpPRICE = 2500;
		
		}
		// Falcon 1
		if(NumShip == 4) {
		HealthShipUp = PlayerPrefs.GetInt("Falcon1HealthShip", 1000);
		SpeedShipUp = PlayerPrefs.GetFloat("Falcon1SpeedShip", 3.05f);
		DamageBulletUp = PlayerPrefs.GetInt("Falcon1DamageBullet", 100);
		SpeedShootUp = PlayerPrefs.GetFloat("Falcon1SpeedShoot", 0.7f);
		HealthRocketUp = PlayerPrefs.GetInt("Falcon1HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Falcon1DamageRocket", 1000);
		PointArmorUp = PlayerPrefs.GetInt("Falcon1PointArmor", 100);
		HealthBonusUp = PlayerPrefs.GetInt("Falcon1HealthBonus", 100);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Falcon1CoinBonus", 4);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Falcon1DistanceBonus", 0);
		
		HealthShipUpgrade = 1000;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 100;
		DamageRocketUpgrade = 1000;
		PointArmorUpgrade = 100;
		PickCoinsPlusUpgrade = 4;
		HealthBonusUpgrade = 100;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 10000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 1000;
		DamageRocketMAX = 10000;
		PointArmorMAX = 1000;
		PickCoinsPlusMAX = 40;
		HealthBonusMAX = 1000;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 2000;
		SpeedShipUpPRICE = 800;
		HealthRocketUpPRICE = 4500;
		SpeedShootUpPRICE = 800;
		DamageBulletUpPRICE = 1000;
		DamageRocketUpPRICE = 3000;
		PointArmorUpPRICE = 1400;
		PickCoinsPlusUpPRICE = 4000;
		HealthBonusUpPRICE = 1400;
		DistanceResourcesUpPRICE = 4000;
		
		}
		// Green Ships
		// Hawk 2
		if(NumShip == 5) {
		HealthShipUp = PlayerPrefs.GetInt("Hawk2HealthShip",500);
		SpeedShipUp = PlayerPrefs.GetFloat("Hawk2SpeedShip", 2.85f);
		DamageBulletUp = PlayerPrefs.GetInt("Hawk2DamageBullet", 50);
		SpeedShootUp = PlayerPrefs.GetFloat("Hawk2SpeedShoot", 0.9f);
		HealthRocketUp = PlayerPrefs.GetInt("Hawk2HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Hawk2DamageRocket", 500);
		PointArmorUp = PlayerPrefs.GetInt("Hawk2PointArmor", 50);
		HealthBonusUp = PlayerPrefs.GetInt("Hawk2HealthBonus", 50);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Hawk2CoinBonus", 5);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Hawk2DistanceBonus", 0);

		HealthShipUpgrade = 500;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 50;
		DamageRocketUpgrade = 500;
		PointArmorUpgrade = 50;
		PickCoinsPlusUpgrade = 5;
		HealthBonusUpgrade = 50;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 5000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 500;
		DamageRocketMAX = 5000;
		PointArmorMAX = 500;
		PickCoinsPlusMAX = 50;
		HealthBonusMAX = 500;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 5000;
		SpeedShipUpPRICE = 2000;
		HealthRocketUpPRICE = 12500;
		SpeedShootUpPRICE = 2000;
		DamageBulletUpPRICE = 2500;
		DamageRocketUpPRICE = 7500;
		PointArmorUpPRICE = 3500;
		PickCoinsPlusUpPRICE = 10000;
		HealthBonusUpPRICE = 3500;
		DistanceResourcesUpPRICE = 10000;
		
		}
		// Osprey 2
		if(NumShip == 6) {
		HealthShipUp = PlayerPrefs.GetInt("Osprey2HealthShip", 1000);
		SpeedShipUp = PlayerPrefs.GetFloat("Osprey2SpeedShip", 2.95f);
		DamageBulletUp = PlayerPrefs.GetInt("Osprey2DamageBullet", 100);
		SpeedShootUp = PlayerPrefs.GetFloat("Osprey2SpeedShoot", 0.8f);
		HealthRocketUp = PlayerPrefs.GetInt("Osprey2HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Osprey2DamageRocket", 1000);
		PointArmorUp = PlayerPrefs.GetInt("Osprey2PointArmor", 100);
		HealthBonusUp = PlayerPrefs.GetInt("Osprey2HealthBonus", 100);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Osprey2CoinBonus", 6);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Osprey2DistanceBonus", 0);

		HealthShipUpgrade = 1000;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 100;
		DamageRocketUpgrade = 1000;
		PointArmorUpgrade = 100;
		PickCoinsPlusUpgrade = 6;
		HealthBonusUpgrade = 100;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 10000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 1000;
		DamageRocketMAX = 10000;
		PointArmorMAX = 1000;
		PickCoinsPlusMAX = 60;
		HealthBonusMAX = 1000;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 7500;
		SpeedShipUpPRICE = 3000;
		HealthRocketUpPRICE = 16500;
		SpeedShootUpPRICE = 3000;
		DamageBulletUpPRICE = 3750;
		DamageRocketUpPRICE = 11250;
		PointArmorUpPRICE = 5250;
		PickCoinsPlusUpPRICE = 15000;
		HealthBonusUpPRICE = 5250;
		DistanceResourcesUpPRICE = 15000;
		
		}
		// Eagle 2
		if(NumShip == 7) {
		HealthShipUp = PlayerPrefs.GetInt("Eagle2HealthShip", 1500);
		SpeedShipUp = PlayerPrefs.GetFloat("Eagle2SpeedShip", 3.05f);
		DamageBulletUp = PlayerPrefs.GetInt("Eagle2DamageBullet", 150);
		SpeedShootUp = PlayerPrefs.GetFloat("Eagle2SpeedShoot", 0.7f);
		HealthRocketUp = PlayerPrefs.GetInt("Eagle2HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Eagle2DamageRocket", 1500);
		PointArmorUp = PlayerPrefs.GetInt("Eagle2PointArmor", 150);
		HealthBonusUp = PlayerPrefs.GetInt("Eagle2HealthBonus", 150);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Eagle2CoinBonus", 7);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Eagle2DistanceBonus", 0);

		HealthShipUpgrade = 1500;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 150;
		DamageRocketUpgrade = 1500;
		PointArmorUpgrade = 150;
		PickCoinsPlusUpgrade = 7;
		HealthBonusUpgrade = 150;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 15000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 1500;
		DamageRocketMAX = 15000;
		PointArmorMAX = 1500;
		PickCoinsPlusMAX = 70;
		HealthBonusMAX = 1500;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 12500;
		SpeedShipUpPRICE = 5000;
		HealthRocketUpPRICE = 27500;
		SpeedShootUpPRICE = 5000;
		DamageBulletUpPRICE = 6250;
		DamageRocketUpPRICE = 18750;
		PointArmorUpPRICE = 8750;
		PickCoinsPlusUpPRICE = 25000;
		HealthBonusUpPRICE = 8750;
		DistanceResourcesUpPRICE = 25000;
		
		}
		// Falcon 2
		if(NumShip == 8) {
		HealthShipUp = PlayerPrefs.GetInt("Falcon2HealthShip", 2000);
		SpeedShipUp = PlayerPrefs.GetFloat("Falcon2SpeedShip", 3.15f);
		DamageBulletUp = PlayerPrefs.GetInt("Falcon2DamageBullet", 200);
		SpeedShootUp = PlayerPrefs.GetFloat("Falcon2SpeedShoot", 0.6f);
		HealthRocketUp = PlayerPrefs.GetInt("Falcon2HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Falcon2DamageRocket", 2000);
		PointArmorUp = PlayerPrefs.GetInt("Falcon2PointArmor", 200);
		HealthBonusUp = PlayerPrefs.GetInt("Falcon2HealthBonus", 200);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Falcon2CoinBonus", 8);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Falcon2DistanceBonus", 0);
		
		HealthShipUpgrade = 2000;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 200;
		DamageRocketUpgrade = 2000;
		PointArmorUpgrade = 200;
		PickCoinsPlusUpgrade = 8;
		HealthBonusUpgrade = 200;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 20000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 2000;
		DamageRocketMAX = 20000;
		PointArmorMAX = 2000;
		PickCoinsPlusMAX = 80;
		HealthBonusMAX = 2000;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 20000;
		SpeedShipUpPRICE = 8000;
		HealthRocketUpPRICE = 40000;
		SpeedShootUpPRICE = 8000;
		DamageBulletUpPRICE = 10000;
		DamageRocketUpPRICE = 30000;
		PointArmorUpPRICE = 14000;
		PickCoinsPlusUpPRICE = 40000;
		HealthBonusUpPRICE = 14000;
		DistanceResourcesUpPRICE = 40000;
		
		}
		// Gold Ships
		// Hawk 3
		if(NumShip == 9) {
		HealthShipUp = PlayerPrefs.GetInt("Hawk3HealthShip",1250);
		SpeedShipUp = PlayerPrefs.GetFloat("Hawk3SpeedShip", 2.95f);
		DamageBulletUp = PlayerPrefs.GetInt("Hawk3DamageBullet", 125);
		SpeedShootUp = PlayerPrefs.GetFloat("Hawk3SpeedShoot", 0.8f);
		HealthRocketUp = PlayerPrefs.GetInt("Hawk3HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Hawk3DamageRocket", 1250);
		PointArmorUp = PlayerPrefs.GetInt("Hawk3PointArmor", 125);
		HealthBonusUp = PlayerPrefs.GetInt("Hawk3HealthBonus", 125);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Hawk3CoinBonus", 9);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Hawk3DistanceBonus", 0);

		HealthShipUpgrade = 1250;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 125;
		DamageRocketUpgrade = 1250;
		PointArmorUpgrade = 125;
		PickCoinsPlusUpgrade = 9;
		HealthBonusUpgrade = 125;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 12500;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 1250;
		DamageRocketMAX = 12500;
		PointArmorMAX = 1250;
		PickCoinsPlusMAX = 90;
		HealthBonusMAX = 1250;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 50000;
		SpeedShipUpPRICE = 20000;
		HealthRocketUpPRICE = 95000;
		SpeedShootUpPRICE = 20000;
		DamageBulletUpPRICE = 25000;
		DamageRocketUpPRICE = 75000;
		PointArmorUpPRICE = 35000;
		PickCoinsPlusUpPRICE = 100000;
		HealthBonusUpPRICE = 35000;
		DistanceResourcesUpPRICE = 100000;
		
		}
		// Osprey 3
		if(NumShip == 10) {
		HealthShipUp = PlayerPrefs.GetInt("Osprey3HealthShip", 2500);
		SpeedShipUp = PlayerPrefs.GetFloat("Osprey3SpeedShip", 3.05f);
		DamageBulletUp = PlayerPrefs.GetInt("Osprey3DamageBullet", 250);
		SpeedShootUp = PlayerPrefs.GetFloat("Osprey3SpeedShoot", 0.7f);
		HealthRocketUp = PlayerPrefs.GetInt("Osprey3HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Osprey3DamageRocket", 2500);
		PointArmorUp = PlayerPrefs.GetInt("Osprey3PointArmor", 250);
		HealthBonusUp = PlayerPrefs.GetInt("Osprey3HealthBonus", 250);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Osprey3CoinBonus", 10);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Osprey3DistanceBonus", 0);

		HealthShipUpgrade = 2500;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 250;
		DamageRocketUpgrade = 2500;
		PointArmorUpgrade = 250;
		PickCoinsPlusUpgrade = 10;
		HealthBonusUpgrade = 250;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 25000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 2500;
		DamageRocketMAX = 25000;
		PointArmorMAX = 2500;
		PickCoinsPlusMAX = 100;
		HealthBonusMAX = 2500;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 75000;
		SpeedShipUpPRICE = 30000;
		HealthRocketUpPRICE = 150000;
		SpeedShootUpPRICE = 30000;
		DamageBulletUpPRICE = 37000;
		DamageRocketUpPRICE = 112500;
		PointArmorUpPRICE = 52500;
		PickCoinsPlusUpPRICE = 150000;
		HealthBonusUpPRICE = 52500;
		DistanceResourcesUpPRICE = 150000;
		
		}
		// Eagle 3
		if(NumShip == 11) {
		HealthShipUp = PlayerPrefs.GetInt("Eagle3HealthShip", 3750);
		SpeedShipUp = PlayerPrefs.GetFloat("Eagle3SpeedShip", 3.15f);
		DamageBulletUp = PlayerPrefs.GetInt("Eagle3DamageBullet", 375);
		SpeedShootUp = PlayerPrefs.GetFloat("Eagle3SpeedShoot", 0.6f);
		HealthRocketUp = PlayerPrefs.GetInt("Eagle3HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Eagle3DamageRocket", 3750);
		PointArmorUp = PlayerPrefs.GetInt("Eagle3PointArmor", 375);
		HealthBonusUp = PlayerPrefs.GetInt("Eagle3HealthBonus", 375);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Eagle3CoinBonus", 11);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Eagle3DistanceBonus", 0);

		HealthShipUpgrade = 3750;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 375;
		DamageRocketUpgrade = 3750;
		PointArmorUpgrade = 375;
		PickCoinsPlusUpgrade = 11;
		HealthBonusUpgrade = 375;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 37500;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 3750;
		DamageRocketMAX = 37500;
		PointArmorMAX = 3750;
		PickCoinsPlusMAX = 110;
		HealthBonusMAX = 3750;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 125000;
		SpeedShipUpPRICE = 50000;
		HealthRocketUpPRICE = 240000;
		SpeedShootUpPRICE = 50000;
		DamageBulletUpPRICE = 62500;
		DamageRocketUpPRICE = 187500;
		PointArmorUpPRICE = 87500;
		PickCoinsPlusUpPRICE = 250000;
		HealthBonusUpPRICE = 87500;
		DistanceResourcesUpPRICE = 250000;
		
		}
		// Falcon 3
		if(NumShip == 12) {
		HealthShipUp = PlayerPrefs.GetInt("Falcon3HealthShip", 5000);
		SpeedShipUp = PlayerPrefs.GetFloat("Falcon3SpeedShip", 3.25f);
		DamageBulletUp = PlayerPrefs.GetInt("Falcon3DamageBullet", 500);
		SpeedShootUp = PlayerPrefs.GetFloat("Falcon3SpeedShoot", 0.5f);
		HealthRocketUp = PlayerPrefs.GetInt("Falcon3HealthRocket", 1);
		DamageRocketUp = PlayerPrefs.GetInt("Falcon3DamageRocket", 5000);
		PointArmorUp = PlayerPrefs.GetInt("Falcon3PointArmor", 500);
		HealthBonusUp = PlayerPrefs.GetInt("Falcon3HealthBonus", 500);
		PickCoinsPlusUp = PlayerPrefs.GetInt("Falcon3CoinBonus", 12);
		DistanceResourcesUp = PlayerPrefs.GetFloat("Falcon3DistanceBonus", 0);
		
		HealthShipUpgrade = 5000;
		SpeedShipUpgrade = 0.1f;
		HealthRocketUpgrade = 1;
		SpeedShootUpgrade = 0.1f;
		DamageBulletUpgrade = 500;
		DamageRocketUpgrade = 5000;
		PointArmorUpgrade = 500;
		PickCoinsPlusUpgrade = 12;
		HealthBonusUpgrade = 500;
		DistanceResourcesUpgrade = 1f;

		HealthShipMAX = 50000;
		SpeedShipMAX = 3.75f;
		HealthRocketMAX = 3;
		SpeedShootMAX = 0.3f;
		DamageBulletMAX = 5000;
		DamageRocketMAX = 50000;
		PointArmorMAX = 5000;
		PickCoinsPlusMAX = 120;
		HealthBonusMAX = 5000;
		DistanceResourcesMAX = 10f;

		HealthShipUpPRICE = 200000;
		SpeedShipUpPRICE = 80000;
		HealthRocketUpPRICE = 335000;
		SpeedShootUpPRICE = 80000;
		DamageBulletUpPRICE = 100000;
		DamageRocketUpPRICE = 300000;
		PointArmorUpPRICE = 140000;
		PickCoinsPlusUpPRICE = 400000;
		HealthBonusUpPRICE = 140000;
		DistanceResourcesUpPRICE = 400000;
		
		}

		HealthShip.text = HealthShipUp.ToString();
		SpeedShip.text = (SpeedShipUp*100).ToString("F0");
		HealthRocket.text = HealthRocketUp.ToString();
		SpeedShoot.text = (SpeedShootUp*100).ToString("F0");
		DamageShip.text = DamageBulletUp.ToString();
		DamageRocket.text = DamageRocketUp.ToString();
		PointArmor.text = PointArmorUp.ToString();
		PickCoinsPlus.text = PickCoinsPlusUp.ToString();
		PickCoinsPlusMaxTEXTMenu.text = PickCoinsPlusUp.ToString();
		HealthBonus.text = HealthBonusUp.ToString();
		DistanceResources.text = (DistanceResourcesUp*100).ToString("F0");

		HealthShipPriceTEXT.text = HealthShipUpPRICE.ToString();
		SpeedShipPriceTEXT.text = SpeedShipUpPRICE.ToString();
		HealthRocketPriceTEXT.text = HealthRocketUpPRICE.ToString();
		SpeedShootPriceTEXT.text = SpeedShootUpPRICE.ToString();
		DamageBulletPriceTEXT.text = DamageBulletUpPRICE.ToString();
		DamageRocketPriceTEXT.text = DamageRocketUpPRICE.ToString();
		PointArmorPriceTEXT.text = PointArmorUpPRICE.ToString();
		PickCoinsPlusPriceTEXT.text = PickCoinsPlusUpPRICE.ToString();
		HealthBonusPriceTEXT.text = HealthBonusUpPRICE.ToString();
		DistanceResourcesPriceTEXT.text = DistanceResourcesUpPRICE.ToString();

		HealthShipMaxTEXT.text = HealthShipUpgrade.ToString();
		SpeedShipMaxTEXT.text = (SpeedShipUpgrade*100).ToString("F0");
		HealthRocketMaxTEXT.text = HealthRocketUpgrade.ToString();
		SpeedShootMaxTEXT.text = (SpeedShootUpgrade*100).ToString("F0");
		DamageBulletMaxTEXT.text = DamageBulletUpgrade.ToString();
		DamageRocketMaxTEXT.text = DamageRocketUpgrade.ToString();
		PointArmorMaxTEXT.text = PointArmorUpgrade.ToString();
		PickCoinsPlusMaxTEXT.text = PickCoinsPlusUpgrade.ToString();
		HealthBonusMaxTEXT.text = HealthBonusUpgrade.ToString();
		DistanceResourcesMaxTEXT.text = (DistanceResourcesUpgrade*100).ToString("F0");

		MaximumUpgrade();

		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
}
	
public void UpdateStart() {
		Start();
		Save();
}

public void HealthShipBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ЖИЗНЕЙ КОРАБЛЯ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE HEALTH SHIP";
		}
}

public void HealthShipBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(HealthShipUp < HealthShipMAX && CoinsC >= HealthShipUpPRICE) {
			HealthShipUp += HealthShipUpgrade;
			CoinsC -= HealthShipUpPRICE;
			sm.PlaySound(3);
		}
		if(HealthShipUp >= HealthShipMAX) {
			HealthShipMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void SpeedShipBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ СКОРОСТИ ПЕРЕДВИЖЕНИЯ КОРАБЛЯ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE SPEED SHIP";
		}
}

public void SpeedShipBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(SpeedShipUp < SpeedShipMAX && CoinsC >= SpeedShipUpPRICE) {
			SpeedShipUp += SpeedShipUpgrade;
			CoinsC -= SpeedShipUpPRICE;
			sm.PlaySound(3);
		}
		if(SpeedShipUp >= SpeedShipMAX) {
			SpeedShipMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void HealthRocketBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ЧИСЛА СЪЕДАЕМЫХ РАКЕТОЙ ПУЛЬ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE NUMBER CONNECTED ROCKET BULLET";
		}
}

public void HealthRocketBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(HealthRocketUp < HealthRocketMAX && CoinsC >= HealthRocketUpPRICE) {
			HealthRocketUp += HealthRocketUpgrade;
			CoinsC -= HealthRocketUpPRICE;
			sm.PlaySound(3);
		}
		if(HealthRocketUp >= HealthRocketMAX) {
			HealthRocketMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void SpeedShootBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ СКОРОСТИ СТРЕЛЬБЫ КОРАБЛЯ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE OF SPEED OF SHIP SHORTING";
		}
}

public void SpeedShootBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(SpeedShootUp > SpeedShootMAX && CoinsC >= SpeedShootUpPRICE) {
			SpeedShootUp -= SpeedShootUpgrade;
			CoinsC -= SpeedShootUpPRICE;
			sm.PlaySound(3);
		}
		if(SpeedShootUp <= SpeedShootMAX) {
			SpeedShootMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}	

public void DamageShipBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ УРОНА ПУЛЬ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE DAMAGE BULLET";
		}
}

public void DamageShipBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(DamageBulletUp < DamageBulletMAX && CoinsC >= DamageBulletUpPRICE) {
			DamageBulletUp += DamageBulletUpgrade;
			CoinsC -= DamageBulletUpPRICE;
			sm.PlaySound(3);
		}
		if(DamageBulletUp >= DamageBulletMAX) {
			DamageBulletMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void DamageRocketBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ УРОНА РОКЕТ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE DAMAGE ROCKET";
		}
}

public void DamageRocketBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(DamageRocketUp < DamageRocketMAX && CoinsC >= DamageRocketUpPRICE) {
			DamageRocketUp += DamageRocketUpgrade;
			CoinsC -= DamageRocketUpPRICE;
			sm.PlaySound(3);
		}
		if(DamageRocketUp >= DamageRocketMAX) {
			DamageRocketMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void PointArmorBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ОЧКОВ БРОНИ ЗА ОДНО ИСПОЛЬЗОВАНИЕ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASING THE BOOKING POINTS FOR ONE USE";
		}
}

public void PointArmorBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(PointArmorUp < PointArmorMAX && CoinsC >= PointArmorUpPRICE) {
			PointArmorUp += PointArmorUpgrade;
			CoinsC -= PointArmorUpPRICE;
			sm.PlaySound(3);
		}
		if(PointArmorUp >= PointArmorMAX) {
			PointArmorMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void PickCoinPlusBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ЗНАЧЕНИЯ ПРИБАВЛЯЕМЫХ МОНЕТ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE THE VALUE ADDED COINS";
		}
}

public void PickCoinPlusBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(PickCoinsPlusUp < PickCoinsPlusMAX && CoinsC >= PickCoinsPlusUpPRICE) {
			PickCoinsPlusUp += PickCoinsPlusUpgrade;
			CoinsC -= PickCoinsPlusUpPRICE;
			sm.PlaySound(3);
		}
		if(PickCoinsPlusUp >= PickCoinsPlusMAX) {
			PickCoinsPlusMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void HealthBonusBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ПОДБИРАЕМЫХ БОНУСНЫХ ЖИЗНЕЙ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE SELECTED BONUS LIFE";
		}
}

public void HealthBonusBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(HealthBonusUp < HealthBonusMAX && CoinsC >= HealthBonusUpPRICE) {
			HealthBonusUp += HealthBonusUpgrade;
			CoinsC -= HealthBonusUpPRICE;
			sm.PlaySound(3);
		}
		if(HealthBonusUp >= HealthBonusMAX) {
			HealthBonusMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void DistanceResourcesBtn() {
		sm.PlaySound(0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Ru") {
		InformationUpgradeText.text = "УВЕЛИЧЕНИЕ ДИСТАНЦИИ МАГНИТНОГО ПОДБОРА БОНУСОВ";
		}
		if(Language == "Eng") {
		InformationUpgradeText.text = "INCREASE THE DISTANCE OF MAGNETIC SELECTION OF BONUSES";
		}
}

public void DistanceResourcesBuyBtn() {
		sm.PlaySound(0);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		if(DistanceResourcesUp < DistanceResourcesMAX && CoinsC >= DistanceResourcesUpPRICE) {
			DistanceResourcesUp += DistanceResourcesUpgrade;
			CoinsC -= DistanceResourcesUpPRICE;
			sm.PlaySound(3);
		}
		if(DistanceResourcesUp >= DistanceResourcesMAX) {
			DistanceResourcesMaxTEXT.text = "MAX";
			MaximumUpgrade();
		}
		Save();
}

public void PanelUpgradeShipBtn() {
	sm.PlaySound(0);
	Language = PlayerPrefs.GetString("Language", "Start");
	if(Language == "Ru") {
		UpgradeShipOrBonusText.text = "УЛУЧШЕНИЕ КОРАБЛЯ";
	}
	if(Language == "Eng") {
		UpgradeShipOrBonusText.text = "UPGRADE SHIP";
	}
	PanelUpgradeShip.SetActive(true);	
	PanelUpgradeBonus.SetActive(false);
}

public void PanelUpgradeBonusBtn() {
	sm.PlaySound(0);
	Language = PlayerPrefs.GetString("Language", "Start");
	if(Language == "Ru") {
		UpgradeShipOrBonusText.text = "УЛУЧШЕНИЕ БОНУСОВ";
	}
	if(Language == "Eng") {
		UpgradeShipOrBonusText.text = "UPGRADE BONUSES";
	}
	PanelUpgradeShip.SetActive(false);	
	PanelUpgradeBonus.SetActive(true);
}

public void MaximumUpgrade() {
	if(HealthShipUp >= HealthShipMAX) {
		HealthShipMaxTEXT.text = "MAX";
		HealthMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		HealthMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		HealthMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		HealthMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(HealthShipUp < HealthShipMAX) {
		HealthMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[0];
		HealthMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[1];
		HealthMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[1];
		HealthMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[2];
	}
	if(SpeedShipUp >= SpeedShipMAX) {
		SpeedShipMaxTEXT.text = "MAX";
		SpeedShipMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		SpeedShipMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		SpeedShipMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		SpeedShipMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(SpeedShipUp < SpeedShipMAX) {
		SpeedShipMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[0];
		SpeedShipMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[1];
		SpeedShipMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[1];
		SpeedShipMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[2];
	}
	if(HealthRocketUp >= HealthRocketMAX) {
		HealthRocketMaxTEXT.text = "MAX";
		HPRocketMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		HPRocketMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		HPRocketMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		HPRocketMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(HealthRocketUp < HealthRocketMAX) {
		HPRocketMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[0];
		HPRocketMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[1];
		HPRocketMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[1];
		HPRocketMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[2];
	}
	if(SpeedShootUp <= SpeedShootMAX) {
		SpeedShootMaxTEXT.text = "MAX";
		SpeedShootMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		SpeedShootMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		SpeedShootMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		SpeedShootMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(SpeedShootUp > SpeedShootMAX) {
		SpeedShootMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[3];
		SpeedShootMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[4];
		SpeedShootMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[4];
		SpeedShootMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[5];
	}
	if(DamageBulletUp >= DamageBulletMAX) {
		DamageBulletMaxTEXT.text = "MAX";
		DMGShipMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		DMGShipMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		DMGShipMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		DMGShipMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(DamageBulletUp < DamageBulletMAX) {
		DMGShipMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[3];
		DMGShipMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[4];
		DMGShipMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[4];
		DMGShipMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[5];
	}
	if(DamageRocketUp >= DamageRocketMAX) {
		DamageRocketMaxTEXT.text = "MAX";
		DMGRocketMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		DMGRocketMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		DMGRocketMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		DMGRocketMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(DamageRocketUp < DamageRocketMAX) {
		DMGRocketMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[3];
		DMGRocketMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[4];
		DMGRocketMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[4];
		DMGRocketMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[5];
	}
	if(PointArmorUp >= PointArmorMAX) {
		PointArmorMaxTEXT.text = "MAX";
		PointArmorMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		PointArmorMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		PointArmorMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		PointArmorMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(PointArmorUp < PointArmorMAX) {
		PointArmorMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[6];
		PointArmorMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[7];
		PointArmorMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[7];
		PointArmorMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[8];
	}
	if(PickCoinsPlusUp >= PickCoinsPlusMAX) {
		PickCoinsPlusMaxTEXT.text = "MAX";
		PickCoinMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		PickCoinMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		PickCoinMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		PickCoinMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(PickCoinsPlusUp < PickCoinsPlusMAX) {
		PickCoinMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[9];
		PickCoinMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[10];
		PickCoinMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[10];
		PickCoinMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[11];
	}
	if(HealthBonusUp >= HealthBonusMAX) {
		HealthBonusMaxTEXT.text = "MAX";
		HPBonusMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		HPBonusMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		HPBonusMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		HPBonusMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(HealthBonusUp < HealthBonusMAX) {
		HPBonusMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[12];
		HPBonusMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[13];
		HPBonusMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[13];
		HPBonusMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[14];
	}
	if(DistanceResourcesUp >= DistanceResourcesMAX) {
		DistanceResourcesMaxTEXT.text = "MAX";
		DistanceMaxUp[0].GetComponent<Image>().color = ColorsMaxUp[0];
		DistanceMaxUp[1].GetComponent<Image>().color = ColorsMaxUp[1];
		DistanceMaxUp[2].GetComponent<Image>().color = ColorsMaxUp[1];
		DistanceMaxUp[3].GetComponent<Image>().color = ColorsMaxUp[0];
	}
	if(DistanceResourcesUp < DistanceResourcesMAX) {
		DistanceMaxUp[0].GetComponent<Image>().color = ColorsNoMaxUp[15];
		DistanceMaxUp[1].GetComponent<Image>().color = ColorsNoMaxUp[16];
		DistanceMaxUp[2].GetComponent<Image>().color = ColorsNoMaxUp[16];
		DistanceMaxUp[3].GetComponent<Image>().color = ColorsNoMaxUp[17];
	}
}

void Save() {
		//Parameters
		HealthShip.text = HealthShipUp.ToString();
		SpeedShip.text = (SpeedShipUp*100).ToString("F0");
		HealthRocket.text = HealthRocketUp.ToString();
		SpeedShoot.text = (SpeedShootUp*100).ToString("F0");
		DamageShip.text = DamageBulletUp.ToString();
		DamageRocket.text = DamageRocketUp.ToString();
		PointArmor.text = PointArmorUp.ToString();
		PickCoinsPlus.text = PickCoinsPlusUp.ToString();
		HealthBonus.text = HealthBonusUp.ToString();
		DistanceResources.text = (DistanceResourcesUp*100).ToString("F0");
		// Coins
		PlayerPrefs.SetInt("Coins", CoinsC);
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		// Save on Ship Parameters
		PlayerPrefs.SetInt("ShipHealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("ShipSpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("ShipDamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("ShipSpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("ShipHealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("ShipDamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("ShipPointArmor", PointArmorUp);
		PlayerPrefs.SetInt("ShipHealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("ShipCoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("ShipDistanceBonus", DistanceResourcesUp);
		// Blue Ships
		// Hawk 1
		if(NumShip == 1) {
		PlayerPrefs.SetInt("Hawk1HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Hawk1SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Hawk1DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Hawk1SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Hawk1HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Hawk1DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Hawk1PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Hawk1HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Hawk1CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Hawk1DistanceBonus", DistanceResourcesUp);
		}
		// Osprey 1
		if(NumShip == 2) {
		PlayerPrefs.SetInt("Osprey1HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Osprey1SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Osprey1DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Osprey1SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Osprey1HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Osprey1DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Osprey1PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Osprey1HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Osprey1CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Osprey1DistanceBonus", DistanceResourcesUp);
		}
		// Eagle 1
		if(NumShip == 3) {
		PlayerPrefs.SetInt("Eagle1HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Eagle1SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Eagle1DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Eagle1SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Eagle1HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Eagle1DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Eagle1PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Eagle1HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Eagle1CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Eagle1DistanceBonus", DistanceResourcesUp);
		}
		// Falcon 1
		if(NumShip == 4) {
		PlayerPrefs.SetInt("Falcon1HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Falcon1SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Falcon1DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Falcon1SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Falcon1HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Falcon1DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Falcon1PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Falcon1HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Falcon1CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Falcon1DistanceBonus", DistanceResourcesUp);
		}
		// Green Ships
		// Hawk 2
		if(NumShip == 5) {
		PlayerPrefs.SetInt("Hawk2HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Hawk2SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Hawk2DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Hawk2SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Hawk2HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Hawk2DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Hawk2PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Hawk2HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Hawk2CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Hawk2DistanceBonus", DistanceResourcesUp);
		}
		// Osprey 2
		if(NumShip == 6) {
		PlayerPrefs.SetInt("Osprey2HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Osprey2SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Osprey2DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Osprey2SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Osprey2HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Osprey2DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Osprey2PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Osprey2HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Osprey2CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Osprey2DistanceBonus", DistanceResourcesUp);
		}
		// Eagle 2
		if(NumShip == 7) {
		PlayerPrefs.SetInt("Eagle2HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Eagle2SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Eagle2DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Eagle2SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Eagle2HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Eagle2DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Eagle2PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Eagle2HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Eagle2CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Eagle2DistanceBonus", DistanceResourcesUp);
		}
		// Falcon 2
		if(NumShip == 8) {
		PlayerPrefs.SetInt("Falcon2HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Falcon2SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Falcon2DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Falcon2SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Falcon2HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Falcon2DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Falcon2PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Falcon2HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Falcon2CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Falcon2DistanceBonus", DistanceResourcesUp);
		}
		// Gold Ships
		// Hawk 3
		if(NumShip == 9) {
		PlayerPrefs.SetInt("Hawk3HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Hawk3SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Hawk3DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Hawk3SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Hawk3HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Hawk3DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Hawk3PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Hawk3HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Hawk3CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Hawk3DistanceBonus", DistanceResourcesUp);
		}
		// Osprey 3
		if(NumShip == 10) {
		PlayerPrefs.SetInt("Osprey3HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Osprey3SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Osprey3DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Osprey3SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Osprey3HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Osprey3DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Osprey3PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Osprey3HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Osprey3CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Osprey3DistanceBonus", DistanceResourcesUp);
		}
		// Eagle 3
		if(NumShip == 11) {
		PlayerPrefs.SetInt("Eagle3HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Eagle3SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Eagle3DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Eagle3SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Eagle3HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Eagle3DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Eagle3PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Eagle3HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Eagle3CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Eagle3DistanceBonus", DistanceResourcesUp);
		}
		// Falcon 3
		if(NumShip == 12) {
		PlayerPrefs.SetInt("Falcon3HealthShip", HealthShipUp);
		PlayerPrefs.SetFloat("Falcon3SpeedShip", SpeedShipUp);
		PlayerPrefs.SetInt("Falcon3DamageBullet", DamageBulletUp);
		PlayerPrefs.SetFloat("Falcon3SpeedShoot", SpeedShootUp);
		PlayerPrefs.SetInt("Falcon3HealthRocket", HealthRocketUp);
		PlayerPrefs.SetInt("Falcon3DamageRocket", DamageRocketUp);
		PlayerPrefs.SetInt("Falcon3PointArmor", PointArmorUp);
		PlayerPrefs.SetInt("Falcon3HealthBonus", HealthBonusUp);
		PlayerPrefs.SetInt("Falcon3CoinBonus", PickCoinsPlusUp);
		PlayerPrefs.SetFloat("Falcon3DistanceBonus", DistanceResourcesUp);
		}
}

void OnApplicationPause(bool pause) {
	if(pause) {
		Save();
	}	
} 

void OnApplicationQuit() {
		Save();
} 

public void UpdateCoinsBug() {
	sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
	Language = PlayerPrefs.GetString("Language", "Start");
	CoinsC = PlayerPrefs.GetInt("Coins",0);
	CoinsShip.text = CoinsC.ToString();
	CoinsCount.text = CoinsC.ToString();
	CoinsCountGS.text = CoinsC.ToString();
	CoinsCountUpdate.text = CoinsC.ToString();
	NumShip = PlayerPrefs.GetInt("SelectedShip",1);
}

}
