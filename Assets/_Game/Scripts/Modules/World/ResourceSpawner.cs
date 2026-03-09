using UnityEngine;
using Core.Utils;
using Modules.Inventory;

namespace Modules.World
{
    public class ResourceSpawner : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private CollectableResource _resourcePrefab;
        [SerializeField] private Collider2D _spawnArea; // Changed to Collider2D to support PolygonCollider2D
        [SerializeField] private int _maxResources = 10;
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField] private float _minSpawnDistance = 1f;
        [SerializeField] private LayerMask _obstacleLayer;

        // Optional: Override data for spawned items
        [SerializeField] private ItemDataSO _overrideItemData;
        [SerializeField] private int _overrideQuantity = 1;

        private ObjectPool<CollectableResource> _pool;
        private float _timer;
        private int _activeCount;

        private void Awake()
        {
            // 1. CREATE THE POOL HERE
            // "this.transform" keeps the hierarchy clean by parenting spawned items to this object.
            _pool = new ObjectPool<CollectableResource>(_resourcePrefab, this.transform, _maxResources);
        }

        private void Update()
        {
            if (_activeCount >= _maxResources) return;

            _timer += Time.deltaTime;
            if (_timer >= _spawnInterval)
            {
                _timer = 0;
                SpawnResource();
            }
        }

        private void SpawnResource()
        {
            Vector2 pos = GetRandomPosition();

            // 2. GET FROM POOL
            CollectableResource res = _pool.Get();
            res.transform.position = pos;
            
            // 3. INITIALIZE (Pass the callback + optional data)
            res.Initialize(OnResourceCollected, _overrideItemData, _overrideQuantity);
            
            _activeCount++;
        }

        private Vector2 GetRandomPosition()
        {
            Bounds bounds = _spawnArea.bounds;
            
            // Try 30 times to find a valid point
            // (Random points in bounds might fall outside an irregular polygon)
            for (int i = 0; i < 30; i++)
            {
                float x = Random.Range(bounds.min.x, bounds.max.x);
                float y = Random.Range(bounds.min.y, bounds.max.y);
                Vector2 candidate = new Vector2(x, y);

                // Check if inside polygon AND not overlapping existing items
                if (_spawnArea.OverlapPoint(candidate) && 
                    Physics2D.OverlapCircle(candidate, _minSpawnDistance, _obstacleLayer) == null)
                {
                    return candidate;
                }
            }
            
            return bounds.center; // Fallback if we fail to find a point
        }

        private void OnResourceCollected(CollectableResource res)
        {
            // 4. RETURN TO POOL
            _pool.Return(res);
            _activeCount--;
        }
    }
}