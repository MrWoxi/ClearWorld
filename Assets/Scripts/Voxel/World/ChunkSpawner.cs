using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ChunkSpawner : MonoBehaviour
{

    [SerializeField] int ChunkViewRadiusY = 4;
    [SerializeField] int ChunkViewRadiusX = 4;
    [SerializeField] int ChunkViewRadiusZ = 4;


    [SerializeField] ChunkManager chunkManager;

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
                    if (chunkManager.ChunksGameObject.TryGetValue(positionChunk, out GameObject existingChunk)) continue;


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
            chunkManager.ChunkPrefab,
            chunkData.ChunkPosition,
            Quaternion.identity,
            gameObject.transform);

            newChunk.GetComponent<ChunkRendererAsync>().chunkData = chunkData;
            chunkManager.ChunksData.Add(chunkData.ChunkPosition, chunkData);
            chunkManager.ChunksGameObject.Add(chunkData.ChunkPosition, newChunk);
            chunkManager.ChunksIsActive.Add(chunkData.ChunkPosition, false);
        

    }
    public void SpawnChunk(ChunkData chunkData)
    {
        GameObject newChunk = Instantiate(
            chunkManager.ChunkPrefab,
            chunkData.ChunkPosition,
            Quaternion.identity,
            gameObject.transform);

        newChunk.GetComponent<ChunkRendererAsync>().chunkData = chunkData;
        chunkManager.ChunksData.Add(chunkData.ChunkPosition, chunkData);
        chunkManager.ChunksGameObject.Add(chunkData.ChunkPosition, newChunk);
        chunkManager.ChunksIsActive.Add(chunkData.ChunkPosition, false);
    }
    public void RenderChunk(ChunkData chunkData)
    {
        chunkManager.ChunksGameObject[chunkData.ChunkPosition].GetComponent<ChunkRendererAsync>().RenderingMeshAsync();
    }
}
