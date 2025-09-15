// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.Advertisements;

// public class RewardedAdsPlay : MonoBehaviour {
//   public SoundManager sm;
//   public int DoubleCoins;
//   public Text DoubleCoinsText;
//   public GameObject DoubleCoinBtn;
// 	public GameObject NeDoubleCoinBtn;
// 	public GameObject DoubleNextBtn;
//   int CoinsC;
//   int WatchAds;

//   public void ShowRewardedAd()
//   {
//     if (Advertisement.IsReady("rewardedVideo"))
//     {
//       var options = new ShowOptions { resultCallback = HandleShowResult };
//       Advertisement.Show("rewardedVideo", options);
//     }
//   }

//   private void HandleShowResult(ShowResult result)
//   {
//     switch (result)
//     {
//       case ShowResult.Finished:
//         Debug.Log("The ad was successfully shown.");
//         sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();  
// 	  	  CoinsC = PlayerPrefs.GetInt("Coins",0);    
//         WatchAds = PlayerPrefs.GetInt("WatchAds",0);  
//         DoubleCoins = PlayerPrefs.GetInt("CoinsForGame", 0);
//         CoinsC = PlayerPrefs.GetInt("Coins",0);  
//         CoinsC += DoubleCoins;
//         DoubleCoins += DoubleCoins;
//         DoubleCoinsText.text = DoubleCoins.ToString();
// 		    WatchAds++;
//         PlayerPrefs.SetInt("WatchAds",WatchAds);  
//         PlayerPrefs.SetInt("Coins",CoinsC); 
//         DoubleCoinBtn.SetActive(false);
// 		    NeDoubleCoinBtn.SetActive(false);
// 		    DoubleNextBtn.SetActive(true);
//         PlayerPrefs.SetFloat("TimerDouble", 120);
//         sm.PlaySound(4);
//         break;
//       case ShowResult.Skipped:
//         Debug.Log("The ad was skipped before reaching the end.");
//         break;
//       case ShowResult.Failed:
//         Debug.LogError("The ad failed to be shown.");
//         break;
//     }
//   }
// }