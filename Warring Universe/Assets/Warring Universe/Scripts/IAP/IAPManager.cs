using System;
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine.Purchasing;
// using UnityEngine.Purchasing.Extension; // ✅ Tambahkan ini

    public class IAPManager : MonoBehaviour
    {
        // private static IStoreController m_StoreController;          
        // private static IExtensionProvider m_StoreExtensionProvider; 
        public static string Product_Coins10k = "coins10";   
        public static string Product_Coins50k = "coins50";
		public static string Product_Coins100k = "coins100";   
		public static string Product_Coins250k = "coins250";   
		public static string Product_Coins500k = "coins500";   
		public static string Product_Coins1000k = "coins1000";   
		int CoinsC;
		int RocketC;
		int ArmorC;
        bool Purch = false;
        public GameObject PurchasesStore;
        public GameObject Thanks;
        public SoundManager sm;
        
        void Start()
        {
            sm = GameObject.Find("PlayZone").GetComponent<SoundManager>();
            // if (m_StoreController == null)
            // {
            //     InitializePurchasing();
            // }
        }
        
        // public void InitializePurchasing() 
        // {
        //     if (IsInitialized())
        //     {
        //         return;
        //     }
            
        //     var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        //     builder.AddProduct(Product_Coins10k, ProductType.Consumable);
        //     builder.AddProduct(Product_Coins50k, ProductType.Consumable);
        //     builder.AddProduct(Product_Coins100k, ProductType.Consumable);
        //     builder.AddProduct(Product_Coins250k, ProductType.Consumable);
        //     builder.AddProduct(Product_Coins500k, ProductType.Consumable);
        //     builder.AddProduct(Product_Coins1000k, ProductType.Consumable);
            
        //     // UnityPurchasing.Initialize(this, builder);
        // }
        
        
        // private bool IsInitialized()
        // {
        //     // Only say we are initialized if both the Purchasing references are set.
        //     return m_StoreController != null && m_StoreExtensionProvider != null;
        // }
        
        
        public void UpdateInt() {
            CoinsC = PlayerPrefs.GetInt("Coins",0);
			RocketC = PlayerPrefs.GetInt("Rocket",5);
			ArmorC = PlayerPrefs.GetInt("Armor",0);
        }

        // public void BuyCoins10k()
        // {
        //     BuyProductID(Product_Coins10k);
        // }

		// public void BuyCoins50k()
        // {
        //     BuyProductID(Product_Coins50k);
        // }

		// public void BuyCoins100k()
        // {
        //     BuyProductID(Product_Coins100k);
        // }

		// public void BuyCoins250k()
        // {
        //     BuyProductID(Product_Coins250k);
        // }

		// public void BuyCoins500k()
        // {
        //     BuyProductID(Product_Coins500k);
        // }

		// public void BuyCoins1000k()
        // {
        //     BuyProductID(Product_Coins1000k);
        // }
        
        // void BuyProductID(string productId)
        // {
        //     if (IsInitialized())
        //     {
        //         Product product = m_StoreController.products.WithID(productId);
                
        //         if (product != null && product.availableToPurchase)
        //         {
        //             Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
        //             m_StoreController.InitiatePurchase(product);
        //         }
        //         else
        //         {
        //             Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
        //         }
        //     }
        //     else
        //     {
        //         Debug.Log("BuyProductID FAIL. Not initialized.");
        //     }
        // }
        
        // public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        // {
        //     // Purchasing has succeeded initializing. Collect our Purchasing references.
        //     Debug.Log("OnInitialized: PASS");
            
        //     // Overall Purchasing system, configured with products for this application.
        //     m_StoreController = controller;
        //     // Store specific subsystem, for accessing device-specific store features.
        //     m_StoreExtensionProvider = extensions;
        // }
        
        
        // public void OnInitializeFailed(InitializationFailureReason error)
        // {
        //     // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
        //     Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
        // }
        
        
        // public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) 
        // {
        //     // A consumable product has been purchased by this user.
        //     if (String.Equals(args.purchasedProduct.definition.id, Product_Coins10k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
		// 		CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 10000;
		// 		RocketC += 5;
		// 		ArmorC += 1;
        //         PurchThanks();
        //         Save();
        //         sm.PlaySound(3);
        //     }
		// 	else if (String.Equals(args.purchasedProduct.definition.id, Product_Coins50k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
		// 		CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 50000;
		// 		RocketC += 25;
		// 		ArmorC += 5;
        //         PurchThanks();
        //         Save();
        //         sm.PlaySound(3);
        //     }
		// 	else if (String.Equals(args.purchasedProduct.definition.id, Product_Coins100k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
    	// 		CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 100000;
		// 		RocketC += 75;
		// 		ArmorC += 15;
        //         PurchThanks();
        //         Save();
        //         sm.PlaySound(3);
        //     }
		// 	else if (String.Equals(args.purchasedProduct.definition.id, Product_Coins250k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        //        	CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 250000;
		// 		RocketC += 150;
		// 		ArmorC += 30;
        //         PurchThanks();
        //         Save();
        //         sm.PlaySound(3);
        //     }
		// 	else if (String.Equals(args.purchasedProduct.definition.id, Product_Coins500k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        //         CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 500000;
		// 		RocketC += 250;
		// 		ArmorC += 50;
        //         PurchThanks();
        //         Save();
        //         sm.PlaySound(3);
        //     }
		// 	else if (String.Equals(args.purchasedProduct.definition.id, Product_Coins1000k, StringComparison.Ordinal))
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
		// 		CoinsC = PlayerPrefs.GetInt("Coins",0);
		// 	    RocketC = PlayerPrefs.GetInt("Rocket",5);
		// 	    ArmorC = PlayerPrefs.GetInt("Armor",0);
        //         CoinsC += 1000000;
		// 		RocketC += 500;
		// 		ArmorC += 100;
        //         PurchThanks();
		// 		Save();
        //         sm.PlaySound(3);
        //     }
        //     else 
        //     {
        //         Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
        //     }

        //     // Return a flag indicating whether this product has completely been received, or if the application needs 
        //     // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
        //     // saving purchased products to the cloud, and when that save is delayed. 
        //     return PurchaseProcessingResult.Complete;
        // }
        
        
        // public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        // {
        //     // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
        //     // this reason with the user to guide their troubleshooting actions.
        //     Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
        // }

        // public void PurchThanks() {
        //     sm.PlaySound(0);
        //     if(Purch == true) {
        //         PurchasesStore.SetActive(true);
        //         Thanks.SetActive(false);
        //         Purch = false;
        //         return;
        //     }
        //     if(Purch == false) {
        //         PurchasesStore.SetActive(false);
        //         Thanks.SetActive(true);
        //         Purch = true;
        //         return;
        //     }
        // }

        void Save() {
            PlayerPrefs.SetInt("Coins",CoinsC);
			PlayerPrefs.SetInt("Rocket",RocketC);
			PlayerPrefs.SetInt("Armor",ArmorC);
        }
    }
