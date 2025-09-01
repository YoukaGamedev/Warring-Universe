using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class PauseMenu : MonoBehaviour {

// All Main Parameters
public Slider MusicValue;
public Slider SoundValue;
public bool Pause = false;
public GameObject PausePanel;
int NumberSelectShip;
public GameObject Hawk;
public GameObject Osprey; 
public GameObject Eagle; 
public GameObject Falcon; 
public SoundManager sm;
public float TimerC;
// Screen Size
float DestroyLinePlus;
// Rocket Skin
int RocketSkinNum ;
public Sprite[] RocketSkin;
public GameObject Rocket;
// Armor Skin
int ArmorSkinNum ;
public Sprite[] ArmorSkin;
public GameObject Armor;
int PlayGame;
// Josticks Skin
public GameObject JostickBG;
public Sprite[] JostickBGSkin;
public GameObject Jostick;
public Sprite[] JostickSkin;
public GameObject BulletFire;
public Sprite[] BulletFireSkin;
public GameObject RocketFire;
public Sprite[] RocketFireSkin;
public LoadingScene Load;
public Color[] ColorLoading;
public Text[] GameLogoBootScreen;
public Image LoadingColor;
public ShipController Ship;

void Start() {
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		RocketSkinNum = PlayerPrefs.GetInt("SaveSelectedShipMenu", 1);
		NumberSelectShip = PlayerPrefs.GetInt("NumberSelectedShip",1);
		if(NumberSelectShip == 1) {
			Hawk.SetActive(true);
			Osprey.SetActive(false);
			Eagle.SetActive(false);
			Falcon.SetActive(false);
			Ship = Hawk.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 2) {
			Hawk.SetActive(false);
			Osprey.SetActive(true);
			Eagle.SetActive(false);
			Falcon.SetActive(false);
			Ship = Osprey.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 3) {
			Hawk.SetActive(false);
			Osprey.SetActive(false);
			Eagle.SetActive(true);
			Falcon.SetActive(false);
			Ship = Eagle.GetComponent<ShipController>();
		}
		if(NumberSelectShip == 4) {
			Hawk.SetActive(false);
			Osprey.SetActive(false);
			Eagle.SetActive(false);
			Falcon.SetActive(true);
			Ship = Falcon.GetComponent<ShipController>();
		}

		if(RocketSkinNum  == 1) {
			Rocket.GetComponent<Image>().sprite = RocketSkin[0];
			Armor.GetComponent<Image>().sprite = ArmorSkin[0];
			JostickBG.GetComponent<Image>().sprite = JostickBGSkin[0];
			Jostick.GetComponent<Image>().sprite = JostickSkin[0];
			BulletFire.GetComponent<Image>().sprite = BulletFireSkin[0];
			RocketFire.GetComponent<Image>().sprite = RocketFireSkin[0];
		}
		if(RocketSkinNum  == 2) {
			Rocket.GetComponent<Image>().sprite = RocketSkin[1];
			Armor.GetComponent<Image>().sprite = ArmorSkin[1];
			JostickBG.GetComponent<Image>().sprite = JostickBGSkin[1];
			Jostick.GetComponent<Image>().sprite = JostickSkin[1];
			BulletFire.GetComponent<Image>().sprite = BulletFireSkin[1];
			RocketFire.GetComponent<Image>().sprite = RocketFireSkin[1];
		}
		if(RocketSkinNum  == 3) {
			Rocket.GetComponent<Image>().sprite = RocketSkin[2];
			Armor.GetComponent<Image>().sprite = ArmorSkin[2];
			JostickBG.GetComponent<Image>().sprite = JostickBGSkin[2];
			Jostick.GetComponent<Image>().sprite = JostickSkin[2];
			BulletFire.GetComponent<Image>().sprite = BulletFireSkin[2];
			RocketFire.GetComponent<Image>().sprite = RocketFireSkin[2];
		}

		PlayGame = PlayerPrefs.GetInt("PlayGame",0);
		PlayGame++;
		PlayerPrefs.SetInt("PlayGame",PlayGame);

		TimerC = PlayerPrefs.GetFloat("Timer", 0);
		MusicValue.value = PlayerPrefs.GetFloat("Music",0.5f);
		SoundValue.value = PlayerPrefs.GetFloat("Sound",0.5f);
		Pause = false;
		Time.timeScale = 1f;
		return;
}

void Update() {
		if(TimerC > 0) {
			Timer();
		}
}

public void MenuPause(bool isOn) {
		if(Pause == true) {
			PausePanel.SetActive(false);
			Time.timeScale = 1f;
			Saver();
			Pause = false;
			sm.PlaySound(8);
			return;
		}
		if(Pause == false) {
			PausePanel.SetActive(true);
			Time.timeScale = 0.000001f;
			Saver();
			Pause = true;
			sm.PlaySound(7);
			return;
		}
}

void Timer() {
		if(TimerC > 0) {
			TimerC -= Time.deltaTime;
		}
}

public void Restart() {
		Saver();
		Load.SceneID = 1;
		ColorLoadingRed();
}
public void MainMenu() {
		Saver();
		Load.SceneID = 0;
		LoadingColor.color = ColorLoading[0];
		GameLogoBootScreen[0].color = ColorLoading[0];
		GameLogoBootScreen[1].color = ColorLoading[0];
		GameLogoBootScreen[2].color = ColorLoading[1];
		GameLogoBootScreen[3].color = ColorLoading[1];
}

public void ColorLoadingRed() {
	LoadingColor.color = ColorLoading[2];
	GameLogoBootScreen[0].color = ColorLoading[2];
	GameLogoBootScreen[1].color = ColorLoading[2];
	GameLogoBootScreen[2].color = ColorLoading[3];
	GameLogoBootScreen[3].color = ColorLoading[3];
}

public void TimeOkButton (){
	Time.timeScale = 0.5f;
}

#if UNITY_ANDROID && !UNITY_EDITOR
private void OnApplicationPause(bool pause) {
	if(pause == true && Ship.HealthShip > 0) {
		Time.timeScale = 0.000001f;
		MenuPause(true);
	}
	if(pause == false && Ship.HealthShip > 0) {
		Time.timeScale = 0.000001f;
		MenuPause(true);
	}
	if(pause == true && Ship.HealthShip <= 0) {
		Time.timeScale = 0.5f;
	}
}
#else
private void OnApplicationQuit() {
		Saver();
} 
#endif
void Saver() {
		PlayerPrefs.SetFloat("Timer", TimerC);
		PlayerPrefs.SetFloat("Music",MusicValue.value);
		PlayerPrefs.SetFloat("Sound",SoundValue.value);
}

}
