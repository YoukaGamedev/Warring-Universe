// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.Advertisements;

// public class RewardedAdsMenu : MonoBehaviour {
//   public SoundManager sm;
// 	public GameObject PickReward;
//   int CoinsBonus;
//   int CoinsAds;
//   int WatchAds;
//   int CoinsAdsZzz;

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
//         WatchAds = PlayerPrefs.GetInt("WatchAds",0);  
//         CoinsAds = PlayerPrefs.GetInt("CoinsAds", 100);
//         CoinsBonus = PlayerPrefs.GetInt("ShipCoinBonus", 1);
//         CoinsAdsZzz = CoinsAds*CoinsBonus;
//         PlayerPrefs.SetInt("CoinsAdsZzz", CoinsAdsZzz);
// 	      PickReward.SetActive(true);
//         WatchAds++;
//         PlayerPrefs.SetInt("GetRewardCoins",1);
//         PlayerPrefs.SetInt("WatchAds",WatchAds);  
//         sm.PlaySound(0);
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