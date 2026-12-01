using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class MapController : MonoBehaviour
{
    public List<GameObject> terrainChunks;
    public NavMeshManager NavMeshManager;
    public GameObject player;
    public float checkerRadius;
    Vector3 noTerrainPosition;
    public LayerMask terrainMask;
    public GameObject currentChunk;
    public string chunkType;
    PlayerController pm;

    [Header("Optimization")]
    public List<GameObject> spawnedChunks;
    public GameObject latestChunk;
    public float maxOpDistance;
    float opDistance;
    float optimizerCooldown;
    public float optimizerCooldownDuration;

    void Start()
    {
        pm = player.GetComponent<PlayerController>();
        GameManager.Instance.MapController = this;
    }

    // Update is called once per frame
    void Update()
    {
        ChunkChecker();
        //ChunkOptimizer();
    }

    void ChunkChecker()
    {
        if (!currentChunk)
        {
            return;
        }

        if(pm.moveDir.x > 0 && pm.moveDir.y == 0) // right
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Right").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Right").position;
                SpawnChunk("Right");
            }
        }
        else if(pm.moveDir.x < 0 && pm.moveDir.y == 0) // left
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Left").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Left").position;
                SpawnChunk("Left");
            }
        }
        else if(pm.moveDir.y < 0 && pm.moveDir.x == 0) // down
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Down").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Down").position;
                SpawnChunk("Down");
            }
        }
        else if(pm.moveDir.y > 0 && pm.moveDir.x == 0) // up
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Up").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Up").position;
                SpawnChunk("Up");
            }
        }
        /*else if(pm.moveDir.y > 0 && pm.moveDir.x > 0) // right up
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Right Up").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Right Up").position;
                SpawnChunk();
            }
        }
        else if(pm.moveDir.y > 0 && pm.moveDir.x < 0) // left up
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Left Up").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Left Up").position;
                SpawnChunk();
            }
        }
        else if(pm.moveDir.y < 0 && pm.moveDir.x > 0) // right down
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Right Down").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Right Down").position;
                SpawnChunk();
            }
        }
        else if(pm.moveDir.y < 0 && pm.moveDir.x < 0) // left down
        {
            if (!Physics2D.OverlapCircle(currentChunk.transform.Find("Left Down").position, checkerRadius, terrainMask))
            {
                noTerrainPosition = currentChunk.transform.Find("Left Down").position;
                SpawnChunk();
            }
        }*/
    }

    void SpawnChunk(string currentDirection = "")
    {
        if (chunkType == "Forest")
        {
            int rand = Random.Range(0, terrainChunks.Count);
            Instantiate(terrainChunks[rand], noTerrainPosition, Quaternion.identity);
        }
        else
        {
            
            /*switch (currentChunk.name)
            {
                case "Dungeon Chunk 1(Clone)": // Vertical hallway
                    
                    rand = Random.Range(0, 2);
                    break;
                
                case "Dungeon Chunk 2(Clone)": // 4 way connector hallway
                    // Going up should connect to 1, 2, 4, 6, 7, 8, 9
                    // Going down should connect to 1, 2, 5, 6, 7, 10, 11
                    // Going left should connect to 2, 3, 4, 5, 7, 9, 10
                    // Going right should connect to 2, 3, 4, 5, 6, 8, 11
                    if (currentDirection == "Up" || currentDirection == "Down")
                    {
                        rand = Random.Range(0, 2);
                    }

                    else if (currentDirection == "Left" || currentDirection == "Right")
                    {
                        rand = Random.Range(1, 3);
                    }
                    break;

                case "Dungeon Chunk 3(Clone)": // Horizontal hallway
                    
                    rand = Random.Range(1, 3);
                    break;
            }*/
            int rand = 0;
            int[] upDirections = {1, 2, 4, 8, 9};
            int[] downDirections = {1, 2, 5, 10, 11};
            int[] leftDirections = {2, 3, 4, 5, 9, 10};
            int[] rightDirections = {2, 3, 4, 5, 8, 11};
            
            switch (currentDirection)
            {
                case "Up":
                    int randomUpChunk = Random.Range(0, upDirections.Length);
                    rand = upDirections[randomUpChunk];
                    break;
                case "Down":
                    int randomDownChunk = Random.Range(0, downDirections.Length);
                    rand = downDirections[randomDownChunk];
                    break;
                case "Left":
                    int randomLeftChunk = Random.Range(0, leftDirections.Length);
                    rand = leftDirections[randomLeftChunk];
                    break;
                case "Right":
                    int randomRightChunk = Random.Range(0, rightDirections.Length);
                    rand = rightDirections[randomRightChunk];
                    break;
            }
            print("Chosen Chunk: " + rand);
            Instantiate(terrainChunks[rand - 1], noTerrainPosition, Quaternion.identity);
        }

        //Hank - Added Code to rebake navmesh surface when world changes
        NavMeshManager.rebakeMesh();

        //latestChunk = Instantiate(terrainChunks[rand], noTerrainPosition, Quaternion.identity);
        //spawnedChunks.Add(latestChunk);
    }

    void ChunkOptimizer()
    {
        optimizerCooldown -= Time.deltaTime;
        if(optimizerCooldown <= 0f)
        {
            optimizerCooldown = optimizerCooldownDuration;
        } else
        {
            return;
        }
        foreach (GameObject chunk in spawnedChunks)
        {
            opDistance = Vector3.Distance(player.transform.position, chunk.transform.position);
            if(opDistance > maxOpDistance)
            {
                chunk.SetActive(false);
            } else
            {
                chunk.SetActive(true);
            }
        }
    }
}
