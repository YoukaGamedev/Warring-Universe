using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayLanguage : MonoBehaviour {
	public string Language;
	public Text Loading;
	// Pause
	public Text NamePauseMenu;
	public Text MainMenu;
	public Text MainMenu1;
	public Text MainMenuGameOver;
	public Text Music;
	public Text Sound;
	// Game Over
	public Text GameOver;
	public Text GameOver1;
	public Text YourScore;
	public Text Restart;
	public Text BestScore;
	// Double Coin
	public Text DoubleCoin;
	public Text DoubleCoin1;
	public Text GoAdsForCoins;
	public Text DubleBulbBtn;
	public Text NeDubleBtn;
	public Text DubleNextBtn;

	void Start () {
		Language = PlayerPrefs.GetString("Language", "Start");
		if(Language == "Eng") {
			English();
		}
		if(Language == "Ru") {
			Russian();
		}
	}
	
public void Russian() {
		NamePauseMenu.text = "ПАУЗА";
		MainMenu.text = "МЕНЮ";
		MainMenu1.text = "МЕНЮ";
		MainMenuGameOver.text = "МЕНЮ";
		Music.text = "МУЗЫКА";
		Sound.text = "ЗВУК";
		GameOver.text = "ПОРАЖЕНИЕ";
		GameOver1.text = "ПОРАЖЕНИЕ";
		YourScore.text = "ВАШ СЧЕТ:";
		Restart.text = "ПЕРЕИГРАТЬ";
		BestScore.text = "НОВЫЙ РЕКОРД";
		DoubleCoin.text = "ДВОЙНЫЕ МОНЕТЫ";
		DoubleCoin1.text = "ДВОЙНЫЕ МОНЕТЫ";
		DoubleCoin1.fontSize = 92;
		GoAdsForCoins.text = "ВДВОЕ БОЛЬШЕ МОНЕТ ЗА ПРОСМОТР РЕКЛАМЫ";
		DubleBulbBtn.text = "СМОТРЕТЬ";
		NeDubleBtn.text = "НЕТ";
		DubleNextBtn.text = "ОК";
		// Boot Screen
		Loading.text = "ЗАГРУЗКА";
	}

public void English() {
		NamePauseMenu.text = "PAUSE";
		MainMenu.text = "MENU";
		MainMenu1.text = "MENU";
		MainMenuGameOver.text = "MENU";
		Music.text = "MUSIC";
		Sound.text = "SOUND";
		GameOver.text = "GAME OVER";
		GameOver1.text = "GAME OVER";
		YourScore.text = "YOUR SCORE";
		Restart.text = "RESTART";
		BestScore.text = "BEST SCORE";
		DoubleCoin.text = "DOUBLE COIN";
		DoubleCoin1.text = "DOUBLE COIN";
		DoubleCoin1.fontSize = 93;
		GoAdsForCoins.text = "TWICE MORE COINS FOR REVIEWING ADVERTISING";
		DubleBulbBtn.text = "WATCH";
		NeDubleBtn.text = "NO";
		DubleNextBtn.text = "OK";
		// Boot Screen
		Loading.text = "LOADING";
	}
}
