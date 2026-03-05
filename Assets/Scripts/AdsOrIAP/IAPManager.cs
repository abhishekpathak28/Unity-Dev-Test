using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using TMPro;
using System.Collections.Generic;
public class IAPManager : MonoBehaviour
{
    public string removeAdId = "com.prefabhishek.cardfactory.removeads"; // Temporary Id
    public string coinPackId ="com.prefabhishek.cardfactory.coins_1000"; // tempId
    public TextMeshProUGUI removeAdsPriceText;
    private StoreController storeController;
    
    private async void Start()
    {
        if (removeAdsPriceText != null) removeAdsPriceText.text = "Loading...";
        storeController = UnityIAPServices.StoreController();
        //  storeController.OnPurchaseConfirmed +=StoreController_OnPurchaseConfirmed;
         storeController.OnPurchaseFailed += StoreController_OnPurchaseFailed;
        //  storeController.OnProductsFetched += StoreController_OnPurchasesFetched;
         await storeController.Connect();

         List<ProductDefinition> products = new List<ProductDefinition>
         {
             new ProductDefinition(removeAdId,ProductType.NonConsumable),
             new ProductDefinition(coinPackId,ProductType.Consumable)
         };

         storeController.FetchProducts(products);
         storeController.FetchPurchases();
         Debug.Log("Unity IAP v5 Initialized Successfully!");

    }
    private void StoreController_OnPurchaseConfirmed(Product product)
    {
        if(product.definition.id == removeAdId)
        {
            Debug.Log("Remove Ads Purchased!");
            // AdManager.Instance.DisableAds();
        }
        else if (product.definition.id == coinPackId)
        {
            Debug.Log("Coins Purchased!");
            // GameManager.Instance.AddCoins(1000);
        }
    }
    private void StoreController_OnPurchasesFetched(Orders orders)
    {
        // This is the V5 way to securely verify previous non-consumable purchases!
        // The Orders object contains a filterable collection of all deferred, pending, and completed orders returned by the app store.
        Debug.Log("Past purchases fetched. Checking for Remove Ads ownership...");
    }
    private void StoreController_OnPurchaseFailed(FailedOrder failedOrder)
    {
        Debug.LogError("Purchase Failed!");
    }
}
