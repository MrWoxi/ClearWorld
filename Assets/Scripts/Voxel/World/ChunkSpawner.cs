using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ChunkSpawner : Singleton<ChunkSpawner>
{

    [SerializeField] int ChunkViewRadiusY = 4;
    [SerializeField] int ChunkViewRadiusX = 4;
    [SerializeField] int ChunkViewRadiusZ = 4;


    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;
    }
    private void Start()
    {
       SpawnNewChunks(new Vector3Int(0, 0, 0));
    }
    private void SpawnNewChunks(Vector3Int Pos)
    {
        int MinX = Pos.x - ChunkViewRadiusX * ChunkData.ChunkSize;
        int MaxX = Pos.x + ChunkViewRadiusX * ChunkData.ChunkSize;

        int MinY = Pos.y - ChunkViewRadiusY * ChunkData.ChunkSize;
        int MaxY = Pos.y + ChunkViewRadiusY * ChunkData.ChunkSize;

        int MinZ = Pos.z - ChunkViewRadiusZ * ChunkData.ChunkSize;
        int MaxZ = Pos.z + ChunkViewRadiusZ * ChunkData.ChunkSize;


        for (int x = MinX; x < MaxX; x += ChunkData.ChunkSize)
        {
            for (int y = MinY; y < MaxY; y += ChunkData.ChunkSize)
            {
                for (int z = MinZ; z < MaxZ; z += ChunkData.ChunkSize)
                {
                    Vector3Int positionChunk = new Vector3Int(x, y, z);
                    if (ChunkManager.Main.ChunksGameObject.TryGetValue(positionChunk, out GameObject existingChunk)) continue;


                    BlockType[] chunkBlocksData = new BlockType[ChunkData.CountBloks];
                    ChunkData chunkData = new ChunkData(chunkBlocksData, positionChunk, 0);
                    SpawnChunk(chunkData);
                    RenderChunk(chunkData);


                }
            }
        }
    }
    public void SpawnChunk(Vector3Int chunkPosition)
    {
        BlockType[] chunkBlocksData = new BlockType[ChunkData.CountBloks];
        ChunkData chunkData = new ChunkData(chunkBlocksData, chunkPosition, 0);


        GameObject newChunk = Instantiate(
            ChunkManager.Main.ChunkPrefab,
            chunkData.ChunkPosition,
            Quaternion.identity,
            gameObject.transform);

            newChunk.GetComponent<ChunkRendererAsync>().chunkData = chunkData;
            ChunkManager.Main.ChunksData.Add(chunkData.ChunkPosition, chunkData);
            ChunkManager.Main.ChunksGameObject.Add(chunkData.ChunkPosition, newChunk);
            ChunkManager.Main.ChunksIsActive.Add(chunkData.ChunkPosition, false);
        

    }
    public void SpawnChunk(ChunkData chunkData)
    {
        GameObject newChunk = Instantiate(
            ChunkManager.Main.ChunkPrefab,
            chunkData.ChunkPosition,
            Quaternion.identity,
            gameObject.transform);

        newChunk.GetComponent<ChunkRendererAsync>().chunkData = chunkData;
        ChunkManager.Main.ChunksData.Add(chunkData.ChunkPosition, chunkData);
        ChunkManager.Main.ChunksGameObject.Add(chunkData.ChunkPosition, newChunk);
        ChunkManager.Main.ChunksIsActive.Add(chunkData.ChunkPosition, false);
    }
    public void RenderChunk(ChunkData chunkData)
    {
        ChunkManager.Main.ChunksGameObject[chunkData.ChunkPosition].GetComponent<ChunkRendererAsync>().RenderingMeshAsync();
    }
}
