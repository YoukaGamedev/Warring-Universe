using System;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class MainMenu : MonoBehaviour {

// Main Settings
public string url;
// Sound
public Slider MusicValue;
public Slider SoundValue;
// Button Menu
public bool StoreBtn = false;
public GameObject MenuStore;
public GameObject StoreCategory;
public GameObject GameStore;
public GameObject ShipStore;
public GameObject PurchasesStore;
public bool OptionsBtn = false;
public GameObject GameSetting;
public bool AboutBtn = false;
public GameObject AboutGame;
public GameObject AdsCoinBtn; 
public GameObject BootScreen;
// Off On - Information
public GameObject Information;
public GameObject AdsInformation;
// Off/On Main Menu
public GameObject GameLogoMenu;
public GameObject PlayMenu;
public GameObject StoreMenu;
public GameObject OptionsMenu;
public GameObject PurchasesMenu;
public bool PurchasesBtn = false;
public GameObject AboutMenu;
public GameObject StoreLine;
// Information
public int HighScoreC;
public Text HighScoreCount;
public int CoinsC;
public Text CoinsShip;
public Text CoinsCount;
public Text	CoinsCountGS;
public Text CoinsCountUpdate;
public int RocketC;
public Text RocketCount;
public int ArmorC;
public Text ArmorCount;
public GameObject UpgradeShip;
public SoundManager sm;
// Timer Ads
public int CoinsAds;
int CoinsAdsZzz1;
int CoinsAdsZzz2;
float CoinsAdsFloat1;
float CoinsAdsFloat2;
public Text CoinsAdsText1;
public Text CoinsAdsText2;
// public GameObject PickReward;
// public GameObject WaitAds;
public float TimerC;
public Text TimerCount;
// ...
string Language;
string ParametersDisplay;
public GameObject LanguageStartPage;
// // Max Ads Watch
// int MaxAds;
// int PickRewardAds;
// public RewardedAdsMenu RewAds;
int Connected;
int CoinsBonus;
public float TimerDouble;
int GetRewardCoins;

void Start() {
		BootScreen.SetActive(false);
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		// PickRewardAds = PlayerPrefs.GetInt("PickRewardBtn", 1);
		HighScoreC = PlayerPrefs.GetInt("HighScore",0);
		HighScoreCount.text = HighScoreC.ToString();
		// Coins
		CoinsC = PlayerPrefs.GetInt("Coins",0);
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsShip.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();

		RocketC = PlayerPrefs.GetInt("Rocket",5);
		RocketCount.text = RocketC.ToString();

		ArmorC = PlayerPrefs.GetInt("Armor",0);
		ArmorCount.text = ArmorC.ToString();
		
		MusicValue.value = PlayerPrefs.GetFloat("Music",0.5f);
		SoundValue.value = PlayerPrefs.GetFloat("Sound",0.5f);

		CoinsAdsText1.text = CoinsAdsZzz1.ToString();
		CoinsAdsText2.text = CoinsAdsZzz1.ToString();
		
		Language = PlayerPrefs.GetString("Language", "Start");
		ParametersDisplay = PlayerPrefs.GetString("DisplaySize","NONE");
		if(Language == "Start") {
			Information.SetActive(false);
			OfforOnMenu(false);
			LanguageStartPage.SetActive(true);
		}
		// if(Language != "Start") {
		// 	OfforOnMenu(true);
		// 	Information.SetActive(true);
		// 	LanguageStartPage.SetActive(false);
		// }

		// Connected = PlayerPrefs.GetInt("Connected", 0);
		// if(TimerC <= 0 && Language != "Start" && GetRewardCoins == 0) {
		// 	ConnectedAds();
		// }

		// if(PickRewardAds == 1) {
		// 	PlayerPrefs.SetInt("PickRewardBtn", 1);
		// }
		// if(PickRewardAds == 0) {
		// 	PlayerPrefs.SetInt("PickRewardBtn", 1);
		// }

		Time.timeScale = 0.99999f;
}

void Update() {
		CoinsAdsZzz1 = PlayerPrefs.GetInt("CoinsZuzizk",100);
		CoinsAdsZzz2 = PlayerPrefs.GetInt("CoinsAdsZzz",100);
		if(CoinsAdsZzz1 > 9999) {
			CoinsAdsFloat1 = ((float)CoinsAdsZzz1/1000);
			if(CoinsAdsZzz1 > 10000 && CoinsAdsZzz1 < 11000) {
				CoinsAdsText1.text = CoinsAdsFloat1.ToString("F1") + "k";
			}
			else {
				CoinsAdsText1.text = CoinsAdsFloat1.ToString("F0") + "k";
			}
			}
			if(CoinsAdsZzz1 <= 9999) {
				CoinsAdsText1.text = CoinsAdsZzz1.ToString();
			}
		if(CoinsAdsZzz2 > 9999) {
			CoinsAdsFloat2 = ((float)CoinsAdsZzz2/1000);
			if(CoinsAdsZzz2 > 10000 && CoinsAdsZzz2 < 11000) {
				CoinsAdsText2.text = CoinsAdsFloat2.ToString("F1") + "k";
			}
			else {
				CoinsAdsText2.text = CoinsAdsFloat2.ToString("F0") + "k";
			}
			}
			if(CoinsAdsZzz2 <= 9999) {
				CoinsAdsText2.text = CoinsAdsZzz2.ToString();
			}
		CoinsC = PlayerPrefs.GetInt("Coins",0);
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		CoinsShip.text = CoinsC.ToString();
		CoinsCountUpdate.text = CoinsC.ToString();
		RocketC = PlayerPrefs.GetInt("Rocket",5);
		RocketCount.text = RocketC.ToString();
		ArmorC = PlayerPrefs.GetInt("Armor",0);
		ArmorCount.text = ArmorC.ToString();

		TimerCount.text = TimerC.ToString("F0");
		TimerC = PlayerPrefs.GetFloat("Timer", 0);
		// if(TimerC > 0) {
		// 	Timer();
		// }

		// TimerDouble = PlayerPrefs.GetFloat("TimerDouble", 0);
		// if(TimerDouble > 0) {
		// TimerDoubleCoins();
		// }
}

public void UpdateStart() {
	Start();
}

// public void AdsCoinPlusBtn() {
// 		sm.PlaySound(0);
// 		AdsCoinBtn.SetActive(false);
// 		return;
// }

// public void PickRewardBtn() {
// 		TimerC = 60;
// 		CoinsC = PlayerPrefs.GetInt("Coins",0);
// 		CoinsAdsZzz2 = PlayerPrefs.GetInt("CoinsAdsZzz", 0);
// 		CoinsC += CoinsAdsZzz2;
//         PlayerPrefs.SetInt("Coins",CoinsC);
// 		PlayerPrefs.SetInt("GetRewardCoins",0);
// 		PlayerPrefs.SetInt("PickRewardBtn", 1);
//         PlayerPrefs.SetFloat("Timer", TimerC);
//         sm.PlaySound(3);
// 		PickReward.SetActive(false);
// 		WaitAds.SetActive(true);
// }

// void Timer() {
// 		if(TimerC > 0) {
// 			WaitAds.SetActive(true);
// 			TimerC -= Time.deltaTime;
// 			PlayerPrefs.SetFloat("Timer", TimerC);
// 		}
// 		if(TimerC <= 0) {
// 			WaitAds.SetActive(false);
// 			AdsCoinBtn.SetActive(true);
// 		}
// }	

// void TimerDoubleCoins() {
// 		TimerDouble -= Time.deltaTime;
// 		PlayerPrefs.SetFloat("TimerDouble", TimerDouble);
// }	

public void Play() {
		OfforOnMenu(false);
		AboutGame.SetActive(false);
		GameSetting.SetActive(false);
		MenuStore.SetActive(false);
		StoreCategory.SetActive(false);
		BootScreen.SetActive(true);
		Save();
		return;
}

// public void Upgrade() {
// 	UpgradeShip.SetActive(true);
// 	CloseStoreCategory(true);
// 	OfforOnMenu(false);
// 	BGandInfo(false);
// 	sm.PlaySound(0);
// 	return;
// }

public void BackUSBtn() {
	UpgradeShip.SetActive(false);
	StoreCategory.SetActive(true);
	OfforOnMenu(true);
	sm.PlaySound(0);
}

// public void Store() {
// 		sm.PlaySound(0);
// 		if(StoreBtn == true) {
// 			AboutGame.SetActive(false);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			GameSetting.SetActive(false);
// 			CloseStoreCategory(false);
// 			BGandInfo(true);
// 			OptionsBtn = false;
// 			AboutBtn = false;
// 			StoreBtn = false;
// 			ConnectedAds();
// 			return;
// 		}
// 		if(StoreBtn == false) {
// 			AboutGame.SetActive(false);
// 			MenuStore.SetActive(true);
// 			StoreCategory.SetActive(true);
// 			GameSetting.SetActive(false);
// 			BGandInfo(false);
// 			CloseStoreCategory(false);
// 			OptionsBtn = false;
// 			AboutBtn = false;
// 			StoreBtn = true;
// 			return;
// 		}
// }

// public void GameStoreBtn() {
// 			GameStore.SetActive(true);
// 			CloseStoreCategory(true);
// 			BGandInfo(false);
// 			sm.PlaySound(0);
// 			return;
// }
	
// public void StoreRocket() {
// 		if(CoinsC < 200) {
// 			sm.PlaySound(0);
// 		}	
// 		if(CoinsC >= 200) {
// 			CoinsC -= 200;
// 			PlayerPrefs.SetInt("Coins",CoinsC);
// 			RocketC++;
// 			CoinsCount.text = CoinsC.ToString();
// 			CoinsCountGS.text = CoinsC.ToString();
// 			RocketCount.text = RocketC.ToString();
// 			sm.PlaySound(3);
// 			CoinsC = PlayerPrefs.GetInt("Coins",0);
// 			Save();
// 		}
// 			CloseStoreCategory(true);
// 			BGandInfo(false);
// 			return;
// }

// public void StoreArmor() {
// 		if(CoinsC < 750) {
// 			sm.PlaySound(0);
// 		}	
// 		if(CoinsC >= 750) {
// 			CoinsC -= 750;
// 			PlayerPrefs.SetInt("Coins",CoinsC);
// 			ArmorC++;
// 			CoinsCount.text = CoinsC.ToString();
// 			CoinsCountGS.text = CoinsC.ToString();
// 			ArmorCount.text = ArmorC.ToString();
// 			sm.PlaySound(3);
// 			CoinsC = PlayerPrefs.GetInt("Coins",0);
// 			Save();
// 		}
// 			CloseStoreCategory(true);
// 			// BGandInfo(false);
// 			return;
// }

public void BackGSBtn() {
		CoinsCount.text = CoinsC.ToString();
		CoinsCountGS.text = CoinsC.ToString();
		GameStore.SetActive(false);
		StoreBtn = true;
		StoreCategory.SetActive(true);
		sm.PlaySound(0);
} 

// public void ShipStoreBtn() {
// 			ShipStore.SetActive(true);
// 			CloseStoreCategory(true);
// 			OfforOnMenu(false);
// 			BGandInfo(false);
// 			sm.PlaySound(0);
// 			return;
// }

// public void BackSSBtn() {
// 		CoinsCount.text = CoinsC.ToString();
// 		CoinsCountGS.text = CoinsC.ToString();
// 		ShipStore.SetActive(false);
// 		StoreBtn = true;
// 		StoreCategory.SetActive(true);
// 		OfforOnMenu(true);
// 		sm.PlaySound(0);
// } 

// public void PurchasesStoreBtn() {
// 			sm.PlaySound(0);
// 			PurchasesStore.SetActive(true);
// 			AboutGame.SetActive(false);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			GameSetting.SetActive(false);
// 			OfforOnMenu(false);
// 			BGandInfo(false);
// 			OptionsBtn = false;
// 			AboutBtn = false;
// 			StoreBtn = false;
// 			PurchasesBtn = true;
// 			return;
// }

// public void BackPSBtn() {
// 		PurchasesStore.SetActive(false);
// 		PurchasesBtn = false;
// 		StoreCategory.SetActive(true);
// 		sm.PlaySound(0);
// 		BGandInfo(true);
// 		OfforOnMenu(true);
// 		Save();
// 		// ConnectedAds();
// } 

// public void Options() {
// 		sm.PlaySound(0);
// 		if(OptionsBtn == true) {
// 			AboutGame.SetActive(false);
// 			GameSetting.SetActive(false);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			BGandInfo(true);
// 			CloseStoreCategory(false);
// 			StoreBtn = false;
// 			AboutBtn = false;
// 			OptionsBtn = false;
// 			PlayerPrefs.SetFloat("Music",MusicValue.value);
// 			PlayerPrefs.SetFloat("Sound",SoundValue.value);
// 			ConnectedAds();
// 			return;
// 		}
// 		if(OptionsBtn == false) {
// 			AboutGame.SetActive(false);
// 			GameSetting.SetActive(true);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			BGandInfo(false);
// 			CloseStoreCategory(false);
// 			StoreBtn = false;
// 			AboutBtn = false;
// 			OptionsBtn = true;
// 			PlayerPrefs.SetFloat("Music",MusicValue.value);
// 			PlayerPrefs.SetFloat("Sound",SoundValue.value);
// 			return;
// 		}
// }

// public void About() {
// 		sm.PlaySound(0);
// 		if(AboutBtn == true) {
// 			AboutGame.SetActive(false);
// 			GameSetting.SetActive(false);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			BGandInfo(true);
// 			CloseStoreCategory(false);
// 			StoreBtn = false;
// 			OptionsBtn = false;
// 			AboutBtn = false;
// 			ConnectedAds();
// 			return;
// 		}
// 		if(AboutBtn == false) {
// 			AboutGame.SetActive(true);
// 			GameSetting.SetActive(false);
// 			MenuStore.SetActive(false);
// 			StoreCategory.SetActive(false);
// 			BGandInfo(false);
// 			CloseStoreCategory(false);
// 			StoreBtn = false;
// 			OptionsBtn = false;
// 			AboutBtn = true;
// 			return;
// 		}
// }
#if UNITY_ANDROID && !UNITY_EDITOR
private void OnApplicationPause(bool pause) {
	if(pause) {
		Save();
	}
}
#else
private void OnApplicationQuit() {
		Save();
} 
#endif
void Save() {
		PlayerPrefs.SetInt("Coins",CoinsC);
		PlayerPrefs.SetInt("Rocket",RocketC);
		PlayerPrefs.SetInt("Armor",ArmorC);
		PlayerPrefs.SetInt("HighScore",HighScoreC);
		PlayerPrefs.SetFloat("Music",MusicValue.value);
		PlayerPrefs.SetFloat("Sound",SoundValue.value);
}

// void BGandInfo(bool isOnInfo) {
// 	if (isOnInfo == true) {
// 		Information.SetActive(true);
// 		ConnectedAds();
// 	}
// 	if (isOnInfo == false) {
// 		Information.SetActive(false);
// 		AdsInformation.SetActive(false);
// 	}
// }

void OfforOnMenu(bool OfforOn) {
	if(OfforOn == true) {
		StoreLine.SetActive(true);
		GameLogoMenu.SetActive(true);
		PlayMenu.SetActive(true);
		StoreMenu.SetActive(true);
		OptionsMenu.SetActive(true);
		PurchasesMenu.SetActive(true);
		AboutMenu.SetActive(true);
	}
	if(OfforOn == false) {
		StoreLine.SetActive(false);
		Information.SetActive(false);
		AdsInformation.SetActive(false);
		GameLogoMenu.SetActive(false);
		PlayMenu.SetActive(false);
		StoreMenu.SetActive(false);
		OptionsMenu.SetActive(false);
		PurchasesMenu.SetActive(false);
		AboutMenu.SetActive(false);
	}
}

void CloseStoreCategory(bool isOnCategory) {
		if(isOnCategory == true) {
		StoreCategory.SetActive(false);
		AboutBtn = false;
		OptionsBtn = false;
		StoreBtn = true;
		}  
		if(isOnCategory == false) {
		GameStore.SetActive(false);
		ShipStore.SetActive(false);
		UpgradeShip.SetActive(false);
		}
}

// public void ConnectedAds() {
// 	Connected = PlayerPrefs.GetInt("Connected", 0);
// 	Language = PlayerPrefs.GetString("Language", "Start");
// 	if(Connected == 1 && Language != "Start" && StoreBtn == false && OptionsBtn == false && AboutBtn == false && PurchasesBtn == false) {
// 			AdsInformation.SetActive(true);
// 			GetRewardCoins = PlayerPrefs.GetInt("GetRewardCoins",0);
// 			TimerC = PlayerPrefs.GetFloat("Timer", 0);
// 			if(GetRewardCoins == 0 && TimerC <= 0) {
// 				WaitAds.SetActive(false);
// 				PickReward.SetActive(false);
// 				AdsCoinBtn.SetActive(true);
// 			}
// 			if(GetRewardCoins == 1 && TimerC <= 0) {
// 				WaitAds.SetActive(false);
// 				PickReward.SetActive(true);
// 				AdsCoinBtn.SetActive(false);
// 			}
// 			if(TimerC > 0) {
// 				WaitAds.SetActive(true);
// 				PickReward.SetActive(false);
// 				AdsCoinBtn.SetActive(false);
// 			}
// 	}
// 	if(Connected == 0) {
// 			AdsInformation.SetActive(false);
// 	}
// }

// public void GooglePlayPage() {
//     Application.OpenURL(url);	
// }

public void UpdateCoinsZzz() {
	CoinsAds = PlayerPrefs.GetInt("CoinsAds", 100);
    CoinsBonus = PlayerPrefs.GetInt("ShipCoinBonus", 1);
    CoinsAdsZzz1 = CoinsAds*CoinsBonus;
	PlayerPrefs.SetInt("CoinsZuzizk", CoinsAdsZzz1);
}

}