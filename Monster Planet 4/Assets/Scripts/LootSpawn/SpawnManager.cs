using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public LootTable lootTable;
    private static SpawnManager _instance;
    public static SpawnManager Instance { get { return _instance; } }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }
}
