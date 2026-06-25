using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
     [Header("Block Prefabs")]
    public GameObject grassPrefab;
    public GameObject dirtPrefab;
    public GameObject stonePrefab;

    [Header("Player")]
public GameObject playerPrefab;
    public Transform player;

    [Header("Chunk Settings")]
    public int chunkSize = 16;
    public int viewDistance = 2;

    [Header("Terrain Settings")]
    public int maxHeight = 15;

    [Header("Noise Settings")]
    public float scale = 20f;
    public int octaves = 3;
    public float persistence = 0.5f;
    public float lacunarity = 2f;

    private float seed;

    private Dictionary<Vector2Int, GameObject> loadedChunks =
        new Dictionary<Vector2Int, GameObject>();

    private Vector2Int currentPlayerChunk;

    void Start()
    {
        seed = Random.Range(0f, 99999f);

        SpawnPlayer();

        currentPlayerChunk = GetPlayerChunk();

        LoadChunksAroundPlayer();
    }

    void Update()
    {
        Vector2Int newChunk = GetPlayerChunk();

        if (newChunk != currentPlayerChunk)
        {
            currentPlayerChunk = newChunk;

            LoadChunksAroundPlayer();
            UnloadFarChunks();
        }
    }

    Vector2Int GetPlayerChunk()
    {
        if (player == null)
            return Vector2Int.zero;
    
        int chunkX =
            Mathf.FloorToInt(player.position.x / chunkSize);
    
        int chunkZ =
            Mathf.FloorToInt(player.position.z / chunkSize);
    
        return new Vector2Int(chunkX, chunkZ);
    }

    void LoadChunksAroundPlayer()
    {
        for (int x = -viewDistance; x <= viewDistance; x++)
        {
            for (int z = -viewDistance; z <= viewDistance; z++)
            {
                Vector2Int chunkPos =
                    new Vector2Int(
                        currentPlayerChunk.x + x,
                        currentPlayerChunk.y + z);

                if (!loadedChunks.ContainsKey(chunkPos))
                {
                    GenerateChunk(chunkPos);
                }
            }
        }
    }

    void UnloadFarChunks()
    {
        List<Vector2Int> chunksToRemove =
            new List<Vector2Int>();

        foreach (var chunk in loadedChunks)
        {
            float distance =
                Vector2Int.Distance(
                    chunk.Key,
                    currentPlayerChunk);

            if (distance > viewDistance + 1)
            {
                Destroy(chunk.Value);
                chunksToRemove.Add(chunk.Key);
            }
        }

        foreach (var pos in chunksToRemove)
        {
            loadedChunks.Remove(pos);
        }
    }

    void GenerateChunk(Vector2Int chunkCoord)
    {
        GameObject chunkParent =
            new GameObject(
                $"Chunk_{chunkCoord.x}_{chunkCoord.y}");

        chunkParent.transform.parent = transform;

        int startX = chunkCoord.x * chunkSize;
        int startZ = chunkCoord.y * chunkSize;

        for (int x = 0; x < chunkSize; x++)
        {
            for (int z = 0; z < chunkSize; z++)
            {
                int worldX = startX + x;
                int worldZ = startZ + z;

                int height =
                    CalculateHeight(worldX, worldZ);

                for (int y = 0; y <= height; y++)
                {
                    GameObject prefab;

                    if (y == height)
                    {
                        prefab = grassPrefab;
                    }
                    else if (y > height - 3)
                    {
                        prefab = dirtPrefab;
                    }
                    else
                    {
                        prefab = stonePrefab;
                    }

                    Vector3 pos =
                        new Vector3(
                            worldX,
                            y,
                            worldZ);

                    GameObject block =
                        Instantiate(
                            prefab,
                            pos,
                            Quaternion.identity);

                    block.transform.parent =
                        chunkParent.transform;
                }
            }
        }

        loadedChunks.Add(chunkCoord, chunkParent);
    }

    int CalculateHeight(int x, int z)
    {
        float amplitude = 1f;
        float frequency = 1f;

        float noiseHeight = 0f;
        float normalization = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX =
                (x / scale) * frequency + seed;

            float sampleZ =
                (z / scale) * frequency + seed;

            float perlin =
                Mathf.PerlinNoise(sampleX, sampleZ);

            noiseHeight += perlin * amplitude;

            normalization += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        noiseHeight /= normalization;

        return Mathf.FloorToInt(
            noiseHeight * maxHeight);
    }

    void SpawnPlayer()
    {
        int height = CalculateHeight(0, 0);

        Vector3 spawnPosition =
            new Vector3(
                0,
                height + 2f,
                0);

        GameObject playerObject =
            Instantiate(
                playerPrefab,
                spawnPosition,
                Quaternion.identity);

        player = playerObject.transform;
    }
}