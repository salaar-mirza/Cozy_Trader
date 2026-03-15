using System.Collections.Generic;
using UnityEngine;
using Core.Data;

namespace Modules.Shop
{
    public class ShopServiceConfig : MonoBehaviour
    {
        // --- Serialized Fields ---
        [SerializeField] private List<ShopConfigSO> _allShops;
        
        // --- Public Properties ---
        public List<ShopConfigSO> AllShops => _allShops;
    }
}