using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class VFXAnimationBuild : Singleton<VFXAnimationBuild>
{
    public VisualEffect vfx;
    public float AudioWindow = 0.1f;

    GraphicsBuffer BlocksDataBuffer;
    List<BlockData> blocksData = new List<BlockData>();

    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;
    }
    public float EnqueueBuild(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                           Vector3 positionClick, float delayMultiplier)
    {
        float maxDelay = 0;
        int index = 0;
        BlockData addBlock = new BlockData();
        int startIndex = blocksData.Count;


        for (int z = 0; z < newStructure.Size_Z; z++)
            for (int y = 0; y < newStructure.Size_Y; y++)
                for (int x = 0; x < newStructure.Size_X; x++)
                {
                    BlockType oldBlock = oldStructure.Blocks[index];
                    BlockType newBlock = newStructure.Blocks[index];
                    index++;

                    if (oldBlock == newBlock) continue;
                    if (newBlock == BlockType.Air) continue;

                    addBlock.position = posStructure + new Vector3Int(x, y, z);
                    addBlock.color = newBlock.GetColor();
                    addBlock.delay = Vector3.Distance(addBlock.position, positionClick) * delayMultiplier;
                    blocksData.Add(addBlock);
                    if (maxDelay < addBlock.delay) { maxDelay = addBlock.delay; }
                }


        for(int i = startIndex; i < blocksData.Count; i++)
        {
            BlockData b = blocksData[i];   
            b.liveTime = maxDelay;
            blocksData[i] = b;
        }
        return maxDelay;
    }

    public void EnqueueRemove(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                              Vector3 positionClick, float delayMultiplier)
    {
        if (oldStructure == null) return;   

        int index = 0;

        for (int z = 0; z < oldStructure.Size_Z; z++)
            for (int y = 0; y < oldStructure.Size_Y; y++)
                for (int x = 0; x < oldStructure.Size_X; x++)
                {
                    BlockType oldBlock = oldStructure.Blocks[index];
                    BlockType newBlock = newStructure.Blocks[index];
                    index++;                                  

                    if (oldBlock == BlockType.Air) continue;  
                    if (oldBlock == newBlock) continue;       

                   
                    Vector3 pos = posStructure + new Vector3Int(x, y, z);

                    blocksData.Add(new BlockData
                    {
                        position = pos,
                        color = oldBlock.GetColor(),          
                        delay = 0f,
                        liveTime = Vector3.Distance(pos, positionClick) * delayMultiplier
                    });
                }
    }
    private void LateUpdate()
    {
        if (blocksData.Count == 0) return;
        float[] delays = new float[blocksData.Count];
        for (int i = 0; i < blocksData.Count; i++)
        {
            delays[i] = blocksData[i].delay;
        }
        Array.Sort(delays);
        float lastdelay = float.NegativeInfinity;

        for (int i = 0; i < delays.Length; i++)
        {
            if (delays[i] - lastdelay >= AudioWindow)
            {
                lastdelay = delays[i];
                StartCoroutine(StartSound(delays[i]));
            }
        }

        SetDataParicle(blocksData.ToArray());
        blocksData.Clear();
    }



    private IEnumerator StartSound(float delay)
    {
        yield return new WaitForSeconds(delay);
        AudioManager.Main.PlaySoundBuildVoxel();
    }


    public void SetDataParicle(BlockData[] blocksData)
    {
        BlocksDataBuffer?.Release();
        int particleCount = blocksData.Length;

        BlocksDataBuffer = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            System.Runtime.InteropServices.Marshal.SizeOf<BlockData>()
        );


        BlocksDataBuffer.SetData(blocksData, 0, 0, particleCount);
        vfx.SetGraphicsBuffer("BlocksDataBuffer", BlocksDataBuffer);
        vfx.SetInt("SpawnCount", particleCount);
        vfx.SendEvent("OnPlay");
    }
    void OnDestroy()
    {
        BlocksDataBuffer?.Release();
    }
}

[VFXType(VFXTypeAttribute.Usage.GraphicsBuffer)]
public struct BlockData
{
    public Vector3 position;
    public Vector3 color;
    public float liveTime;
    public float delay;

}