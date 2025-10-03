// using System;
// using System.Globalization;
// using System.Collections;
// using System.Collections.Generic;
// using System.Net;
// using System.Net.NetworkInformation;
// using UnityEngine.UI;
// using UnityEngine;
// // using GooglePlayGames;
// // using GooglePlayGames.BasicApi;
// using UnityEngine.SocialPlatforms;

// public class GooglePlayServices : MonoBehaviour {

// // Achievements
// 	// Start Game
// string Language;
// private const string Welcome = "CgkIw7anur4LEAIQAg";
// private const string FirstGame = "CgkIw7anur4LEAIQHA";
// 	// Score
// int Score;
// private const string Score5k = "CgkIw7anur4LEAIQAw";
// private const string Score25k = "CgkIw7anur4LEAIQBA";
// private const string Score250k = "CgkIw7anur4LEAIQBQ";
// private const string Score1000k = "CgkIw7anur4LEAIQBg";
// 	// Coins
// int Coins;
// private const string Coins100 = "CgkIw7anur4LEAIQBw";
// private const string Coins1k  = "CgkIw7anur4LEAIQCA";
// private const string Coins10k  = "CgkIw7anur4LEAIQCQ";
// private const string Coins100k  = "CgkIw7anur4LEAIQCg";
// private const string Coins1000k  = "CgkIw7anur4LEAIQCw";
// 	// Kills Enemy
// int KillsEnemy;
// private const string KillEnemy500 = "CgkIw7anur4LEAIQDA";
// private const string KillEnemy5000 = "CgkIw7anur4LEAIQDQ";
// private const string KillEnemy50000  = "CgkIw7anur4LEAIQDg";
// 	// Bang Meteorites
// int BangMeteorites;
// private const string BangMeteorite10 = "CgkIw7anur4LEAIQDw";
// private const string BangMeteorite50 = "CgkIw7anur4LEAIQEA";
// private const string BangMeteorite250 = "CgkIw7anur4LEAIQEQ";
// 	// Play Game
// int PlayGame;
// private const string PlayedGame10 = "CgkIw7anur4LEAIQEg";
// private const string PlayedGame50 = "CgkIw7anur4LEAIQEw";
// private const string PlayedGame250 = "CgkIw7anur4LEAIQFA";
// 	// Buy Ships
// int Hawk;
// int Osprey;
// int Eagle;
// int Falcon;
// private const string CollectorHawk = "CgkIw7anur4LEAIQFQ";
// private const string CollectorOsprey = "CgkIw7anur4LEAIQFg";
// private const string CollectorEagle = "CgkIw7anur4LEAIQGw";
// private const string CollectorFalcon = "CgkIw7anur4LEAIQFw";
// 	// Watch Ads
// int WatchAds;
// private const string WatchAds10 = "CgkIw7anur4LEAIQGA";
// private const string WatchAds50 = "CgkIw7anur4LEAIQGQ";
// private const string WatchAds100 = "CgkIw7anur4LEAIQGg";
// // LeaderBoard
// private const string LeaderBoardS = "CgkIw7anur4LEAIQAQ";
// int ScoreLeaderBoard;
// private const string LeaderBoardK = "CgkIw7anur4LEAIQHQ";
// int KillsLeaderBoard;
// private const string LeaderBoardLVLs = "CgkIw7anur4LEAIQHg";
// int LevelsLeaderBoard;
// // Connected
// public MainMenu Menu;
// int ConAds;

// IEnumerator CheckInternetConnection(Action<bool> action){
//         WWW www = new WWW("http://google.com");
//         yield return www;
//         yield return new WaitForSeconds (1);
//         if (www.error != null) {
//             action (false);
//             print("NeMolodec ;(");
// 			PlayerPrefs.SetInt("Connected", 0);
// 			// Menu.ConnectedAds();
// 		} else {
//             action (true);
//             print("Molodec ;)");
// 			PlayerPrefs.SetInt("Connected", 1);
// 			ConAds = PlayerPrefs.GetInt("ConAds", 0);
// 			if(ConAds == 1) {
// 			// Menu.ConnectedAds();
// 			}
//         }
// }

// void Start () {
// 	//Internet Connected
// 	StartCoroutine(CheckInternetConnection((isConnected)=>{
//         // Connection!
//     }));
		
// 	Connection();
// }

// public void UpdateStart() {
// 		StartAchivments();
// }

// void Connection() {
// 		// PlayGamesPlatform.Activate();
// 		Social.localUser.Authenticate((bool success) => {
//         	if(success) {
// 				print("Welcome!");
// 				StartLeaderBoards();
// 				StartAchivments();
// 			} 
// 			else {
// 				print("Error!?");
// 			} 
//     	}); 
// }

// void StartLeaderBoards() {
// 		// LeaderBoard Score
// 		ScoreLeaderBoard = PlayerPrefs.GetInt("HighScore",0);
// 		Social.ReportScore(ScoreLeaderBoard, LeaderBoardS, (bool success) => {
// 		if(success) print("Best Score!");
// 		});

// 		// LeaderBoard Kills
// 		KillsLeaderBoard = PlayerPrefs.GetInt("KillsEnemy",0);
// 		Social.ReportScore(KillsLeaderBoard, LeaderBoardK, (bool success) => {
// 		if(success) print("Kills Counter!");
// 		});

// 		// LeaderBoard Levels
// 		LevelsLeaderBoard = PlayerPrefs.GetInt("LVLs",1);
// 		Social.ReportScore(LevelsLeaderBoard, LeaderBoardLVLs, (bool success) => {
// 		if(success) print("Levels Counter!");
// 		});
// }

// void StartAchivments() {
// 		// Achivments
// 			// Start Game
// 			Language = PlayerPrefs.GetString("Language", "Start");
// 			if(Language != "Start") GetAchivments(Welcome);
// 			PlayGame = PlayerPrefs.GetInt("PlayGame",0);
// 			if(PlayGame >= 1) GetAchivments(FirstGame);
// 			// Score
// 			Score = PlayerPrefs.GetInt("HighScore",0);
// 			if(Score >= 5000) GetAchivments(Score5k);
// 			if(Score >= 25000) GetAchivments(Score25k);
// 			if(Score >= 250000) GetAchivments(Score250k);
// 			if(Score >= 1000000) GetAchivments(Score1000k);
// 			// Coins
// 			Coins = PlayerPrefs.GetInt("Coins",0);
// 			if(Coins >= 100) GetAchivments(Coins100);
// 			if(Coins >= 1000) GetAchivments(Coins1k);
// 			if(Coins >= 10000) GetAchivments(Coins10k);
// 			if(Coins >= 100000) GetAchivments(Coins100k);
// 			if(Coins >= 1000000) GetAchivments(Coins1000k);
// 			// Kills Enemy
// 			KillsEnemy = PlayerPrefs.GetInt("KillsEnemy",0);
// 			if(KillsEnemy >= 500) GetAchivments(KillEnemy500);
// 			if(KillsEnemy >= 5000) GetAchivments(KillEnemy5000);
// 			if(KillsEnemy >= 50000) GetAchivments(KillEnemy50000);
// 			// Bang Meteorites
// 			BangMeteorites = PlayerPrefs.GetInt("BangMeteorites",0);
// 			if(BangMeteorites >= 10) GetAchivments(BangMeteorite10);
// 			if(BangMeteorites >= 50) GetAchivments(BangMeteorite50);
// 			if(BangMeteorites >= 250) GetAchivments(BangMeteorite250);
// 			// Play Game
// 			PlayGame = PlayerPrefs.GetInt("PlayGame",0);
// 			if(PlayGame >= 10) GetAchivments(PlayedGame10);
// 			if(PlayGame >= 50) GetAchivments(PlayedGame50);
// 			if(PlayGame >= 250) GetAchivments(PlayedGame250);
// 			// Buy Ships
// 			Hawk = PlayerPrefs.GetInt("HawkAchievement", 1);
// 			Osprey = PlayerPrefs.GetInt("OspreyAchievement", 0);
// 			Eagle = PlayerPrefs.GetInt("EagleAchievement", 0);
// 			Falcon = PlayerPrefs.GetInt("FalconAchievement", 0);
// 			if(Hawk == 3) GetAchivments(CollectorHawk);
// 			if(Osprey == 3) GetAchivments(CollectorOsprey);
// 			if(Eagle == 3) GetAchivments(CollectorEagle);
// 			if(Falcon == 3) GetAchivments(CollectorFalcon);
// 			// Watch Ads
// 			WatchAds = PlayerPrefs.GetInt("WatchAds",0);  
// 			if(WatchAds >= 10) GetAchivments(WatchAds10);
// 			if(WatchAds >= 50) GetAchivments(WatchAds50);
// 			if(WatchAds >= 100) GetAchivments(WatchAds100);
// }

// public void AchivmentButton() {
// 		Social.ShowAchievementsUI();
// }

// public void LeaderBoardButton() {
// 		Social.ShowLeaderboardUI();
// }

// private void GetAchivments(string id) {
// 		Social.ReportProgress(id, 100.0f, (bool success) => {
//       	if(success) print("Great!" + id);
//     	});
// }

// // void OnApplicationQuit() {
// // 		PlayerPrefs.SetInt("Connected", 0);
// // 		PlayGamesPlatform.Instance.SignOut();
// // }

// }
