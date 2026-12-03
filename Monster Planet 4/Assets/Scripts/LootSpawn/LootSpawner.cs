using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    private GameObject loot;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= 2.0f)
        {
            timer = 0f;
            if(!loot) SpawnItem();
        }
    }

    private void SpawnItem()
    {
        loot = Instantiate(SpawnManager.Instance.lootTable.dropItem(), transform);
    }
}
