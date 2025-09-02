using UnityEngine;

public class CentralRegistry : MonoBehaviour
{
    public static CentralRegistry Instance { get; private set; }

    [Header("Managers & Controllers")]
    public GameContext gameContext;
    public AudioManager audioManager;
    public UIRootController uiRootController;

    // Create and hold main logic objects
    public PlayerInventory playerInventory;
    public ShopInventory shopInventory;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeManagers();
        InitializeLogicObjects();
        InjectDependencies();
        // Start background music from the registry after the AudioManager has been created and injected.
        if (audioManager != null)
        {
            audioManager.PlayMusic();
        }
    }

    private void InitializeManagers()
    {
        if (gameContext == null) gameContext = gameObject.AddComponent<GameContext>();
        if (audioManager == null) audioManager = gameObject.AddComponent<AudioManager>();
        if (uiRootController == null) uiRootController = FindObjectOfType<UIRootController>();
    }

    private void InitializeLogicObjects()
    {
        playerInventory = new PlayerInventory();
        playerInventory.initialize(gameContext.startingCoins, gameContext.maxInventoryWeight);

        shopInventory = new ShopInventory();
        shopInventory.initialize(gameContext.itemPool, gameContext.itemsPerRefresh);
        shopInventory.refreshShop();
    }

    private void InjectDependencies()
    {
        gameContext.SetDependencies(playerInventory, shopInventory);

        if (uiRootController != null)
        {
            uiRootController.SetDependencies(gameContext, audioManager);
        }

    }
}