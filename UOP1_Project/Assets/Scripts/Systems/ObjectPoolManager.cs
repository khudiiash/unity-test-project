using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    private Dictionary<string, List<GameObject>> _pools = new();

    [System.Serializable]
    public class PoolConfig
    {
        public GameObject prefab;
        public int initialSize = 10;
        public string poolId;
    }

    [SerializeField] private PoolConfig[] poolConfigs;

    private void Awake()
    {
        Instance = this;
        InitializePools();
    }

    private void InitializePools()
    {
        foreach (var config in poolConfigs)
        {
            List<GameObject> pool = new List<GameObject>();
            for (int i = 0; i < config.initialSize; i++)
            {
                GameObject obj = Instantiate(config.prefab, transform);
                obj.SetActive(false);
                pool.Add(obj);
            }
            _pools.Add(config.poolId, pool);
        }
    }

    public GameObject GetObject(string poolId)
    {
        if (!_pools.ContainsKey(poolId))
        {
            Debug.LogError($"Pool '{poolId}' not found!");
            return null;
        }

        GameObject obj = _pools[poolId].FirstOrDefault(o => !o.activeInHierarchy);

        if (obj == null)
        {
            obj = Instantiate(
                poolConfigs.First(c => c.poolId == poolId).prefab,
                transform
            );
            Debug.LogWarning($"Pool '{poolId}' exhausted, creating new instance");
        }

        obj.SetActive(true);
        return obj;
    }

    public void ReturnObject(string poolId, GameObject obj)
    {
        obj.SetActive(false);
    }

    public void ReturnAllObjects(string poolId)
    {
        if (!_pools.ContainsKey(poolId)) return;

        foreach (var obj in _pools[poolId])
        {
            if (obj.activeInHierarchy)
            {
                ReturnObject(poolId, obj);
            }
        }
    }

    public string GetPoolStats()
    {
        string stats = "=== Pool Stats ===\n";
        foreach (var kvp in _pools)
        {
            int active = kvp.Value.Count(o => o.activeInHierarchy);
            int total = kvp.Value.Count;
            stats += $"  {kvp.Key}: {active}/{total} active\n";
        }
        return stats;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Debug.Log(GetPoolStats());
        }

        foreach (var kvp in _pools)
        {
            kvp.Value.RemoveAll(o => o == null);
        }
    }
}
