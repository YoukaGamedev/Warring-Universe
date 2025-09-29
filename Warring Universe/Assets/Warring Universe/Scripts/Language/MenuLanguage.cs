using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuLanguage : MonoBehaviour {

	// Parameters
	public string VersionGame;
	public string Language;
	public GameObject LanguageStartPage;
	public GameObject RuChek;
	public GameObject EngChek;
	public GameObject RuChekStart;
	public GameObject EngChekStart;
	public SoundManager sm;
	// Information
	public Text HighScore;
	public Text SelectedShip;
	// Wait Ads
	public Text GetReward;
	public Text WaitText;
	public Text SecText;
	// Play
	public Text Play; 
	public Text Play1;
	// Store
	public Text Store;
	public Text Store1;
	// Select Category
	public Text SelectCategory;
	public Text SelectCategory1;
	public Text GameStore;
	public Text ShipStore;
	public Text UpgradeShipStore;
	// Game Store
	public Text GSGameStore;
	public Text GSGameStore1;
	public Text BackGS;
	// Ship Store
	public Text SSShipStore;
	public Text SSShipStore1;
	public Text SSParametersShip;
	public Text PlsSelectShip;
	public Text BuyBtnText;
	public Text SelectBtnText;
	public Text SelectedBtnText;
	public Text BackSS;
	// Purchases Store
	public Text PurchasesStore;
	public Text PurchasesStore1;
	public Text PSPurchasesStore;
	public Text PSPurchasesStore1;
	public Text Thanks;
	public Text BackPS;
	// Options
	public Text Options;
	public Text Options1;
	public Text GameSettings;
	public Text GameSettings1;
	public Text Music;
	public Text Sound;
	public Text LanguageTxt;
	// About
	public Text About;
	public Text About1;
	public Text AboutGame;
	public Text AboutGame1;
	public Text MoreGame;
	public Text Developer;
	public Text VersionGameTxt;
	// Upgrade
	public Text UpgradeShip;
	public Text UpgradeShip1;
	public Text UPParametersShip;
	public Text UpgradeShipOrBonusText;
	public Text InformationUpgradeText;
	public Text ShipPage;
	public Text BonusesPage;
	public Text BackUS;
	public Text Loading;
	int ConAds;
	public MainMenu Menu;

	void Start () {
		VersionGame = "1.5.8";
		sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
		// ConAds = PlayerPrefs.GetInt("ConAds", 0);
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Start") {
			EngChek.SetActive(false);
			RuChek.SetActive(false);
		}
		if(Language == "Eng") {
			English();
			EngChek.SetActive(true);
			RuChek.SetActive(false);
		}
		if(Language == "Ru") {
			Russian();
			RuChek.SetActive(true);
			EngChek.SetActive(false);
		}
	}

public void RussianStart() {
		RuChekStart.SetActive(true);
		EngChekStart.SetActive(false);
		RuChek.SetActive(true);
		EngChek.SetActive(false);
		Language = "Ru";
		PlayerPrefs.SetString("Language", Language);
		Russian();
		LanguageStartPage.SetActive(false);
		// // if(ConAds == 0) {
		// // PlayerPrefs.SetInt("ConAds", 1);
		// // Menu.ConnectedAds();
		// }
}
	
public void Russian() {
		if(Language == "Eng") {
		sm.PlaySound(0);
		RuChek.SetActive(true);
		EngChek.SetActive(false);
		Language = "Ru";
		PlayerPrefs.SetString("Language", Language);
		}
		// Information
		HighScore.text = "РЕКОРД";
		SelectedShip.text = "ВЫБРАННЫЙ КОРАБЛЬ:";
		// Wait Ads
		// GetReward.text = "ПОЛУЧИТЬ НАГРАДУ";
		// GetReward.fontSize = 33;
		// WaitText.text = "ПОЖАЛУЙСТА ПОДОЖДИТЕ";
		// WaitText.fontSize = 27;
		// SecText.text = "СЕК";
		// Play
		Play.text = "ИГРАТЬ";
		Play1.text = "ИГРАТЬ";
		// Store
		Store.text = "МАГАЗИН";
		Store1.text = "МАГАЗИН";
		SelectCategory.text = "ВЫБЕРИТЕ КАТЕГОРИЮ";
		SelectCategory1.text = "ВЫБЕРИТЕ КАТЕГОРИЮ";
		GameStore.text = "ИГРОВОЙ МАГАЗИН";
		ShipStore.text = "ПОКУПКА КОРАБЛЕЙ";
		UpgradeShipStore.text = "УЛУЧШЕНИЯ КОРАБЛЯ";
		// Game Store
		GSGameStore.text = "ИГРОВОЙ МАГАЗИН";
		GSGameStore1.text = "ИГРОВОЙ МАГАЗИН";
		BackGS.text = "НАЗАД";
		// Ship Store
		SSShipStore.text = "ПОКУПКА КОРАБЛЕЙ";
		SSShipStore1.text = "ПОКУПКА КОРАБЛЕЙ";
		SSShipStore1.fontSize = 92;
		SSParametersShip.text = "ПАРАМЕТРЫ";
		BuyBtnText.text = "КУПИТЬ";
		SelectBtnText.text = "ВЫБРАТЬ";
		SelectedBtnText.text = "ВЫБРАННЫЙ";
		PlsSelectShip.text = "ВЫБЕРИТЕ КОРАБЛЬ";
		BackSS.text = "НАЗАД";
		// Purchases Store
		PurchasesStore.text = "ПОКУПКИ";
		PurchasesStore1.text = "ПОКУПКИ";
		PSPurchasesStore.text = "ВНУТРИИГРОВЫЕ ПОКУПКИ";
		PSPurchasesStore1.text = "ВНУТРИИГРОВЫЕ ПОКУПКИ";
		Thanks.text = "СПАСИБО ЗА ПОДДЕРЖКУ!";
		BackPS.text = "НАЗАД";
		// Options
		Options.text = "НАСТРОЙКИ";
		Options.fontSize = 75;
		Options1.text = "НАСТРОЙКИ";
		Options1.fontSize = 78;
		GameSettings.text = "ИГРОВЫЕ НАСТРОЙКИ";
		GameSettings1.text = "ИГРОВЫЕ НАСТРОЙКИ";
		Music.text = "МУЗЫКА";
		Sound.text = "ЗВУК";
		LanguageTxt.text = "ЯЗЫК";
		// About
		About.text = "О ИГРЕ";
		About1.text = "О ИГРЕ";
		AboutGame.text = "О ИГРЕ";
		AboutGame1.text = "О ИГРЕ";
		MoreGame.text = "БОЛЬШЕ НАШИХ ИГР:";
		Developer.text = "РАЗРАБОТЧИК";
		VersionGameTxt.text = "ВЕРСИЯ: " + VersionGame;
		// Upgrade
		UpgradeShip.text = "УЛУЧШЕНИЯ";
		UpgradeShip1.text = "УЛУЧШЕНИЯ";
		UPParametersShip.text = "ПАРАМЕТРЫ";
		InformationUpgradeText.text = "ВЫБЕРИТЕ УЛУЧШЕНИЕ, ЧТОБЫ ПОЛУЧИТЬ О НЕМ ИНФОРМАЦИЮ";
		UpgradeShipOrBonusText.text = "УЛУЧШЕНИЕ КОРАБЛЯ";
		ShipPage.text = "КОРАБЛЬ";	
		BonusesPage.text = "БОНУСЫ";
		BackUS.text = "НАЗАД";
		// Boot Screen
		Loading.text = "ЗАГРУЗКА";
	}

public void EnglishStart() {
		EngChek.SetActive(true);
		RuChek.SetActive(false);
		EngChekStart.SetActive(true);
		RuChekStart.SetActive(false);
		English();
		Language = "Eng";
		PlayerPrefs.SetString("Language", Language);
		LanguageStartPage.SetActive(false);
		// if(ConAds == 0) {
		// PlayerPrefs.SetInt("ConAds", 1);
		// Menu.ConnectedAds();
		// }
}
public void English() {
		if(Language == "Ru") {
		sm.PlaySound(0);
		EngChek.SetActive(true);
		RuChek.SetActive(false);
		Language = "Eng";
		PlayerPrefs.SetString("Language", Language);
		}
		LanguageStartPage.SetActive(false);
		// Information
		HighScore.text = "HIGH SCORE";
		SelectedShip.text = "SELECTED SHIP:";
		// Wait Ads
		// GetReward.text = "GET REWARD";
		// GetReward.fontSize = 35;
		// WaitText.text = "PLEASE WAIT";
		// WaitText.fontSize = 35;
		// SecText.text = "SEC";
		// Play
		Play.text = "PLAY";
		Play1.text = "PLAY";
		// Store
		Store.text = "STORE";
		Store1.text = "STORE";
		SelectCategory.text = "SELECT CATEGORY";
		SelectCategory1.text = "SELECT CATEGORY";
		GameStore.text = "GAME STORE";
		ShipStore.text = "SHIP STORE";
		UpgradeShipStore.text = "UPGRADES SHIP";
		// Game Store
		GSGameStore.text = "GAME STORE";
		GSGameStore1.text = "GAME STORE";
		BackGS.text = "BACK";
		// Ship Store
		SSShipStore.text = "SHIP STORE";
		SSShipStore1.text = "SHIP STORE";
		SSParametersShip.text = "PARAMETERS";
		BuyBtnText.text = "BUY";
		SelectBtnText.text = "SELECT";
		SelectedBtnText.text = "SELECTED";
		PlsSelectShip.text = "PLEASE SELECT SHIP";
		BackSS.text = "BACK";
		// Purchases Store
		PurchasesStore.text = "PURCHASES";
		PurchasesStore1.text = "PURCHASES";
		PSPurchasesStore.text = "PURCHASES STORE";
		PSPurchasesStore1.text = "PURCHASES STORE";
		Thanks.text = "THANKS FOR THE SUPPORT!";
		BackPS.text = "BACK";
		// Options
		Options.text = "OPTIONS";
		Options.fontSize = 80;
		Options1.text = "OPTIONS";
		Options1.fontSize = 83;
		GameSettings.text = "GAME SETTINGS";
		GameSettings1.text = "GAME SETTINGS";
		Music.text = "MUSIC";
		Sound.text = "SOUND";
		LanguageTxt.text = "LANGUAGE";
		// About
		About.text = "ABOUT";
		About1.text = "ABOUT";
		AboutGame.text = "ABOUT GAME";
		AboutGame1.text = "ABOUT GAME";
		MoreGame.text = "MORE OF OUR GAMES:";
		Developer.text = "DEVELOPER";
		VersionGameTxt.text = "VERSION: " + VersionGame;
		// Upgrade
		UpgradeShip.text = "UPGRADE SHIP";
		UpgradeShip1.text = "UPGRADE SHIP";
		UPParametersShip.text = "PARAMETERS";
		InformationUpgradeText.text = "SELECT IMPROVEMENT TO GET INFORMATION";
		UpgradeShipOrBonusText.text = "UPGRADE SHIP";
		ShipPage.text = "SHIP";	
		BonusesPage.text = "BONUSES";
		BackUS.text = "BACK";
		// Boot Screen
		Loading.text = "LOADING";
	}
}
