using UnityEngine;

public class LootSpawner : MonoBehaviour
{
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
            SpawnItem();
        }
    }

    private void SpawnItem()
    {

    }
}
