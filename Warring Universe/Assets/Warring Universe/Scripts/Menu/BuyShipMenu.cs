using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuyShipMenu : MonoBehaviour {

// Parameters
public int CoinsC;
public SoundManager sm;
public Text CoinsShip;
public Text CoinsCount;
public Text	CoinsCountGS;
public Text CoinsCountUpdate;
// Parameters Bar Ship in Text
public Text HealthShipText;
public Text SpeedShipText;
public Text DamageBulletText;
public Text SpeedShootText;
public Text HealthRocketText;
public Text DamageRocketText;
public Text PointArmorText;
public Text CoinsPlusShips;
public Text HealthBonusText;
public Text DistanceBonusText;
// Parameters Ship
int Hawk1HealthShip, Hawk2HealthShip, Hawk3HealthShip, Osprey1HealthShip, Osprey2HealthShip, Osprey3HealthShip, Eagle1HealthShip, Eagle2HealthShip, Eagle3HealthShip, Falcon1HealthShip, Falcon2HealthShip, Falcon3HealthShip;
float Hawk1SpeedShip, Hawk2SpeedShip, Hawk3SpeedShip, Osprey1SpeedShip, Osprey2SpeedShip, Osprey3SpeedShip, Eagle1SpeedShip, Eagle2SpeedShip, Eagle3SpeedShip, Falcon1SpeedShip, Falcon2SpeedShip, Falcon3SpeedShip;
int Hawk1DamageBullet, Hawk2DamageBullet, Hawk3DamageBullet, Osprey1DamageBullet, Osprey2DamageBullet, Osprey3DamageBullet, Eagle1DamageBullet, Eagle2DamageBullet, Eagle3DamageBullet, Falcon1DamageBullet, Falcon2DamageBullet, Falcon3DamageBullet;
float Hawk1SpeedShoot, Hawk2SpeedShoot, Hawk3SpeedShoot, Osprey1SpeedShoot, Osprey2SpeedShoot, Osprey3SpeedShoot, Eagle1SpeedShoot, Eagle2SpeedShoot, Eagle3SpeedShoot, Falcon1SpeedShoot, Falcon2SpeedShoot, Falcon3SpeedShoot;
int Hawk1HealthRocket, Hawk2HealthRocket, Hawk3HealthRocket, Osprey1HealthRocket, Osprey2HealthRocket, Osprey3HealthRocket, Eagle1HealthRocket, Eagle2HealthRocket, Eagle3HealthRocket, Falcon1HealthRocket, Falcon2HealthRocket, Falcon3HealthRocket;
int Hawk1DamageRocket, Hawk2DamageRocket, Hawk3DamageRocket, Osprey1DamageRocket, Osprey2DamageRocket, Osprey3DamageRocket, Eagle1DamageRocket, Eagle2DamageRocket, Eagle3DamageRocket, Falcon1DamageRocket, Falcon2DamageRocket, Falcon3DamageRocket;
int Hawk1PointArmor, Hawk2PointArmor, Hawk3PointArmor, Osprey1PointArmor, Osprey2PointArmor, Osprey3PointArmor, Eagle1PointArmor, Eagle2PointArmor, Eagle3PointArmor, Falcon1PointArmor, Falcon2PointArmor, Falcon3PointArmor;
int Hawk1HealthBonus, Hawk2HealthBonus, Hawk3HealthBonus, Osprey1HealthBonus, Osprey2HealthBonus, Osprey3HealthBonus, Eagle1HealthBonus, Eagle2HealthBonus, Eagle3HealthBonus, Falcon1HealthBonus, Falcon2HealthBonus, Falcon3HealthBonus;
int Hawk1CoinBonus, Hawk2CoinBonus, Hawk3CoinBonus, Osprey1CoinBonus, Osprey2CoinBonus, Osprey3CoinBonus, Eagle1CoinBonus, Eagle2CoinBonus, Eagle3CoinBonus, Falcon1CoinBonus, Falcon2CoinBonus, Falcon3CoinBonus;
float Hawk1DistanceBonus, Hawk2DistanceBonus, Hawk3DistanceBonus, Osprey1DistanceBonus, Osprey2DistanceBonus, Osprey3DistanceBonus, Eagle1DistanceBonus, Eagle2DistanceBonus, Eagle3DistanceBonus, Falcon1DistanceBonus, Falcon2DistanceBonus, Falcon3DistanceBonus;
// Buy Ship
int Hawk1Price, Hawk2Price, Hawk3Price, Osprey1Price, Osprey2Price, Osprey3Price, Eagle1Price, Eagle2Price, Eagle3Price, Falcon1Price, Falcon2Price, Falcon3Price;
public int NumShip;
public int NumberSelectShip;
public string NameSelectedShipScript;
public string NameShip;
int Hawk1Buy, Hawk2Buy, Hawk3Buy, Osprey1Buy, Osprey2Buy, Osprey3Buy, Eagle1Buy, Eagle2Buy, Eagle3Buy, Falcon1Buy, Falcon2Buy, Falcon3Buy;
int Hawk1Select, Hawk2Select, Hawk3Select, Osprey1Select, Osprey2Select, Osprey3Select, Eagle1Select, Eagle2Select, Eagle3Select, Falcon1Select, Falcon2Select, Falcon3Select;
// Buy and Select Ship
public Text BuyShip;
public Text SelectShip;
public Text SelectedShip;
public GameObject ShipBuyBtn;
public GameObject ShipSelectBtn;
public GameObject ShipSelectedBtn;
// Ships Page
public GameObject PanelShipStoreBlue;
public GameObject PanelShipStoreGreen;
public GameObject PanelShipStoreGold;
// Image Ship
public GameObject Hawk1Ship;
public GameObject Hawk2Ship;
public GameObject Hawk3Ship;
public GameObject Osprey1Ship;
public GameObject Osprey2Ship; 
public GameObject Osprey3Ship; 
public GameObject Eagle1Ship;
public GameObject Eagle2Ship; 
public GameObject Eagle3Ship; 
public GameObject Falcon1Ship;
public GameObject Falcon2Ship;	
public GameObject Falcon3Ship;
// Colors Outline
public Color[] ColorsOutline;
public GameObject Up;
public GameObject Down;
public GameObject Right;
public GameObject Left;
public int NumberColorOutlineMenu;
// Toggle Ships
public GameObject Hawk1ShipToggle;
public GameObject Osprey1ShipToggle;
public GameObject Eagle1ShipToggle;
public GameObject Falcon1ShipToggle;
public GameObject Hawk2ShipToggle;
public GameObject Osprey2ShipToggle; 
public GameObject Eagle2ShipToggle;
public GameObject Falcon2ShipToggle;	 
public GameObject Hawk3ShipToggle;
public GameObject Osprey3ShipToggle; 
public GameObject Eagle3ShipToggle; 
public GameObject Falcon3ShipToggle;
// BuyAchivment
int HawkAchievement;
int OspreyAchievement;
int EagleAchievement;
int FalconAchievement;
public StuffColors StuffColors;
public Text[] GameLogoColor;
public Image LoadingColor;
public Text[] GameLogoBootScreen;
public Color[] ColorLogo;
public GameObject UpBGShipInfo;
public Color[] UpBGColor;

void Start () {
		HawkAchievement = PlayerPrefs.GetInt("HawkAchievement", 1);
		OspreyAchievement = PlayerPrefs.GetInt("OspreyAchievement", 0);
		EagleAchievement = PlayerPrefs.GetInt("EagleAchievement", 0);
		FalconAchievement = PlayerPrefs.GetInt("FalconAchievement", 0);
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		CoinsC = PlayerPrefs.GetInt("Coins",0);
		NumberColorOutlineMenu = PlayerPrefs.GetInt("SaveSelectedShipMenu", 1);
		SaveSelectedShipMenu(NumberColorOutlineMenu);
		NumShip = PlayerPrefs.GetInt("SelectedShip",1);
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip",1);
		NameSelectedShipScript = PlayerPrefs.GetString("NameSelectedShipScript","Hawk1");
		PlayerPrefs.SetInt("CoinsAds", 100);
		// Blue Ships
		// Hawk 1
		Hawk1Buy = PlayerPrefs.GetInt("Hawk1Buy", 1);
		Hawk1Select = PlayerPrefs.GetInt("Hawk1Select", 1);
		Hawk1HealthShip = PlayerPrefs.GetInt("Hawk1HealthShip",250);
		Hawk1SpeedShip = PlayerPrefs.GetFloat("Hawk1SpeedShip", 2.75f);
		Hawk1DamageBullet = PlayerPrefs.GetInt("Hawk1DamageBullet", 25);
		Hawk1SpeedShoot = PlayerPrefs.GetFloat("Hawk1SpeedShoot", 1f);
		Hawk1HealthRocket = PlayerPrefs.GetInt("Hawk1HealthRocket", 1);
		Hawk1DamageRocket = PlayerPrefs.GetInt("Hawk1DamageRocket", 250);
		Hawk1PointArmor = PlayerPrefs.GetInt("Hawk1PointArmor", 25);
		Hawk1HealthBonus = PlayerPrefs.GetInt("Hawk1HealthBonus", 25);
		Hawk1CoinBonus = PlayerPrefs.GetInt("Hawk1CoinBonus", 1);
		Hawk1DistanceBonus = PlayerPrefs.GetFloat("Hawk1DistanceBonus", 0);
		// Osprey 1
		Osprey1Buy = PlayerPrefs.GetInt("Osprey1Buy", 0);
		Osprey1Select = PlayerPrefs.GetInt("Osprey1Select", 0);
		Osprey1HealthShip = PlayerPrefs.GetInt("Osprey1HealthShip", 500);
		Osprey1SpeedShip = PlayerPrefs.GetFloat("Osprey1SpeedShip", 2.85f);
		Osprey1DamageBullet = PlayerPrefs.GetInt("Osprey1DamageBullet", 50);
		Osprey1SpeedShoot = PlayerPrefs.GetFloat("Osprey1SpeedShoot", 0.9f);
		Osprey1HealthRocket = PlayerPrefs.GetInt("Osprey1HealthRocket", 1);
		Osprey1DamageRocket = PlayerPrefs.GetInt("Osprey1DamageRocket", 500);
		Osprey1PointArmor = PlayerPrefs.GetInt("Osprey1PointArmor", 50);
		Osprey1HealthBonus = PlayerPrefs.GetInt("Osprey1HealthBonus", 50);
		Osprey1CoinBonus = PlayerPrefs.GetInt("Osprey1CoinBonus", 2);
		Osprey1DistanceBonus = PlayerPrefs.GetFloat("Osprey1DistanceBonus", 0);
		// Eagle 1
		Eagle1Buy = PlayerPrefs.GetInt("Eagle1Buy", 0);
		Eagle1Select = PlayerPrefs.GetInt("Eagle1Select", 0);
		Eagle1HealthShip = PlayerPrefs.GetInt("Eagle1HealthShip", 750);
		Eagle1SpeedShip = PlayerPrefs.GetFloat("Eagle1SpeedShip", 2.95f);
		Eagle1DamageBullet = PlayerPrefs.GetInt("Eagle1DamageBullet", 75);
		Eagle1SpeedShoot = PlayerPrefs.GetFloat("Eagle1SpeedShoot", 0.8f);
		Eagle1HealthRocket = PlayerPrefs.GetInt("Eagle1HealthRocket", 1);
		Eagle1DamageRocket = PlayerPrefs.GetInt("Eagle1DamageRocket", 750);
		Eagle1PointArmor = PlayerPrefs.GetInt("Eagle1PointArmor", 75);
		Eagle1HealthBonus = PlayerPrefs.GetInt("Eagle1HealthBonus", 75);
		Eagle1CoinBonus = PlayerPrefs.GetInt("Eagle1CoinBonus", 3);
		Eagle1DistanceBonus = PlayerPrefs.GetFloat("Eagle1DistanceBonus", 0);
		// Falcon 1
		Falcon1Buy = PlayerPrefs.GetInt("Falcon1Buy", 0);
		Falcon1Select = PlayerPrefs.GetInt("Falcon1Select", 0);
		Falcon1HealthShip = PlayerPrefs.GetInt("Falcon1HealthShip", 1000);
		Falcon1SpeedShip = PlayerPrefs.GetFloat("Falcon1SpeedShip", 3.05f);
		Falcon1DamageBullet = PlayerPrefs.GetInt("Falcon1DamageBullet", 100);
		Falcon1SpeedShoot = PlayerPrefs.GetFloat("Falcon1SpeedShoot", 0.7f);
		Falcon1HealthRocket = PlayerPrefs.GetInt("Falcon1HealthRocket", 1);
		Falcon1DamageRocket = PlayerPrefs.GetInt("Falcon1DamageRocket", 1000);
		Falcon1PointArmor = PlayerPrefs.GetInt("Falcon1PointArmor", 100);
		Falcon1HealthBonus = PlayerPrefs.GetInt("Falcon1HealthBonus", 100);
		Falcon1CoinBonus = PlayerPrefs.GetInt("Falcon1CoinBonus", 4);
		Falcon1DistanceBonus = PlayerPrefs.GetFloat("Falcon1DistanceBonus", 0);
		// Green Ships
		// Hawk 2
		Hawk2Buy = PlayerPrefs.GetInt("Hawk2Buy", 0);
		Hawk2Select = PlayerPrefs.GetInt("Hawk2Select", 0);
		Hawk2HealthShip = PlayerPrefs.GetInt("Hawk2HealthShip",500);
		Hawk2SpeedShip = PlayerPrefs.GetFloat("Hawk2SpeedShip", 2.85f);
		Hawk2DamageBullet = PlayerPrefs.GetInt("Hawk2DamageBullet", 50);
		Hawk2SpeedShoot = PlayerPrefs.GetFloat("Hawk2SpeedShoot", 0.9f);
		Hawk2HealthRocket = PlayerPrefs.GetInt("Hawk2HealthRocket", 1);
		Hawk2DamageRocket = PlayerPrefs.GetInt("Hawk2DamageRocket", 500);
		Hawk2PointArmor = PlayerPrefs.GetInt("Hawk2PointArmor", 50);
		Hawk2HealthBonus = PlayerPrefs.GetInt("Hawk2HealthBonus", 50);
		Hawk2CoinBonus = PlayerPrefs.GetInt("Hawk2CoinBonus", 5);
		Hawk2DistanceBonus = PlayerPrefs.GetFloat("Hawk2DistanceBonus", 0);
		// Osprey 2
		Osprey2Buy = PlayerPrefs.GetInt("Osprey2Buy", 0);
		Osprey2Select = PlayerPrefs.GetInt("Osprey2Select", 0);
		Osprey2HealthShip = PlayerPrefs.GetInt("Osprey2HealthShip", 1000);
		Osprey2SpeedShip = PlayerPrefs.GetFloat("Osprey2SpeedShip", 2.95f);
		Osprey2DamageBullet = PlayerPrefs.GetInt("Osprey2DamageBullet", 100);
		Osprey2SpeedShoot = PlayerPrefs.GetFloat("Osprey2SpeedShoot", 0.8f);
		Osprey2HealthRocket = PlayerPrefs.GetInt("Osprey2HealthRocket", 1);
		Osprey2DamageRocket = PlayerPrefs.GetInt("Osprey2DamageRocket", 1000);
		Osprey2PointArmor = PlayerPrefs.GetInt("Osprey2PointArmor", 100);
		Osprey2HealthBonus = PlayerPrefs.GetInt("Osprey2HealthBonus", 100);
		Osprey2CoinBonus = PlayerPrefs.GetInt("Osprey2CoinBonus", 6);
		Osprey2DistanceBonus = PlayerPrefs.GetFloat("Osprey2DistanceBonus", 0);
		// Eagle 2
		Eagle2Buy = PlayerPrefs.GetInt("Eagle2Buy", 0);
		Eagle2Select = PlayerPrefs.GetInt("Eagle2Select", 0);
		Eagle2HealthShip = PlayerPrefs.GetInt("Eagle2HealthShip", 1500);
		Eagle2SpeedShip = PlayerPrefs.GetFloat("Eagle2SpeedShip", 3.05f);
		Eagle2DamageBullet = PlayerPrefs.GetInt("Eagle2DamageBullet", 150);
		Eagle2SpeedShoot = PlayerPrefs.GetFloat("Eagle2SpeedShoot", 0.7f);
		Eagle2HealthRocket = PlayerPrefs.GetInt("Eagle2HealthRocket", 1);
		Eagle2DamageRocket = PlayerPrefs.GetInt("Eagle2DamageRocket", 1500);
		Eagle2PointArmor = PlayerPrefs.GetInt("Eagle2PointArmor", 150);
		Eagle2HealthBonus = PlayerPrefs.GetInt("Eagle2HealthBonus", 150);
		Eagle2CoinBonus = PlayerPrefs.GetInt("Eagle2CoinBonus", 7);
		Eagle2DistanceBonus = PlayerPrefs.GetFloat("Eagle2DistanceBonus", 0);
		// Falcon 2
		Falcon2Buy = PlayerPrefs.GetInt("Falcon2Buy", 0);
		Falcon2Select = PlayerPrefs.GetInt("Falcon2Select", 0);
		Falcon2HealthShip = PlayerPrefs.GetInt("Falcon2HealthShip", 2000);
		Falcon2SpeedShip = PlayerPrefs.GetFloat("Falcon2SpeedShip", 3.15f);
		Falcon2DamageBullet = PlayerPrefs.GetInt("Falcon2DamageBullet", 200);
		Falcon2SpeedShoot = PlayerPrefs.GetFloat("Falcon2SpeedShoot", 0.6f);
		Falcon2HealthRocket = PlayerPrefs.GetInt("Falcon2HealthRocket", 1);
		Falcon2DamageRocket = PlayerPrefs.GetInt("Falcon2DamageRocket", 2000);
		Falcon2PointArmor = PlayerPrefs.GetInt("Falcon2PointArmor", 200);
		Falcon2HealthBonus = PlayerPrefs.GetInt("Falcon2HealthBonus", 200);
		Falcon2CoinBonus = PlayerPrefs.GetInt("Falcon2CoinBonus", 8);
		Falcon2DistanceBonus = PlayerPrefs.GetFloat("Falcon2DistanceBonus", 0);
		// Gold Ships
		// Hawk 3
		Hawk3Buy = PlayerPrefs.GetInt("Hawk3Buy", 0);
		Hawk3Select = PlayerPrefs.GetInt("Hawk3Select", 0);
		Hawk3HealthShip = PlayerPrefs.GetInt("Hawk3HealthShip",1250);
		Hawk3SpeedShip = PlayerPrefs.GetFloat("Hawk31SpeedShip", 2.95f);
		Hawk3DamageBullet = PlayerPrefs.GetInt("Hawk3DamageBullet", 125);
		Hawk3SpeedShoot = PlayerPrefs.GetFloat("Hawk3SpeedShoot", 0.8f);
		Hawk3HealthRocket = PlayerPrefs.GetInt("Hawk3HealthRocket", 1);
		Hawk3DamageRocket = PlayerPrefs.GetInt("Hawk3DamageRocket", 1250);
		Hawk3PointArmor = PlayerPrefs.GetInt("Hawk3PointArmor", 125);
		Hawk3HealthBonus = PlayerPrefs.GetInt("Hawk3HealthBonus", 125);
		Hawk3CoinBonus = PlayerPrefs.GetInt("Hawk3CoinBonus", 9);
		Hawk3DistanceBonus = PlayerPrefs.GetFloat("Hawk3DistanceBonus", 0);
		// Osprey 3
		Osprey3Buy = PlayerPrefs.GetInt("Osprey3Buy", 0);
		Osprey3Select = PlayerPrefs.GetInt("Osprey3Select", 0);
		Osprey3HealthShip = PlayerPrefs.GetInt("Osprey3HealthShip", 2500);
		Osprey3SpeedShip = PlayerPrefs.GetFloat("Osprey3SpeedShip", 3.05f);
		Osprey3DamageBullet = PlayerPrefs.GetInt("Osprey3DamageBullet", 250);
		Osprey3SpeedShoot = PlayerPrefs.GetFloat("Osprey3SpeedShoot", 0.7f);
		Osprey3HealthRocket = PlayerPrefs.GetInt("Osprey3HealthRocket", 1);
		Osprey3DamageRocket = PlayerPrefs.GetInt("Osprey3DamageRocket", 2500);
		Osprey3PointArmor = PlayerPrefs.GetInt("Osprey3PointArmor", 250);
		Osprey3HealthBonus = PlayerPrefs.GetInt("Osprey3HealthBonus", 250);
		Osprey3CoinBonus = PlayerPrefs.GetInt("Osprey3CoinBonus", 10);
		Osprey3DistanceBonus = PlayerPrefs.GetFloat("Osprey3DistanceBonus", 0);
		// Eagle 3
		Eagle3Buy = PlayerPrefs.GetInt("Eagle3Buy", 0);
		Eagle3Select = PlayerPrefs.GetInt("Eagle3Select", 0);
		Eagle3HealthShip = PlayerPrefs.GetInt("Eagle3HealthShip", 3750);
		Eagle3SpeedShip = PlayerPrefs.GetFloat("Eagle3SpeedShip", 3.15f);
		Eagle3DamageBullet = PlayerPrefs.GetInt("Eagle3DamageBullet", 375);
		Eagle3SpeedShoot = PlayerPrefs.GetFloat("Eagle3SpeedShoot", 0.6f);
		Eagle3HealthRocket = PlayerPrefs.GetInt("Eagle3HealthRocket", 1);
		Eagle3DamageRocket = PlayerPrefs.GetInt("Eagle3DamageRocket", 3750);
		Eagle3PointArmor = PlayerPrefs.GetInt("Eagle3PointArmor", 375);
		Eagle3HealthBonus = PlayerPrefs.GetInt("Eagle3HealthBonus", 375);
		Eagle3CoinBonus = PlayerPrefs.GetInt("Eagle3CoinBonus", 11);
		Eagle3DistanceBonus = PlayerPrefs.GetFloat("Eagle3DistanceBonus", 0);
		// Falcon 3
		Falcon3Buy = PlayerPrefs.GetInt("Falcon3Buy", 0);
		Falcon3Select = PlayerPrefs.GetInt("Falcon3Select", 0);
		Falcon3HealthShip = PlayerPrefs.GetInt("Falcon3HealthShip", 5000);
		Falcon3SpeedShip = PlayerPrefs.GetFloat("Falcon3SpeedShip", 3.25f);
		Falcon3DamageBullet = PlayerPrefs.GetInt("Falcon3DamageBullet", 500);
		Falcon3SpeedShoot = PlayerPrefs.GetFloat("Falcon3SpeedShoot", 0.5f);
		Falcon3HealthRocket = PlayerPrefs.GetInt("Falcon3HealthRocket", 1);
		Falcon3DamageRocket = PlayerPrefs.GetInt("Falcon3DamageRocket", 5000);
		Falcon3PointArmor = PlayerPrefs.GetInt("Falcon3PointArmor", 500);
		Falcon3HealthBonus = PlayerPrefs.GetInt("Falcon3HealthBonus", 500);
		Falcon3CoinBonus = PlayerPrefs.GetInt("Falcon3CoinBonus", 12);
		Falcon3DistanceBonus = PlayerPrefs.GetFloat("Falcon3DistanceBonus", 0);

		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		Save();
		DisplayShipImageMenu(NumShip);
}

public void UpdateStart() {
		Start();
}

// Hawk 1 Button
public void ShipHawk1Btn() {
		NameShip = "HAWK1";
		SelectedShip.text = "HAWK 1";
		SelectShip.text = "HAWK 1";
		sm.PlaySound(0);
		Hawk1Buy = PlayerPrefs.GetInt("Hawk1Buy",1);
		Hawk1Select = PlayerPrefs.GetInt("Hawk1Select",1);
		HealthShipText.text = Hawk1HealthShip.ToString();
		SpeedShipText.text = (Hawk1SpeedShip*100).ToString("F0");
		DamageBulletText.text = Hawk1DamageBullet.ToString();
		SpeedShootText.text = (Hawk1SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Hawk1HealthRocket.ToString();
		DamageRocketText.text = Hawk1DamageRocket.ToString();
		PointArmorText.text = Hawk1PointArmor.ToString();
		CoinsPlusShips.text = Hawk1CoinBonus.ToString();
		HealthBonusText.text = Hawk1HealthBonus.ToString();
		DistanceBonusText.text = (Hawk1DistanceBonus*100).ToString("F0");
		Save();
		if(Hawk1Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk1Buy == 1 && Hawk1Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk1Buy == 1 && Hawk1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Osprey 1 Button
public void ShipOsprey1Btn() {
		NameShip = "OSPREY1";
		SelectedShip.text = "OSPREY 1";
		SelectShip.text = "OSPREY 1";
		sm.PlaySound(0);
		Osprey1Price = 12500;
		BuyShip.text = "12.500";
		Osprey1Buy = PlayerPrefs.GetInt("Osprey1Buy",0);
		Osprey1Select = PlayerPrefs.GetInt("Osprey1Select",0);
		HealthShipText.text = Osprey1HealthShip.ToString();
		SpeedShipText.text = (Osprey1SpeedShip*100).ToString("F0");
		DamageBulletText.text = Osprey1DamageBullet.ToString();
		SpeedShootText.text = (Osprey1SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Osprey1HealthRocket.ToString();
		DamageRocketText.text = Osprey1DamageRocket.ToString();
		PointArmorText.text = Osprey1PointArmor.ToString();
		CoinsPlusShips.text = Osprey1CoinBonus.ToString();
		HealthBonusText.text = Osprey1HealthBonus.ToString();
		DistanceBonusText.text = (Osprey1DistanceBonus*100).ToString("F0");
		Save();
		if(Osprey1Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey1Buy == 1 && Osprey1Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey1Buy == 1 && Osprey1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Eagle 1 Button
public void ShipEagle1Btn() {
		NameShip = "EAGLE1";
		SelectedShip.text = "EAGLE 1";
		SelectShip.text = "EAGLE 1";
		sm.PlaySound(0);
		Eagle1Price = 25000;
		BuyShip.text = "25.000";
		Eagle1Buy = PlayerPrefs.GetInt("Eagle1Buy",0);
		Eagle1Select = PlayerPrefs.GetInt("Eagle1Select",0);
		HealthShipText.text = Eagle1HealthShip.ToString();
		SpeedShipText.text = (Eagle1SpeedShip*100).ToString("F0");
		DamageBulletText.text = Eagle1DamageBullet.ToString();
		SpeedShootText.text = (Eagle1SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Eagle1HealthRocket.ToString();
		DamageRocketText.text = Eagle1DamageRocket.ToString();
		PointArmorText.text = Eagle1PointArmor.ToString();
		CoinsPlusShips.text = Eagle1CoinBonus.ToString();
		HealthBonusText.text = Eagle1HealthBonus.ToString();
		DistanceBonusText.text = (Eagle1DistanceBonus*100).ToString("F0");
		Save();
		if(Eagle1Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle1Buy == 1 && Eagle1Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle1Buy == 1 && Eagle1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Falcon 1 Button
public void ShipFalcon1Btn() {
		NameShip = "FALCON1";
		SelectedShip.text = "FALCON 1";
		SelectShip.text = "FALCON 1";
		sm.PlaySound(0);
		Falcon1Price = 50000;
		BuyShip.text = "50.000";
		Falcon1Buy = PlayerPrefs.GetInt("Falcon1Buy",0);
		Falcon1Select = PlayerPrefs.GetInt("Falcon1Select",0);
		HealthShipText.text = Falcon1HealthShip.ToString();
		SpeedShipText.text = (Falcon1SpeedShip*100).ToString("F0");
		DamageBulletText.text = Falcon1DamageBullet.ToString();
		SpeedShootText.text = (Falcon1SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Falcon1HealthRocket.ToString();
		DamageRocketText.text = Falcon1DamageRocket.ToString();
		PointArmorText.text = Falcon1PointArmor.ToString();
		CoinsPlusShips.text = Falcon1CoinBonus.ToString();
		HealthBonusText.text = Falcon1HealthBonus.ToString();
		DistanceBonusText.text = (Falcon1DistanceBonus*100).ToString("F0");
		Save();
		if(Falcon1Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon1Buy == 1 && Falcon1Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon1Buy == 1 && Falcon1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Hawk 2 Button
public void ShipHawk2Btn() {
		NameShip = "HAWK2";
		SelectedShip.text = "HAWK 2";
		SelectShip.text = "HAWK 2";
		sm.PlaySound(0);
		Hawk2Price = 125000;
		BuyShip.text = "125.000";
		Hawk2Buy = PlayerPrefs.GetInt("Hawk2Buy",0);
		Hawk2Select = PlayerPrefs.GetInt("Hawk2Select",0);
		HealthShipText.text = Hawk2HealthShip.ToString();
		SpeedShipText.text = (Hawk2SpeedShip*100).ToString("F0");
		DamageBulletText.text = Hawk2DamageBullet.ToString();
		SpeedShootText.text = (Hawk2SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Hawk2HealthRocket.ToString();
		DamageRocketText.text = Hawk2DamageRocket.ToString();
		PointArmorText.text = Hawk2PointArmor.ToString();
		CoinsPlusShips.text = Hawk2CoinBonus.ToString();
		HealthBonusText.text = Hawk2HealthBonus.ToString();
		DistanceBonusText.text = (Hawk2DistanceBonus*100).ToString("F0");
		Save();
		if(Hawk2Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk2Buy == 1 && Hawk2Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk2Buy == 1 && Hawk2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Osprey 2 Button
public void ShipOsprey2Btn() {
		NameShip = "OSPREY2";
		SelectedShip.text = "OSPREY 2";
		SelectShip.text = "OSPREY 2";
		sm.PlaySound(0);
		Osprey2Price = 250000;
		BuyShip.text ="250.000";
		Osprey2Buy = PlayerPrefs.GetInt("Osprey2Buy",0);
		Osprey2Select = PlayerPrefs.GetInt("Osprey2Select",0);
		HealthShipText.text = Osprey2HealthShip.ToString();
		SpeedShipText.text = (Osprey2SpeedShip*100).ToString("F0");
		DamageBulletText.text = Osprey2DamageBullet.ToString();
		SpeedShootText.text = (Osprey2SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Osprey2HealthRocket.ToString();
		DamageRocketText.text = Osprey2DamageRocket.ToString();
		PointArmorText.text = Osprey2PointArmor.ToString();
		CoinsPlusShips.text = Osprey2CoinBonus.ToString();
		HealthBonusText.text = Osprey2HealthBonus.ToString();
		DistanceBonusText.text = (Osprey2DistanceBonus*100).ToString("F0");
		Save();
		if(Osprey2Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey2Buy == 1 && Osprey2Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey2Buy == 1 && Osprey2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Eagle 2 Button
public void ShipEagle2Btn() {
		NameShip = "EAGLE2";
		SelectedShip.text = "EAGLE 2";
		SelectShip.text = "EAGLE 2";
		sm.PlaySound(0);
		Eagle2Price = 500000;
		BuyShip.text = "500.000";
		Eagle2Buy = PlayerPrefs.GetInt("Eagle2Buy",0);
		Eagle2Select = PlayerPrefs.GetInt("Eagle2Select",0);
		HealthShipText.text = Eagle2HealthShip.ToString();
		SpeedShipText.text = (Eagle2SpeedShip*100).ToString("F0");
		DamageBulletText.text = Eagle2DamageBullet.ToString();
		SpeedShootText.text = (Eagle2SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Eagle2HealthRocket.ToString();
		DamageRocketText.text = Eagle2DamageRocket.ToString();
		PointArmorText.text = Eagle2PointArmor.ToString();
		CoinsPlusShips.text = Eagle2CoinBonus.ToString();
		HealthBonusText.text = Eagle2HealthBonus.ToString();
		DistanceBonusText.text = (Eagle2DistanceBonus*100).ToString("F0");
		Save();
		if(Eagle2Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle2Buy == 1 && Eagle2Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle2Buy == 1 && Eagle2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Falcon 2 Button
public void ShipFalcon2Btn() {
		NameShip = "FALCON2";
		SelectedShip.text = "FALCON 2";
		SelectShip.text = "FALCON 2";
		sm.PlaySound(0);
		Falcon2Price = 1000000;
		BuyShip.text = "1.000.000";
		Falcon2Buy = PlayerPrefs.GetInt("Falcon2Buy",0);
		Falcon2Select = PlayerPrefs.GetInt("Falcon2Select",0);
		HealthShipText.text = Falcon2HealthShip.ToString();
		SpeedShipText.text = (Falcon2SpeedShip*100).ToString("F0");
		DamageBulletText.text = Falcon2DamageBullet.ToString();
		SpeedShootText.text = (Falcon2SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Falcon2HealthRocket.ToString();
		DamageRocketText.text = Falcon2DamageRocket.ToString();
		PointArmorText.text = Falcon2PointArmor.ToString();
		CoinsPlusShips.text = Falcon2CoinBonus.ToString();
		HealthBonusText.text = Falcon2HealthBonus.ToString();
		DistanceBonusText.text = (Falcon2DistanceBonus*100).ToString("F0");
		Save();
		if(Falcon2Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon2Buy == 1 && Falcon2Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon2Buy == 1 && Falcon2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Hawk 3 Button
public void ShipHawk3Btn() {
		NameShip = "HAWK3";
		SelectedShip.text = "HAWK 3";
		SelectShip.text = "HAWK 3";
		sm.PlaySound(0);
		Hawk3Price = 2500000;
		BuyShip.text = "2.500.000";
		Hawk3Buy = PlayerPrefs.GetInt("Hawk3Buy",0);
		Hawk3Select = PlayerPrefs.GetInt("Hawk3Select",0);
		HealthShipText.text = Hawk3HealthShip.ToString();
		SpeedShipText.text = (Hawk3SpeedShip*100).ToString("F0");
		DamageBulletText.text = Hawk3DamageBullet.ToString();
		SpeedShootText.text = (Hawk3SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Hawk3HealthRocket.ToString();
		DamageRocketText.text = Hawk3DamageRocket.ToString();
		PointArmorText.text = Hawk3PointArmor.ToString();
		CoinsPlusShips.text = Hawk3CoinBonus.ToString();
		HealthBonusText.text = Hawk3HealthBonus.ToString();
		DistanceBonusText.text = (Hawk3DistanceBonus*100).ToString("F0");
		Save();
		if(Hawk3Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk3Buy == 1 && Hawk3Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Hawk3Buy == 1 && Hawk3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Osprey 3 Button
public void ShipOsprey3Btn() {
		NameShip = "OSPREY3";
		SelectedShip.text = "OSPREY 3";
		SelectShip.text = "OSPREY 3";
		sm.PlaySound(0);
		Osprey3Price = 5000000;
		BuyShip.text = "5.000.000";
		Osprey3Buy = PlayerPrefs.GetInt("Osprey3Buy",0);
		Osprey3Select = PlayerPrefs.GetInt("Osprey3Select",0);
		HealthShipText.text = Osprey3HealthShip.ToString();
		SpeedShipText.text = (Osprey3SpeedShip*100).ToString("F0");
		DamageBulletText.text = Osprey3DamageBullet.ToString();
		SpeedShootText.text = (Osprey3SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Osprey3HealthRocket.ToString();
		DamageRocketText.text = Osprey3DamageRocket.ToString();
		PointArmorText.text = Osprey3PointArmor.ToString();
		CoinsPlusShips.text = Osprey3CoinBonus.ToString();
		HealthBonusText.text = Osprey3HealthBonus.ToString();
		DistanceBonusText.text = (Osprey3DistanceBonus*100).ToString("F0");
		Save();
		if(Osprey3Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey3Buy == 1 && Osprey3Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Osprey3Buy == 1 && Osprey3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Eagle 3 Button
public void ShipEagle3Btn() {
		NameShip = "EAGLE3";
		SelectedShip.text = "EAGLE 3";
		SelectShip.text = "EAGLE 3";
		sm.PlaySound(0);
		Eagle3Price = 10000000;
		BuyShip.text = "10.000.000";
		Eagle3Buy = PlayerPrefs.GetInt("Eagle3Buy",0);
		Eagle3Select = PlayerPrefs.GetInt("Eagle3Select",0);
		HealthShipText.text = Eagle3HealthShip.ToString();
		SpeedShipText.text = (Eagle3SpeedShip*100).ToString("F0");
		DamageBulletText.text = Eagle3DamageBullet.ToString();
		SpeedShootText.text = (Eagle3SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Eagle3HealthRocket.ToString();
		DamageRocketText.text = Eagle3DamageRocket.ToString();
		PointArmorText.text = Eagle3PointArmor.ToString();
		CoinsPlusShips.text = Eagle3CoinBonus.ToString();
		HealthBonusText.text = Eagle3HealthBonus.ToString();
		DistanceBonusText.text = (Eagle3DistanceBonus*100).ToString("F0");
		Save();
		if(Eagle3Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle3Buy == 1 && Eagle3Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Eagle3Buy == 1 && Eagle3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

// Falcon 3 Button
public void ShipFalcon3Btn() {
		NameShip = "FALCON3";
		SelectedShip.text = "FALCON 3";
		SelectShip.text = "FALCON 3";
		sm.PlaySound(0);
		Falcon3Price = 25000000;
		BuyShip.text = "25.000.000";
		Falcon3Buy = PlayerPrefs.GetInt("Falcon3Buy",0);
		Falcon3Select = PlayerPrefs.GetInt("Falcon3Select",0);
		HealthShipText.text = Falcon3HealthShip.ToString();
		SpeedShipText.text = (Falcon3SpeedShip*100).ToString("F0");
		DamageBulletText.text = Falcon3DamageBullet.ToString();
		SpeedShootText.text = (Falcon3SpeedShoot*100).ToString("F0");
		HealthRocketText.text = Falcon3HealthRocket.ToString();
		DamageRocketText.text = Falcon3DamageRocket.ToString();
		PointArmorText.text = Falcon3PointArmor.ToString();
		CoinsPlusShips.text = Falcon3CoinBonus.ToString();
		HealthBonusText.text = Falcon3HealthBonus.ToString();
		DistanceBonusText.text = (Falcon3DistanceBonus*100).ToString("F0");
		Save();
		if(Falcon3Buy == 0) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon3Buy == 1 && Falcon3Select == 0) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		if(Falcon3Buy == 1 && Falcon3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
}

public void ShipBuy() {
		CoinsShip.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		// Hawk 1
		if(NameShip == "HAWK1" && Hawk1Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Osprey 1
		if(NameShip == "OSPREY1" && CoinsC < Osprey1Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "OSPREY1" && Osprey1Buy == 0 && CoinsC >= Osprey1Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Osprey1Price;
			Osprey1Buy = 1;
			OspreyAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "OSPREY1" && Osprey1Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Eagle 1
		if(NameShip == "EAGLE1" && CoinsC < Eagle1Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "EAGLE1" && Eagle1Buy == 0 && CoinsC >= Eagle1Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Eagle1Price;
			Eagle1Buy = 1;
			EagleAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "EAGLE1" && Eagle1Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Falcon 1
		if(NameShip == "FALCON1" && CoinsC < Falcon1Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "FALCON1" && Falcon1Buy == 0 && CoinsC >= Falcon1Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Falcon1Price;
			Falcon1Buy = 1;
			FalconAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "FALCON1" && Falcon1Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Hawk 2
		if(NameShip == "HAWK2" && CoinsC < Hawk2Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "HAWK2" && Hawk2Buy == 0 && CoinsC >= Hawk2Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Hawk2Price;
			Hawk2Buy = 1;
			HawkAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "HAWK2" && Hawk2Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Osprey 2
		if(NameShip == "OSPREY2" && CoinsC < Osprey2Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "OSPREY2" && Osprey2Buy == 0 && CoinsC >= Osprey2Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Osprey2Price;
			Osprey2Buy = 1;
			OspreyAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "OSPREY2" && Osprey2Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Eagle 2
		if(NameShip == "EAGLE2" && CoinsC < Eagle2Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "EAGLE2" && Eagle2Buy == 0 && CoinsC >= Eagle2Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Eagle2Price;
			Eagle2Buy = 1;
			EagleAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "EAGLE2" && Eagle2Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Falcon 2
		if(NameShip == "FALCON2" && CoinsC < Falcon2Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "FALCON2" && Falcon2Buy == 0 && CoinsC >= Falcon2Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Falcon2Price;
			Falcon2Buy = 1;
			FalconAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "FALCON2" && Falcon2Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Hawk 3
		if(NameShip == "HAWK3" && CoinsC < Hawk3Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "HAWK3" && Hawk3Buy == 0 && CoinsC >= Hawk3Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Hawk3Price;
			Hawk3Buy = 1;
			HawkAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "HAWK3" && Hawk3Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Osprey 3
		if(NameShip == "OSPREY3" && CoinsC < Osprey3Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "OSPREY3" && Osprey3Buy == 0 && CoinsC >= Osprey3Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Osprey3Price;
			Osprey3Buy = 1;
			OspreyAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "OSPREY3" && Osprey3Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Eagle 3
		if(NameShip == "EAGLE3" && CoinsC < Eagle3Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "EAGLE3" && Eagle3Buy == 0 && CoinsC >= Eagle3Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Eagle3Price;
			Eagle3Buy = 1;
			EagleAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "EAGLE3" && Eagle3Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
		// Falcon 3
		if(NameShip == "FALCON3" && CoinsC < Falcon3Price) {
			sm.PlaySound(0);
		}
		if(NameShip == "FALCON3" && Falcon3Buy == 0 && CoinsC >= Falcon3Price) {
			ShipBuyBtn.SetActive(true);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(false);
			CoinsC -= Falcon3Price;
			Falcon3Buy = 1;
			FalconAchievement++;
			CoinsShip.text = CoinsC.ToString();
			sm.PlaySound(3);
			Save();
		}
		if(NameShip == "FALCON3" && Falcon3Buy == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
		}
}

public void ShipSelect() {
		// Hawk 1
		if(NameShip == "HAWK1" && Hawk1Buy == 1 && Hawk1Select == 0) {
			Hawk1Select = 1;
			Osprey1Select = 0;
			Eagle1Select = 0;
			Falcon1Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(1);
			SaveSelectedShipMenu(1);
			NumberSelectShip = 1;	
			NameSelectedShipScript = "Hawk1";
			Save();
		}
		if(NameShip == "HAWK1" && Hawk1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Osprey 1
		if(NameShip == "OSPREY1" && Osprey1Buy == 1 && Osprey1Select == 0) {
			Hawk1Select = 0;
			Osprey1Select = 1;
			Eagle1Select = 0;
			Falcon1Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(2);
			SaveSelectedShipMenu(1);
			NumberSelectShip = 2;
			NameSelectedShipScript = "Osprey1";
			Save();
		}
		if(NameShip == "OSPREY1" && Osprey1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Eagle 1
		if(NameShip == "EAGLE1" && Eagle1Buy == 1 && Eagle1Select == 0) {
			Hawk1Select = 0;
			Osprey1Select = 0;
			Eagle1Select = 1;
			Falcon1Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(3);
			SaveSelectedShipMenu(1);
			NumberSelectShip = 3;
			NameSelectedShipScript = "Eagle1";
			Save();
		}
		if(NameShip == "EAGLE1" && Eagle1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Falcon 1
		if(NameShip == "FALCON1" && Falcon1Buy == 1 && Falcon1Select == 0) {
			Hawk1Select = 0;
			Osprey1Select = 0;
			Eagle1Select = 0;
			Falcon1Select = 1;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(4);
			SaveSelectedShipMenu(1);
			NumberSelectShip = 4;
			NameSelectedShipScript = "Falcon1";
			Save();
		}
		if(NameShip == "FALCON1" && Falcon1Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Hawk 2
		if(NameShip == "HAWK2" && Hawk2Buy == 1 && Hawk2Select == 0) {
			Hawk2Select = 1;
			Osprey2Select = 0;
			Eagle2Select = 0;
			Falcon2Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(5);
			SaveSelectedShipMenu(2);
			NumberSelectShip = 1;
			NameSelectedShipScript = "Hawk2";
			Save();
		}
		if(NameShip == "HAWK2" && Hawk2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Osprey 2
		if(NameShip == "OSPREY2" && Osprey2Buy == 1 && Osprey2Select == 0) {
			Hawk2Select = 0;
			Osprey2Select = 1;
			Eagle2Select = 0;
			Falcon2Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(6);
			SaveSelectedShipMenu(2);
			NumberSelectShip = 2;
			NameSelectedShipScript = "Osprey2";
			Save();
		}
		if(NameShip == "OSPREY2" && Osprey2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Eagle 2
		if(NameShip == "EAGLE2" && Eagle2Buy == 1 && Eagle2Select == 0) {
			Hawk2Select = 0;
			Osprey2Select = 0;
			Eagle2Select = 1;
			Falcon2Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(7);
			SaveSelectedShipMenu(2);
			NumberSelectShip = 3;
			NameSelectedShipScript = "Eagle2";
			Save();
		}
		if(NameShip == "EAGLE2" && Eagle2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Falcon 2
		if(NameShip == "FALCON2" && Falcon2Buy == 1 && Falcon2Select == 0) {
			Hawk2Select = 0;
			Osprey2Select = 0;
			Eagle2Select = 0;
			Falcon2Select = 1;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(8);
			SaveSelectedShipMenu(2);
			NumberSelectShip = 4;
			NameSelectedShipScript = "Falcon2";
			Save();
		}
		if(NameShip == "FALCON2" && Falcon2Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Hawk 3
		if(NameShip == "HAWK3" && Hawk3Buy == 1 && Hawk3Select == 0) {
			Hawk3Select = 1;
			Osprey3Select = 0;
			Eagle3Select = 0;
			Falcon3Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(9);
			SaveSelectedShipMenu(3);
			NumberSelectShip = 1;
			NameSelectedShipScript = "Hawk3";
			Save();
		}
		if(NameShip == "HAWK3" && Hawk3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Osprey 3
		if(NameShip == "OSPREY3" && Osprey3Buy == 1 && Osprey3Select == 0) {
			Hawk3Select = 0;
			Osprey3Select = 1;
			Eagle3Select = 0;
			Falcon3Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(10);
			SaveSelectedShipMenu(3);
			NumberSelectShip = 2;
			NameSelectedShipScript = "Osprey3";
			Save();
		}
		if(NameShip == "OSPREY3" && Osprey3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Eagle 3
		if(NameShip == "EAGLE3" && Eagle3Buy == 1 && Eagle3Select == 0) {
			Hawk3Select = 0;
			Osprey3Select = 0;
			Eagle3Select = 1;
			Falcon3Select = 0;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(11);
			SaveSelectedShipMenu(3);
			NumberSelectShip = 3;
			NameSelectedShipScript = "Eagle3";
			Save();
		}
		if(NameShip == "EAGLE3" && Eagle3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
		// Falcon 3
		if(NameShip == "FALCON3" && Falcon3Buy == 1 && Falcon3Select == 0) {
			Hawk3Select = 0;
			Osprey3Select = 0;
			Eagle3Select = 0;
			Falcon3Select = 1;
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(true);
			ShipSelectedBtn.SetActive(false);
			sm.PlaySound(2);
			DisplayShipImageMenu(12);
			SaveSelectedShipMenu(3);
			NumberSelectShip = 4;
			NameSelectedShipScript = "Falcon3";
			Save();
		}
		if(NameShip == "FALCON3" && Falcon3Select == 1) {
			ShipBuyBtn.SetActive(false);
			ShipSelectBtn.SetActive(false);
			ShipSelectedBtn.SetActive(true);
		}
} 

void Save() {
		PlayerPrefs.SetInt("Coins", CoinsC);
		PlayerPrefs.SetInt("SelectedShip", NumShip);
		PlayerPrefs.SetInt("NumberSelectedShip", NumberSelectShip);
		PlayerPrefs.SetString("NameSelectedShipScript", NameSelectedShipScript);
		// Achivment
		PlayerPrefs.SetInt("HawkAchievement", HawkAchievement);
		PlayerPrefs.SetInt("OspreyAchievement", OspreyAchievement);
		PlayerPrefs.SetInt("EagleAchievement", EagleAchievement);
		PlayerPrefs.SetInt("FalconAchievement", FalconAchievement);
		// Blue Ships
		// Hawk 1
		PlayerPrefs.SetInt("Hawk1Buy", Hawk1Buy);
		PlayerPrefs.SetInt("Hawk1Select", Hawk1Select);
		PlayerPrefs.SetInt("Hawk1HealthShip", Hawk1HealthShip);
		PlayerPrefs.SetFloat("Hawk1SpeedShip", Hawk1SpeedShip);
		PlayerPrefs.SetInt("Hawk1DamageBullet", Hawk1DamageBullet);
		PlayerPrefs.SetFloat("Hawk1SpeedShoot", Hawk1SpeedShoot);
		PlayerPrefs.SetInt("Hawk1HealthRocket", Hawk1HealthRocket);
		PlayerPrefs.SetInt("Hawk1DamageRocket", Hawk1DamageRocket);
		PlayerPrefs.SetInt("Hawk1PointArmor", Hawk1PointArmor);
		PlayerPrefs.SetInt("Hawk1HealthBonus", Hawk1HealthBonus);
		PlayerPrefs.SetInt("Hawk1CoinBonus", Hawk1CoinBonus);
		PlayerPrefs.SetFloat("Hawk1DistanceBonus", Hawk1DistanceBonus);
		// Osprey 1
		PlayerPrefs.SetInt("Osprey1Buy", Osprey1Buy);
		PlayerPrefs.SetInt("Osprey1Select", Osprey1Select);
		PlayerPrefs.SetInt("Osprey1HealthShip", Osprey1HealthShip);
		PlayerPrefs.SetFloat("Osprey1SpeedShip", Osprey1SpeedShip);
		PlayerPrefs.SetInt("Osprey1DamageBullet", Osprey1DamageBullet);
		PlayerPrefs.SetFloat("Osprey1SpeedShoot", Osprey1SpeedShoot);
		PlayerPrefs.SetInt("Osprey1HealthRocket", Osprey1HealthRocket);
		PlayerPrefs.SetInt("Osprey1DamageRocket", Osprey1DamageRocket);
		PlayerPrefs.SetInt("Osprey1PointArmor", Osprey1PointArmor);
		PlayerPrefs.SetInt("Osprey1HealthBonus", Osprey1HealthBonus);
		PlayerPrefs.SetInt("Osprey1CoinBonus", Osprey1CoinBonus);
		PlayerPrefs.SetFloat("Osprey1DistanceBonus", Osprey1DistanceBonus);
		// Eagle 1
		PlayerPrefs.SetInt("Eagle1Buy", Eagle1Buy);
		PlayerPrefs.SetInt("Eagle1Select", Eagle1Select);
		PlayerPrefs.SetInt("Eagle1HealthShip", Eagle1HealthShip);
		PlayerPrefs.SetFloat("Eagle1SpeedShip", Eagle1SpeedShip);
		PlayerPrefs.SetInt("Eagle1DamageBullet", Eagle1DamageBullet);
		PlayerPrefs.SetFloat("Eagle1SpeedShoot", Eagle1SpeedShoot);
		PlayerPrefs.SetInt("Eagle1HealthRocket", Eagle1HealthRocket);
		PlayerPrefs.SetInt("Eagle1DamageRocket", Eagle1DamageRocket);
		PlayerPrefs.SetInt("Eagle1PointArmor", Eagle1PointArmor);
		PlayerPrefs.SetInt("Eagle1HealthBonus", Eagle1HealthBonus);
		PlayerPrefs.SetInt("Eagle1CoinBonus", Eagle1CoinBonus);
		PlayerPrefs.SetFloat("Eagle1DistanceBonus", Eagle1DistanceBonus);
		// Falcon 1
		PlayerPrefs.SetInt("Falcon1Buy", Falcon1Buy);
		PlayerPrefs.SetInt("Falcon1Select", Falcon1Select);
		PlayerPrefs.SetInt("Falcon1HealthShip", Falcon1HealthShip);
		PlayerPrefs.SetFloat("Falcon1SpeedShip", Falcon1SpeedShip);
		PlayerPrefs.SetInt("Falcon1DamageBullet", Falcon1DamageBullet);
		PlayerPrefs.SetFloat("Falcon1SpeedShoot", Falcon1SpeedShoot);
		PlayerPrefs.SetInt("Falcon1HealthRocket", Falcon1HealthRocket);
		PlayerPrefs.SetInt("Falcon1DamageRocket", Falcon1DamageRocket);
		PlayerPrefs.SetInt("Falcon1PointArmor", Falcon1PointArmor);
		PlayerPrefs.SetInt("Falcon1HealthBonus", Falcon1HealthBonus);
		PlayerPrefs.SetInt("Falcon1CoinBonus", Falcon1CoinBonus);
		PlayerPrefs.SetFloat("Falcon1DistanceBonus", Falcon1DistanceBonus);
		// Green Ships
		// Hawk 2
		PlayerPrefs.SetInt("Hawk2Buy", Hawk2Buy);
		PlayerPrefs.SetInt("Hawk2Select", Hawk2Select);
		PlayerPrefs.SetInt("Hawk2HealthShip", Hawk2HealthShip);
		PlayerPrefs.SetFloat("Hawk2SpeedShip", Hawk2SpeedShip);
		PlayerPrefs.SetInt("Hawk2DamageBullet", Hawk2DamageBullet);
		PlayerPrefs.SetFloat("Hawk2SpeedShoot", Hawk2SpeedShoot);
		PlayerPrefs.SetInt("Hawk2HealthRocket", Hawk2HealthRocket);
		PlayerPrefs.SetInt("Hawk2DamageRocket", Hawk2DamageRocket);
		PlayerPrefs.SetInt("Hawk2PointArmor", Hawk2PointArmor);
		PlayerPrefs.SetInt("Hawk2HealthBonus", Hawk2HealthBonus);
		PlayerPrefs.SetInt("Hawk2CoinBonus", Hawk2CoinBonus);
		PlayerPrefs.SetFloat("Hawk2DistanceBonus", Hawk2DistanceBonus);
		// Osprey 2
		PlayerPrefs.SetInt("Osprey2Buy", Osprey2Buy);
		PlayerPrefs.SetInt("Osprey2Select", Osprey2Select);
		PlayerPrefs.SetInt("Osprey2HealthShip", Osprey2HealthShip);
		PlayerPrefs.SetFloat("Osprey2SpeedShip", Osprey2SpeedShip);
		PlayerPrefs.SetInt("Osprey2DamageBullet", Osprey2DamageBullet);
		PlayerPrefs.SetFloat("Osprey2SpeedShoot", Osprey2SpeedShoot);
		PlayerPrefs.SetInt("Osprey2HealthRocket", Osprey2HealthRocket);
		PlayerPrefs.SetInt("Osprey2DamageRocket", Osprey2DamageRocket);
		PlayerPrefs.SetInt("Osprey2PointArmor", Osprey2PointArmor);
		PlayerPrefs.SetInt("Osprey2HealthBonus", Osprey2HealthBonus);
		PlayerPrefs.SetInt("Osprey2CoinBonus", Osprey2CoinBonus);
		PlayerPrefs.SetFloat("Osprey2DistanceBonus", Osprey2DistanceBonus);
		// Eagle 2
		PlayerPrefs.SetInt("Eagle2Buy", Eagle2Buy);
		PlayerPrefs.SetInt("Eagle2Select", Eagle2Select);
		PlayerPrefs.SetInt("Eagle2HealthShip", Eagle2HealthShip);
		PlayerPrefs.SetFloat("Eagle2SpeedShip", Eagle2SpeedShip);
		PlayerPrefs.SetInt("Eagle2DamageBullet", Eagle2DamageBullet);
		PlayerPrefs.SetFloat("Eagle2SpeedShoot", Eagle2SpeedShoot);
		PlayerPrefs.SetInt("Eagle2HealthRocket", Eagle2HealthRocket);
		PlayerPrefs.SetInt("Eagle2DamageRocket", Eagle2DamageRocket);
		PlayerPrefs.SetInt("Eagle2PointArmor", Eagle2PointArmor);
		PlayerPrefs.SetInt("Eagle2HealthBonus", Eagle2HealthBonus);
		PlayerPrefs.SetInt("Eagle2CoinBonus", Eagle2CoinBonus);
		PlayerPrefs.SetFloat("Eagle2DistanceBonus", Eagle2DistanceBonus);
		// Falcon 2
		PlayerPrefs.SetInt("Falcon2Buy", Falcon2Buy);
		PlayerPrefs.SetInt("Falcon2Select", Falcon2Select);
		PlayerPrefs.SetInt("Falcon2HealthShip", Falcon2HealthShip);
		PlayerPrefs.SetFloat("Falcon2SpeedShip", Falcon2SpeedShip);
		PlayerPrefs.SetInt("Falcon2DamageBullet", Falcon2DamageBullet);
		PlayerPrefs.SetFloat("Falcon2SpeedShoot", Falcon2SpeedShoot);
		PlayerPrefs.SetInt("Falcon2HealthRocket", Falcon2HealthRocket);
		PlayerPrefs.SetInt("Falcon2DamageRocket", Falcon2DamageRocket);
		PlayerPrefs.SetInt("Falcon2PointArmor", Falcon2PointArmor);
		PlayerPrefs.SetInt("Falcon2HealthBonus", Falcon2HealthBonus);
		PlayerPrefs.SetInt("Falcon2CoinBonus", Falcon2CoinBonus);
		PlayerPrefs.SetFloat("Falcon2DistanceBonus", Falcon2DistanceBonus);
		// Gold Ships
		// Hawk 3
		PlayerPrefs.SetInt("Hawk3Buy", Hawk3Buy);
		PlayerPrefs.SetInt("Hawk3Select", Hawk3Select);
		PlayerPrefs.SetInt("Hawk3HealthShip", Hawk3HealthShip);
		PlayerPrefs.SetFloat("Hawk3SpeedShip", Hawk3SpeedShip);
		PlayerPrefs.SetInt("Hawk3DamageBullet", Hawk3DamageBullet);
		PlayerPrefs.SetFloat("Hawk3SpeedShoot", Hawk3SpeedShoot);
		PlayerPrefs.SetInt("Hawk3HealthRocket", Hawk3HealthRocket);
		PlayerPrefs.SetInt("Hawk3DamageRocket", Hawk3DamageRocket);
		PlayerPrefs.SetInt("Hawk3PointArmor", Hawk3PointArmor);
		PlayerPrefs.SetInt("Hawk3HealthBonus", Hawk3HealthBonus);
		PlayerPrefs.SetInt("Hawk3CoinBonus", Hawk3CoinBonus);
		PlayerPrefs.SetFloat("Hawk3DistanceBonus", Hawk3DistanceBonus);
		// Osprey 3
		PlayerPrefs.SetInt("Osprey3Buy", Osprey3Buy);
		PlayerPrefs.SetInt("Osprey3Select", Osprey3Select);
		PlayerPrefs.SetInt("Osprey3HealthShip", Osprey3HealthShip);
		PlayerPrefs.SetFloat("Osprey3SpeedShip", Osprey3SpeedShip);
		PlayerPrefs.SetInt("Osprey3DamageBullet", Osprey3DamageBullet);
		PlayerPrefs.SetFloat("Osprey3SpeedShoot", Osprey3SpeedShoot);
		PlayerPrefs.SetInt("Osprey3HealthRocket", Osprey3HealthRocket);
		PlayerPrefs.SetInt("Osprey3DamageRocket", Osprey3DamageRocket);
		PlayerPrefs.SetInt("Osprey3PointArmor", Osprey3PointArmor);
		PlayerPrefs.SetInt("Osprey3HealthBonus", Osprey3HealthBonus);
		PlayerPrefs.SetInt("Osprey3CoinBonus", Osprey3CoinBonus);
		PlayerPrefs.SetFloat("Osprey3DistanceBonus", Osprey3DistanceBonus);
		// Eagle 3
		PlayerPrefs.SetInt("Eagle3Buy", Eagle3Buy);
		PlayerPrefs.SetInt("Eagle3Select", Eagle3Select);
		PlayerPrefs.SetInt("Eagle3HealthShip", Eagle3HealthShip);
		PlayerPrefs.SetFloat("Eagle3SpeedShip", Eagle3SpeedShip);
		PlayerPrefs.SetInt("Eagle3DamageBullet", Eagle3DamageBullet);
		PlayerPrefs.SetFloat("Eagle3SpeedShoot", Eagle3SpeedShoot);
		PlayerPrefs.SetInt("Eagle3HealthRocket", Eagle3HealthRocket);
		PlayerPrefs.SetInt("Eagle3DamageRocket", Eagle3DamageRocket);
		PlayerPrefs.SetInt("Eagle3PointArmor", Eagle3PointArmor);
		PlayerPrefs.SetInt("Eagle3HealthBonus", Eagle3HealthBonus);
		PlayerPrefs.SetInt("Eagle3CoinBonus", Eagle3CoinBonus);
		PlayerPrefs.SetFloat("Eagle3DistanceBonus", Eagle3DistanceBonus);
		// Falcon 3
		PlayerPrefs.SetInt("Falcon3Buy", Falcon3Buy);
		PlayerPrefs.SetInt("Falcon3Select", Falcon3Select);
		PlayerPrefs.SetInt("Falcon3HealthShip", Falcon3HealthShip);
		PlayerPrefs.SetFloat("Falcon3SpeedShip", Falcon3SpeedShip);
		PlayerPrefs.SetInt("Falcon3DamageBullet", Falcon3DamageBullet);
		PlayerPrefs.SetFloat("Falcon3SpeedShoot", Falcon3SpeedShoot);
		PlayerPrefs.SetInt("Falcon3HealthRocket", Falcon3HealthRocket);
		PlayerPrefs.SetInt("Falcon3DamageRocket", Falcon3DamageRocket);
		PlayerPrefs.SetInt("Falcon3PointArmor", Falcon3PointArmor);
		PlayerPrefs.SetInt("Falcon3HealthBonus", Falcon3HealthBonus);
		PlayerPrefs.SetInt("Falcon3CoinBonus", Falcon3CoinBonus);
		PlayerPrefs.SetFloat("Falcon3DistanceBonus", Falcon3DistanceBonus);
}

public void PanelShipStoreBlueBtn() {
		sm.PlaySound(0);
		PanelShipStoreBlue.SetActive(true);
		PanelShipStoreGreen.SetActive(false);
		PanelShipStoreGold.SetActive(false);
		ShipBuyBtn.SetActive(false);
		ShipSelectBtn.SetActive(false);
		ShipSelectedBtn.SetActive(false);
		Hawk1ShipToggle.GetComponent<Toggle>().isOn = false;
		Osprey1ShipToggle.GetComponent<Toggle>().isOn = false;	
		Eagle1ShipToggle.GetComponent<Toggle>().isOn = false;
		Falcon1ShipToggle.GetComponent<Toggle>().isOn = false;
}

public void PanelShipStoreGreenBtn() {
		sm.PlaySound(0);
		PanelShipStoreBlue.SetActive(false);
		PanelShipStoreGreen.SetActive(true);
		PanelShipStoreGold.SetActive(false);
		ShipBuyBtn.SetActive(false);
		ShipSelectBtn.SetActive(false);
		ShipSelectedBtn.SetActive(false);
		Hawk2ShipToggle.GetComponent<Toggle>().isOn = false;
		Osprey2ShipToggle.GetComponent<Toggle>().isOn = false;	
		Eagle2ShipToggle.GetComponent<Toggle>().isOn = false;
		Falcon2ShipToggle.GetComponent<Toggle>().isOn = false;
}

public void PanelShipStoreGoldBtn() {
		sm.PlaySound(0);
		PanelShipStoreBlue.SetActive(false);
		PanelShipStoreGreen.SetActive(false);
		PanelShipStoreGold.SetActive(true);
		ShipBuyBtn.SetActive(false);
		ShipSelectBtn.SetActive(false);
		ShipSelectedBtn.SetActive(false);
		Hawk3ShipToggle.GetComponent<Toggle>().isOn = false;
		Osprey3ShipToggle.GetComponent<Toggle>().isOn = false;	
		Eagle3ShipToggle.GetComponent<Toggle>().isOn = false;
		Falcon3ShipToggle.GetComponent<Toggle>().isOn = false;
}

void OnApplicationQuit() {
		Save();
} 

void SaveSelectedShipMenu(int SSSMenu) {
		if(SSSMenu == 1) {
		Hawk2Select = 0;
		Osprey2Select = 0;
		Eagle2Select = 0;
		Falcon2Select = 0;
		Hawk3Select = 0;
		Osprey3Select = 0;
		Eagle3Select = 0;
		Falcon3Select = 0;
		Up.GetComponent<Image>().color = ColorsOutline[0];
		Down.GetComponent<Image>().color = ColorsOutline[0];
		Right.GetComponent<Image>().color = ColorsOutline[0];
		Left.GetComponent<Image>().color = ColorsOutline[0];
		GameLogoColor[0].color = ColorLogo[0];
		GameLogoColor[1].color = ColorLogo[0];
		GameLogoColor[2].color = ColorLogo[1];
		GameLogoColor[3].color = ColorLogo[1];
		GameLogoBootScreen[0].color = ColorLogo[0];
		GameLogoBootScreen[1].color = ColorLogo[0];
		GameLogoBootScreen[2].color = ColorLogo[1];
		GameLogoBootScreen[3].color = ColorLogo[1];
		LoadingColor.color = ColorLogo[0];
		UpBGShipInfo.GetComponent<Image>().color = UpBGColor[0];
		PlayerPrefs.SetInt("SaveSelectedShipMenu", 1);
		if(StuffColors.StoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 0);
		}
		}
		if(SSSMenu == 2) {
		Hawk1Select = 0;
		Osprey1Select = 0;
		Eagle1Select = 0;
		Falcon1Select = 0;
		Hawk3Select = 0;
		Osprey3Select = 0;
		Eagle3Select = 0;
		Falcon3Select = 0;
		Up.GetComponent<Image>().color = ColorsOutline[2];
		Down.GetComponent<Image>().color = ColorsOutline[2];
		Right.GetComponent<Image>().color = ColorsOutline[2];
		Left.GetComponent<Image>().color = ColorsOutline[2];
		GameLogoColor[0].color = ColorLogo[3];
		GameLogoColor[1].color = ColorLogo[3];
		GameLogoColor[2].color = ColorLogo[4];
		GameLogoColor[3].color = ColorLogo[4];
		GameLogoBootScreen[0].color = ColorLogo[3];
		GameLogoBootScreen[1].color = ColorLogo[3];
		GameLogoBootScreen[2].color = ColorLogo[4];
		GameLogoBootScreen[3].color = ColorLogo[4];
		LoadingColor.color = ColorLogo[3];
		UpBGShipInfo.GetComponent<Image>().color = UpBGColor[1];
		PlayerPrefs.SetInt("SaveSelectedShipMenu", 2);
		if(StuffColors.StoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 1);
		}
		}
		if(SSSMenu == 3) {
		Hawk1Select = 0;
		Osprey1Select = 0;
		Eagle1Select = 0;
		Falcon1Select = 0;
		Hawk2Select = 0;
		Osprey2Select = 0;
		Eagle2Select = 0;
		Falcon2Select = 0;
		Up.GetComponent<Image>().color = ColorsOutline[4];
		Down.GetComponent<Image>().color = ColorsOutline[4];
		Right.GetComponent<Image>().color = ColorsOutline[4];
		Left.GetComponent<Image>().color = ColorsOutline[4];
		GameLogoColor[0].color = ColorLogo[6];
		GameLogoColor[1].color = ColorLogo[6];
		GameLogoColor[2].color = ColorLogo[7];
		GameLogoColor[3].color = ColorLogo[7];
		GameLogoBootScreen[0].color = ColorLogo[6];
		GameLogoBootScreen[1].color = ColorLogo[6];
		GameLogoBootScreen[2].color = ColorLogo[7];
		GameLogoBootScreen[3].color = ColorLogo[7];
		LoadingColor.color = ColorLogo[6];
		UpBGShipInfo.GetComponent<Image>().color = UpBGColor[2];
		PlayerPrefs.SetInt("SaveSelectedShipMenu", 3);
		if(StuffColors.StoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 2);
		}
		}
}

void DisplayShipImageMenu(int numShip) {
	// Blue Ship
		if(numShip == 1) {
			Hawk1Ship.SetActive(true);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 1;
		}
		if(numShip == 2) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(true);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 2;
		}
		if(numShip == 3) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(true);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 3;
		}
		if(numShip == 4) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(true);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 4;
		}
	// Green Ship
		if(numShip == 5) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(true);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 5;
		}
		if(numShip == 6) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(true);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 6;
		}
		if(numShip == 7) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(true);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 7;
		}
		if(numShip == 8) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(true);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 8;
		}
	// Gold Ship
		if(numShip == 9) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(true);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 9;
		}
		if(numShip == 10) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(true);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(false);
			NumShip = 10;
		}
		if(numShip == 11) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(true);
			Falcon3Ship.SetActive(false);
			NumShip = 11;
		}
		if(numShip == 12) {
			Hawk1Ship.SetActive(false);
			Osprey1Ship.SetActive(false);
			Eagle1Ship.SetActive(false);
			Falcon1Ship.SetActive(false);
			Hawk2Ship.SetActive(false);
			Osprey2Ship.SetActive(false);
			Eagle2Ship.SetActive(false);
			Falcon2Ship.SetActive(false);
			Hawk3Ship.SetActive(false);
			Osprey3Ship.SetActive(false);
			Eagle3Ship.SetActive(false);
			Falcon3Ship.SetActive(true);
			NumShip = 12;
		}
}

}