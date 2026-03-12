using System.Collections.Generic;
using UnityEngine;
using Core.Data;

namespace Modules.Shop
{
    public class ShopServiceConfig : MonoBehaviour
    {
        [SerializeField] private List<ShopConfigSO> _allShops;
        public List<ShopConfigSO> AllShops => _allShops;
    }
}