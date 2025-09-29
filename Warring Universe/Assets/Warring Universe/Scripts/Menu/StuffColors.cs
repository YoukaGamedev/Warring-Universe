using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StuffColors : MonoBehaviour {

int SaveSelectedShipMenu;
int ColorSelectMenu;
public bool StoreBtn = false;
public bool GameStoreBtn = false;
public bool ShipStoreBtn = false;
public bool UpgradeStoreBtn = false;
public bool OptionsBtn = false;
public bool AboutBtn = false;
public MainMenu Menu;

public void ShipColors() {
	// Color - Selected Ship
	SaveSelectedShipMenu = PlayerPrefs.GetInt("SaveSelectedShipMenu", 1);
	ColorSelectMenu = SaveSelectedShipMenu - 1;
	PlayerPrefs.SetInt("ColorSelectMenu", ColorSelectMenu);
	// Menu.ConnectedAds();
}

// public void Store() {
// 	//White
// 	if(StoreBtn == true) {
// 		ShipColors();
// 		StoreBtn = false;
// 		Menu.ConnectedAds();
// 		return;
// 	}
// 	if(StoreBtn == false) {
// 		PlayerPrefs.SetInt("ColorSelectMenu", 6);
// 		StoreBtn = true;
// 		OptionsBtn = false;
// 		AboutBtn = false;
// 		return;
// 	}
// }

public void GameStore() {
	// Gold
	if(GameStoreBtn == true) {
		PlayerPrefs.SetInt("ColorSelectMenu", 6);
		GameStoreBtn = false;
		return;
	}
	if(GameStoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 2);
		GameStoreBtn = true;
		return;
	}
}

public void ShipStore() {
	// Blue
	if(ShipStoreBtn == true) {
		PlayerPrefs.SetInt("ColorSelectMenu", 6);
		ShipStoreBtn = false;
		return;
	}
	if(ShipStoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 0);
		ShipStoreBtn = true;
		return;
	}
}

public void UpgradeStore() {
	// Purple
	if(UpgradeStoreBtn == true) {
		PlayerPrefs.SetInt("ColorSelectMenu", 6);
		UpgradeStoreBtn = false;
		return;
	}
	if(UpgradeStoreBtn == false) {
		PlayerPrefs.SetInt("ColorSelectMenu", 5);
		UpgradeStoreBtn = true;
		return;
	}
}

// public void Settings() {
// 	// Green
// 	if(OptionsBtn == true) {
// 		ShipColors();
// 		OptionsBtn = false;
// 		Menu.ConnectedAds();
// 		return;
// 	}
// 	if(OptionsBtn == false) {
// 		PlayerPrefs.SetInt("ColorSelectMenu", 1);
// 		OptionsBtn = true;
// 		StoreBtn = false;
// 		AboutBtn = false;
// 		GameStoreBtn = false;
// 		ShipStoreBtn = false;
// 		UpgradeStoreBtn = false;
// 		return;
// 	}
// }

public void Purchases() {
	// Pink
	PlayerPrefs.SetInt("ColorSelectMenu", 3);
	StoreBtn = false;
	GameStoreBtn = false;
	ShipStoreBtn = false;
	UpgradeStoreBtn = false;
	OptionsBtn = false;
	AboutBtn = false;
}

// public void About() {
// 	// Red
// 	if(AboutBtn == true) {
// 		ShipColors();
// 		AboutBtn = false;
// 		Menu.ConnectedAds();
// 		return;
// 	}
// 	if(AboutBtn == false) {
// 		PlayerPrefs.SetInt("ColorSelectMenu", 4);
// 		AboutBtn = true;
// 		StoreBtn = false;
// 		OptionsBtn = false;
// 		GameStoreBtn = false;
// 		ShipStoreBtn = false;
// 		UpgradeStoreBtn = false;
// 		return;
// 	}
// }

}
