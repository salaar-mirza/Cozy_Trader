 <div align="center">
 
 # 🎒 Cozy Trader: A SOLID Inventory System
 **A Modular, Data-Driven, and Event-Based Architecture Showcase in Unity**
 
 [![Cozy Trader Gameplay](GamePlay/Shop&PlayerInventory_Title.png)](https://youtu.be/squnRexD6qg)
 *Click the image above to watch the full technical gameplay showcase!*
 
[▶️ Play Cozy Trader on Unity Play](https://play.unity.com/en/games/64776a55-0374-47e4-b4cc-7b4685df762d/cozy-trader)
 
 </div>
 
 ---
 
 ## 📖 The Elevator Pitch
 **Cozy Trader** is a custom-built 2D RPG inventory, gathering, and economy system. More than just a game demo, this project was architected from the ground up as a technical portfolio piece to showcase highly scalable, modular, and performance-conscious software engineering within the Unity Engine. It demonstrates a strict adherence to SOLID principles, moving away from tightly coupled `MonoBehaviours` into a clean, testable C# architecture.
 
 ---
 
 ## 🛠️ Key Technical Features
 
 *   **Decoupled Architecture:** Complete separation of concerns between the Presentation Layer (UI Views) and Business Logic (Services/Controllers).
 *   **Service Locator Pattern:** A custom generic `GameService` locator provides global access to core systems without relying on rigid Singleton "God Objects."
 *   **Event-Driven Communication:** Systems communicate entirely via a custom `EventBus`, allowing UI to react to data changes without ever knowing where the data came from.
 *   **Data-Driven Design:** Extensive use of `ScriptableObjects` (`ItemDataSO`, `ShopConfigSO`, `AudioConfigSO`) to separate configuration data from logic, making the system highly designer-friendly.
 *   **Cross-Platform Inputs:** A centralized `InputService` seamlessly handles both keyboard (WASD/Tab) and virtual on-screen mobile controls without modifying player logic.
 
 ---
 
 <div align="center">
 
 ## 📸 Gameplay Gallery
 
 | Gathering Resources | The Player Inventory |
 | :---: | :---: |
 | <img src="GamePlay/Screenshot01.png" width="300"/> | <img src="GamePlay/Screenshot02.png" width="300"/> |
 
 | The Shipping Bin | Dynamic Shop UI |
 | :---: | :---: |
 | <img src="GamePlay/Screenshot03.png" width="300"/> | <img src="GamePlay/Screenshot04.png" width="300"/> |
 
 | The Alchemist | The Blacksmith |
 | :---: | :---: |
 | <img src="GamePlay/Screenshot05.png" width="300"/> | <img src="GamePlay/Screenshot06.png" width="300"/> |
 
 | Inspect Mode |
 | :---: |
 | <img src="GamePlay/Screenshot07.png" width="300"/> |
 
 </div>
 
 ---
 
 ## 🧠 Technical Decisions & Overcoming Challenges
 
 Building a scalable system requires looking past simple tutorials and addressing real software engineering challenges. Here is how specific bottlenecks were solved:
 
 ### 1. Defeating Initialization Race Conditions
 *   **The Problem:** When systems initialize randomly via Unity's `Awake()` and `Start()`, race conditions occur. Controllers were trying to fetch dependencies from the Service Locator before they existed, and World Triggers were firing events before the UI was active to hear them.
 *   **The Solution:**
     *   **Constructor Injection:** The `GameInitializer` acts as a central bootstrapper. It creates pure C# services (`InventoryService`, `EconomyService`) and explicitly passes them into the `ShopController`'s constructor. This guarantees dependencies are fully formed before the controller is ever used.
     *   **Strict Lifecycle Ordering:** Fixed UI race conditions by ensuring World Triggers activate the UI GameObject *first* (triggering `Awake` to fetch services and `OnEnable` to subscribe to the Event Bus) *before* publishing the `OpenShopEvent`.
 
 ### 2. Zero-Allocation Event Bus (Structs vs. Classes)
 *   **The Problem:** An Event-Driven Architecture can create massive Garbage Collection (GC) spikes if event payloads are instantiated as reference types (`classes`) on the heap, leading to micro-stutters during gameplay.
 *   **The Solution:** Designed the `EventBus` to strictly use `structs` (value types) for all `IGameEvent` payloads. Because structs are allocated on the stack, broadcasting high-frequency events like `CurrencyChangedEvent` or `ToggleInventoryEvent` generates **zero heap allocation**, keeping memory clean and performance stable.
 
 ### 3. Object Pooling for Dynamic Resources
 *   **The Problem:** Constantly instantiating and destroying World Resource objects (like wood, iron, or mushrooms) is CPU-intensive and causes further GC spikes.
 *   **The Solution:** Implemented a generic `ObjectPool` for the `ResourceSpawner`. Items are deactivated and recycled rather than destroyed, ensuring smooth performance even when dozens of items are dropped from the inventory or spawned by the environment simultaneously.
 
 ---
 
 <div align="center">
 
 ## 🗺️ System Architecture
 
 *Below is the schematic mapping the data flow, composition, and dependencies of the Core, Inventory, and Shop modules.*
 
 <img src="AboutProject/Architecture-__Modular_Event_Driven_Architecture__Shop___Inventory_System__.png" width="800"/>
 
 </div>
 
 ---
 
 ## 🎮 How to Play
 
 If you pull the repository to test it yourself, here are the basic controls:
 
 *   **Movement:** `W, A, S, D` or the On-Screen Mobile D-Pad.
 *   **Open/Close Inventory:** `TAB` key or the On-Screen Backpack icon.
 *   **Close Any UI:** `ESCAPE` key.
 *   **Interaction:** Simply walk over resources to gather them, and walk into NPCs/Bins to open their respective UI panels.
