// Scripts/UI/UIRootController.cs
// One consolidated UI controller that handles:
// - Enter Shop button / open-close base container
// - Shop <-> Inventory toggle, header text, top buttons visibility
// - Coins and capacity live text
// - Building shop/inventory lists using ItemButtonBinder prefab
// - Item basic description with: Is Stackable (Yes/No) and Available count
// - Proceed to Buy/Sell panel with +/- clamped by stock/coins/weight/stack
// - Correct price visibility per context (Buy in Shop, Sell in Inventory)
// - Category filtering 
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum UIPanelMode { Hidden, Shop, Inventory }

public class UIRootController : MonoBehaviour
{
    //[Header("Context")]
    private GameContext game;
    // If you need AudioManager reference, uncomment the next line
     private AudioManager audioManager;

    [Header("Top bar")]
    public TMP_Text headerText;
    public TMP_Text coinsText;
    public TMP_Text capacityText;
    public Button refreshShopButton;  // visible only in Shop
    public Button gatherResButton;    // visible only in Inventory
    public Button toggleButtonLeft;   // "<"
    public Button toggleButtonRight;  // ">"
    public Button exitButton;         // "X"
    public Button enterShopButton;    // initial button

    [Header("Panels root")]
    public GameObject baseContainer;
    public GameObject shopPanel;
    public GameObject inventoryPanel;
    public GameObject descriptionPanel;
    public GameObject buySellPanel;

    [Header("Lists")]
    public Transform shopListContent;
    public Transform inventoryListContent;
    public GameObject listItemPrefab;         // prefab with ItemButtonBinder

    [Header("Description (basic)")]
    public Image descIcon;
    public TMP_Text descName;
    public TMP_Text descType;
    public TMP_Text descWeight;
    public TMP_Text descIsStackable;  // displays "Yes" or "No"
    public TMP_Text descAvailable;    // displays available count
    public TMP_Text descBuy;          // visible in Shop
    public TMP_Text r_descBuy;          // visible in Shop
    public TMP_Text descSell;         // visible in Inventory
    public TMP_Text r_descSell;         // visible in Inventory
    public TMP_Text descNotes;
    public Button descProceedButton;

    [Header("Buy/Sell panel")]
    public Image bsIcon;
    public TMP_Text bsName;
    public TMP_Text isStackableText;  // displays "Yes" or "No"
    public TMP_Text bsQtyText;
    public TMP_Text bsTotalWeightText;
    public TMP_Text bsTotalPriceText;
    public Button bsMinusButton;
    public TMP_Text selectionText;
    public Button bsPlusButton;
    public Button bsConfirmButton;    // label switches to Buy/Sell

    // Optional category buttons (assign if you use them)
    [Header("Categories (optional)")]
    public Button allItemsBtn;
    public Button weaponsBtn;
    public Button armorsBtn;
    public Button potionsBtn;
    public Button resourcesBtn;
    public Button scrollsBtn;

    [Header("Popup")]
    public PopupPanel popup;

    private UIPanelMode mode = UIPanelMode.Hidden;
    private ItemData currentItem;
    private bool isBuying;
    private int selectedQty = 1;

    private ItemTypes? currentCategory = null; // set by category buttons

    // Tracks whether we've already shown the gather-resources hint
    private bool gatherHintShown = false;


    public void SetDependencies(GameContext game, AudioManager audio)
    {
        this.game = game;
        
        this.audioManager = audio;
    }

    private void Awake()
    {
        // Subscribe to model events
        if (game != null && game.player != null)
        {
            game.player.onCoinsChanged += _ => syncTopBar();
            game.player.onInventoryChanged += () =>
            {
                syncTopBar();
                if (mode == UIPanelMode.Inventory) rebuildInventoryList();
                // If description visible in inventory, refresh available count
                if (descriptionPanel && descriptionPanel.activeSelf && currentItem != null && mode == UIPanelMode.Inventory)
                    SetAvailableText(game.player.getQuantity(currentItem));
            };
        }
        if (game != null && game.shop != null)
        {
            game.shop.onShopChanged += () =>
            {
                if (mode == UIPanelMode.Shop) rebuildShopList();
                // If description visible in shop, refresh available count
                if (descriptionPanel && descriptionPanel.activeSelf && currentItem != null && mode == UIPanelMode.Shop)
                    SetAvailableText(game.shop.getStock(currentItem));
            };
        }

        // Wire top buttons
        if (enterShopButton) enterShopButton.onClick.AddListener(OpenShopFromStart);
        if (refreshShopButton) refreshShopButton.onClick.AddListener(OnClickRefreshShop);
        if (gatherResButton) gatherResButton.onClick.AddListener(MockGatherResource);
        if (toggleButtonLeft) toggleButtonLeft.onClick.AddListener(TogglePanels);
        if (toggleButtonRight) toggleButtonRight.onClick.AddListener(TogglePanels);
        if (exitButton) exitButton.onClick.AddListener(CloseAll);

        // Play click SFX for top buttons (non-blocking if AudioManager not present)
        if (enterShopButton) enterShopButton.onClick.AddListener(() => audioManager?.PlayClick());
        if (refreshShopButton) refreshShopButton.onClick.AddListener(() => audioManager?.PlayClick());
        if (gatherResButton) gatherResButton.onClick.AddListener(() => audioManager?.PlayClick());
        if (toggleButtonLeft) toggleButtonLeft.onClick.AddListener(() => audioManager?.PlayClick());
        if (toggleButtonRight) toggleButtonRight.onClick.AddListener(() => audioManager?.PlayClick());
        if (exitButton) exitButton.onClick.AddListener(() => audioManager?.PlayClick());

        // Wire description proceed
        if (descProceedButton) descProceedButton.onClick.AddListener(ProceedFromDescription);
        if (descProceedButton) descProceedButton.onClick.AddListener(() => audioManager?.PlayClick());

        // Wire buy/sell +/-/confirm
        if (bsMinusButton) bsMinusButton.onClick.AddListener(OnMinus);
        if (bsPlusButton) bsPlusButton.onClick.AddListener(OnPlus);
        if (bsConfirmButton) bsConfirmButton.onClick.AddListener(OnConfirm);

        // Play click for buy/sell buttons
        if (bsMinusButton) bsMinusButton.onClick.AddListener(() => audioManager?.PlayClick());
        if (bsPlusButton) bsPlusButton.onClick.AddListener(() => audioManager?.PlayClick());
        if (bsConfirmButton) bsConfirmButton.onClick.AddListener(() => audioManager?.PlayClick());

        // Category buttons (optional)
        if (allItemsBtn) allItemsBtn.onClick.AddListener(() => SetCategory(null));
        if (weaponsBtn) weaponsBtn.onClick.AddListener(() => SetCategory(ItemTypes.Weapon));
        if (armorsBtn) armorsBtn.onClick.AddListener(() => SetCategory(ItemTypes.Armor));
        if (potionsBtn) potionsBtn.onClick.AddListener(() => SetCategory(ItemTypes.Potion));
        if (resourcesBtn) resourcesBtn.onClick.AddListener(() => SetCategory(ItemTypes.Resource));
        if (scrollsBtn) scrollsBtn.onClick.AddListener(() => SetCategory(ItemTypes.Scroll));

        // Play click for category buttons
        if (allItemsBtn) allItemsBtn.onClick.AddListener(() => audioManager?.PlayClick());
        if (weaponsBtn) weaponsBtn.onClick.AddListener(() => audioManager?.PlayClick());
        if (armorsBtn) armorsBtn.onClick.AddListener(() => audioManager?.PlayClick());
        if (potionsBtn) potionsBtn.onClick.AddListener(() => audioManager?.PlayClick());
        if (resourcesBtn) resourcesBtn.onClick.AddListener(() => audioManager?.PlayClick());
        if (scrollsBtn) scrollsBtn.onClick.AddListener(() => audioManager?.PlayClick());

        // Initial state
        ShowEnterOnly();
        syncTopBar();

        // Start background music if AudioManager present
        //audioManager?.PlayMusic();
    }

    private void OnClickRefreshShop()
    {
        game.shop.refreshShop();
        if (mode == UIPanelMode.Shop) rebuildShopList();
    }
    private void Start()
    {
        syncTopBar();
       
    }

    private void OnDestroy()
    {
        // Unsubscribing to avoid leaks if scene reloads
        if (game != null && game.player != null)
        {
            game.player.onCoinsChanged -= _ => syncTopBar();
            game.player.onInventoryChanged -= () => { };
        }
        if (game != null && game.shop != null)
        {
            game.shop.onShopChanged -= () => { };
        }
    }

    // State control
    private void ShowEnterOnly()
    {
        mode = UIPanelMode.Hidden;
        if (baseContainer) baseContainer.SetActive(false);
        if (enterShopButton) enterShopButton.gameObject.SetActive(true);
        HideDescription();
        HideBuySell();
        ApplyTopBarVisibility();
    }

    private void OpenShopFromStart()
    {
        if (enterShopButton) enterShopButton.gameObject.SetActive(false);
        if (baseContainer) baseContainer.SetActive(true);
        OpenShop();
    }

    private void TogglePanels()
    {
        if (mode == UIPanelMode.Shop) OpenInventory();
        else if (mode == UIPanelMode.Inventory) OpenShop();
    }

    private void CloseAll()
    {
        ShowEnterOnly();
    }

    private void OpenShop()
    {
        mode = UIPanelMode.Shop;
        if (headerText) headerText.text = "Shop";
        if (shopPanel) shopPanel.SetActive(true);
        if (inventoryPanel) inventoryPanel.SetActive(false);
        HideDescription();
        HideBuySell();
        ApplyTopBarVisibility();
        rebuildShopList();

        // Show gather-resource hint only the first time player opens the shop.
        if (!gatherHintShown && popup != null)
        {
            StartCoroutine(ShowGatherHintDelayed());
        }

    }

    private IEnumerator ShowGatherHintDelayed()
    {
        // random gap between 3 and 5 seconds
        float delay = UnityEngine.Random.Range(3f, 5f);
        yield return new WaitForSeconds(delay);

        if (!gatherHintShown && popup != null)
        {
            // Message can be customized 
            popup.Show("Tip: Use Gather Resources in Inventory to collect items you can sell for coins!");
            gatherHintShown = true;
        }
    }

    private void OpenInventory()
    {
        mode = UIPanelMode.Inventory;
        if (headerText) headerText.text = "Inventory";
        if (shopPanel) shopPanel.SetActive(false);
        if (inventoryPanel) inventoryPanel.SetActive(true);
        HideDescription();
        HideBuySell();
        ApplyTopBarVisibility();
        rebuildInventoryList();
    }

    private void ApplyTopBarVisibility()
    {
        bool showing = mode != UIPanelMode.Hidden;
        if (refreshShopButton) refreshShopButton.gameObject.SetActive(showing && mode == UIPanelMode.Shop);
        if (gatherResButton) gatherResButton.gameObject.SetActive(showing && mode == UIPanelMode.Inventory);
        if (toggleButtonLeft) toggleButtonLeft.gameObject.SetActive(showing);
        if (toggleButtonRight) toggleButtonRight.gameObject.SetActive(showing);
        if (exitButton) exitButton.gameObject.SetActive(showing);
    }

    private void syncTopBar()
    {
        if (game == null || game.player == null) return;
        if (coinsText) coinsText.text = $"Coins: {game.player.coins}k";
        if (capacityText) capacityText.text = $"Inventory Capacity {game.player.currentWeight:0.#} / {game.player.maxWeight:0.#} units";
    }

    // Categories
    private void SetCategory(ItemTypes? cat)
    {
        currentCategory = cat;
        if (mode == UIPanelMode.Shop) rebuildShopList();
        else if (mode == UIPanelMode.Inventory) rebuildInventoryList();
    }

    // Lists
    private void rebuildShopList()
    {
        if (!shopPanel || !shopListContent || listItemPrefab == null) return;
        ClearChildren(shopListContent);

        var stock = game.shop.currentStock;
        for (int i = 0; i < stock.Count; i++)
        {
            var e = stock[i];
            if (e == null || e.item == null) continue;
            if (currentCategory.HasValue && e.item.itemType != currentCategory.Value) continue;

            var go = Instantiate(listItemPrefab, shopListContent);
            BindListItem(go, e.item, e.remainingStock, true);
        }
    }

    private void rebuildInventoryList()
    {
        if (!inventoryPanel || !inventoryListContent || listItemPrefab == null) return;
        ClearChildren(inventoryListContent);

        var slots = game.player.slotsReadOnly;
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            if (s == null || s.item == null || s.quantity <= 0) continue;
            if (currentCategory.HasValue && s.item.itemType != currentCategory.Value) continue;

            var go = Instantiate(listItemPrefab, inventoryListContent);
            BindListItem(go, s.item, s.quantity, false);
        }
    }

    private void BindListItem(GameObject go, ItemData item, int rightNumber, bool fromShop)
    {
        var binder = go.GetComponent<ItemButtonBinder>();
        if (binder == null)
        {
            Debug.LogError("ItemButtonBinder missing on list item prefab.");
            return;
        }

        string rightStr = fromShop ? $"{rightNumber}" : $"{rightNumber}";
        binder.SetVisuals(item.icon, item.name, rightStr);
        binder.SetOnClick(() => { ShowDescription(item, fromShop); audioManager?.PlayClick(); });
    }

    private void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
    }

    // Description
    private void ShowDescription(ItemData item, bool fromShop)
    {
        currentItem = item;
        isBuying = fromShop;
        selectedQty = 1;

        if (descIcon) descIcon.sprite = item.icon;
        if (descName) descName.text = item.name;
        if (descType) descType.text = item.itemType.ToString();
        if (descWeight) descWeight.text = $"{item.weight:0.##} units";

        // Is Stackable: Yes/No
        if (descIsStackable) descIsStackable.text = item.isPlayerStackable ? "Yes" : "No";

        // Available count based on context
        int available = fromShop ? game.shop.getStock(item) : game.player.getQuantity(item);
        SetAvailableText(available);

        // Price visibility
        SetPriceVisibility(fromShop, item);

        if (descNotes) descNotes.text = string.IsNullOrEmpty(item.description) ? "No additional info." : item.description;

        if (descriptionPanel) descriptionPanel.SetActive(true);
        if (buySellPanel) buySellPanel.SetActive(false);
    }

    private void SetPriceVisibility(bool fromShop, ItemData item)
    {
        // 1) Hide everything first to avoid overlap
        if (descBuy) descBuy.gameObject.SetActive(false);
        if (r_descBuy) r_descBuy.gameObject.SetActive(false);
        if (descSell) descSell.gameObject.SetActive(false);
        if (r_descSell) r_descSell.gameObject.SetActive(false);

        // 2) Show the correct row and set value
        if (fromShop)
        {
            if (descBuy) descBuy.gameObject.SetActive(true);               
            if (r_descBuy) { r_descBuy.gameObject.SetActive(true); r_descBuy.text = $"{ item.buyingPrice}"; }
        }
        else
        {
            if (descSell) descSell.gameObject.SetActive(true);             
            if (r_descSell) { r_descSell.gameObject.SetActive(true); r_descSell.text = $"{item.sellingPrice}"; }
        }
    }

    private void SetAvailableText(int value)
    {
        if (descAvailable) descAvailable.text = value.ToString();
    }

    private void HideDescription()
    {
        if (descriptionPanel) descriptionPanel.SetActive(false);
    }

    private void ProceedFromDescription()
    {
        HideDescription();
        OpenBuySell(currentItem, isBuying);
    }

    // Buy/Sell
    private void OpenBuySell(ItemData item, bool buying)
    {
        currentItem = item;
        isBuying = buying;
        selectedQty = 1;

        if (bsIcon) bsIcon.sprite = item.icon;
        if (bsName) bsName.text = item.name;
        if (isStackableText) isStackableText.text = item.isPlayerStackable ? "Yes" : "No";
        if(selectionText) selectionText.text = $"Selected {selectedQty}";

        UpdateBuySellTotals();

        if (bsConfirmButton)
        {
            var txt = bsConfirmButton.GetComponentInChildren<TMP_Text>();
            if (txt) txt.text = buying ? "Buy" : "Sell";
        }

        if (buySellPanel) buySellPanel.SetActive(true);
    }

    private void HideBuySell()
    {
        if (buySellPanel) buySellPanel.SetActive(false);
        selectedQty = 1;
        // Do not clear currentItem so description refresh (available) can still use it if needed
    }

    private void OnPlus()
    {
        if (currentItem == null) return;
        int max = ComputeMaxSelectable();
        if (selectedQty < max) selectedQty++;
        if (selectionText) selectionText.text = $"Selected {selectedQty}";
        UpdateBuySellTotals();
        PreviewAvailableDuringAdjust();
    }

    private void OnMinus()
    {
        if (selectedQty > 1) selectedQty--;
        if (selectionText) selectionText.text = $"Selected {selectedQty}";
        UpdateBuySellTotals();
        PreviewAvailableDuringAdjust();
    }

    private int ComputeMaxSelectable()
    {
        if (currentItem == null) return 1;

        if (isBuying)
        {
            int byStock = game.shop.getStock(currentItem);
            int byCoins = currentItem.buyingPrice > 0 ? game.player.coins / currentItem.buyingPrice : int.MaxValue;
            int byWeight = game.player.maxAddableByWeight(currentItem);
            int byStack = game.player.maxAddableByStack(currentItem);
            return Mathf.Max(1, Mathf.Min(byStock, byCoins, byWeight, byStack));
        }
        else
        {
            return Mathf.Max(1, game.player.getQuantity(currentItem));
        }
    }

    private void UpdateBuySellTotals()
    {
        if (currentItem == null) return;
        selectedQty = Mathf.Clamp(selectedQty, 1, ComputeMaxSelectable());

        float totalW = currentItem.weight * selectedQty;
        int totalP = (isBuying ? currentItem.buyingPrice : currentItem.sellingPrice) * selectedQty;

        if (bsQtyText) bsQtyText.text = selectedQty.ToString();
        if (bsTotalWeightText) bsTotalWeightText.text = $"{totalW:0.##}units";
        if (bsTotalPriceText) bsTotalPriceText.text = isBuying ? $"Cost: {totalP}k" : $"Gain: {totalP}k";

        if (bsPlusButton) bsPlusButton.interactable = selectedQty < ComputeMaxSelectable();
        if (bsMinusButton) bsMinusButton.interactable = selectedQty > 1;
    }

    //  while adjusting +/- show a preview of post-transaction "Available" in description
    private void PreviewAvailableDuringAdjust()
    {
        if (!(descriptionPanel && descriptionPanel.activeSelf) || currentItem == null) return;

        int baseAvailable = isBuying ? game.shop.getStock(currentItem) : game.player.getQuantity(currentItem);
        int preview = Mathf.Max(0, baseAvailable - selectedQty);
        SetAvailableText(preview);
    }

    private void OnConfirm()
    {
        if (currentItem == null) return;

        if (isBuying)
        {
            var res = game.shop.tryBuyItem(game.player, currentItem, selectedQty, new TransactionValidator());
            if (!res.isValid) { audioManager?.PlayFailure(); ShowFeedback(res.errorMessage); return; }

            // Play SFX for successful buy
            audioManager?.PlaySuccess();
            rebuildShopList();
        }
        else
        {
            var res = game.player.trySellItem(currentItem, selectedQty);
            if (!res.isValid) { audioManager?.PlayFailure(); ShowFeedback(res.errorMessage); return; }

            // Play SFX for successful sell (same as buy)
            audioManager?.PlaySuccess();
            rebuildInventoryList();
        }

        syncTopBar();

        // After confirm, reflect true available in description if it’s still open (Shop or Inventory)
        if (descriptionPanel && descriptionPanel.activeSelf && currentItem != null)
        {
            int available = (mode == UIPanelMode.Shop) ? game.shop.getStock(currentItem) : game.player.getQuantity(currentItem);
            SetAvailableText(available);
        }

        HideBuySell();
    }

    //  feedback 
    private void ShowFeedback(string msg)
    {
        if (popup != null) popup.Show(msg);
        else Debug.LogWarning($"[UI] {msg}");
    }

    // Simple gather to demo Inventory button behavior
    private void MockGatherResource()
    {

        // Choose a stackable resource item from the pool
        ItemData pick = null;

        // collect all resource-type items and pick a random one to avoid always picking the first (e.g. woods)
        var candidates = new List<ItemData>();
        if (game != null && game.itemPool != null)
        {
            foreach (var it in game.itemPool)
            {
                if (it != null && it.itemType == ItemTypes.Resource) candidates.Add(it);
            }
        }

        if (candidates.Count == 0)
        {
            ShowFeedback("No resource items configured.");
            return;
        }

        // pick a random resource item from candidates
        pick = candidates[UnityEngine.Random.Range(0, candidates.Count)];

        // Try to add 1–3 units (simple demo). You can change to fixed 1 if you prefer.
        int qty = UnityEngine.Random.Range(1, 4); // 1..3 inclusive
        var res = game.player.tryAddItem(pick, qty); // relies on your inventory’s validator (weight/stack)
        if (!res.isValid)
        {
            // Typical messages: "Inventory capacity exceeded", "Stack limit reached"
            audioManager?.PlayFailure();
            ShowFeedback(res.errorMessage);
            return;
        }

        // Success — refresh inventory list and top bar
        audioManager?.PlaySuccess();
        rebuildInventoryList();
        syncTopBar();

       
        // Use configured itemName if present, fall back to asset name
        string itemLabel = !string.IsNullOrEmpty(pick.itemName) ? pick.itemName : pick.name;
        ShowFeedback($"+{qty} {itemLabel} gathered.");
    }
}
