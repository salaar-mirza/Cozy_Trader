namespace Core.Data
{
    public enum ItemCategory
    {
        None,
        Weapon,
        Potion,
        Scroll,
        Armor,
        Resource
    }

    public enum ItemRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    public enum CurrencyType
    {
        Gold,
        Gems
    }

    public enum ShopID
    {
        None,
        Blacksmith,
        Alchemist
    }

    public enum SoundID
    {
        None,
        BGM_MainTheme,
        BGM_Home,
        BGM_Forest,
        BGM_Market,
        BGM_Caves,
        BGM_Alchemist,
        BGM_Blacksmith,
        SFX_UI_Click,
        SFX_UI_ItemSelect,
        SFX_Item_Pickup,
        SFX_UI_Enter_Shop,
        SFX_UI_Success,
        SFX_UI_Error,
        SFX_Player_Step
    }
}