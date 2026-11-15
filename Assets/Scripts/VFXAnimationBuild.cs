using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class VFXAnimationBuild : Singleton<VFXAnimationBuild>
{
    public VisualEffect vfx;
    public float AudioWindow = 0.1f;
    public float DelayMultiplier = 0.1f;
    public float TimeToSleep = 0.5f;
    public float TimeToTargetRandom = 0.5f;
    private Vector3 PosClick;


    GraphicsBuffer BlocksDataBuffer;

    List<BlockData> blocksData = new List<BlockData>();
    List<SoundData> soundsData = new List<SoundData>();


    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;
    }
    public float EnqueueBuild(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                           Vector3 positionClick)
    {
        PosClick = positionClick;
        float maxDelay = 0;
        int index = 0;
        BlockData currentBlock = new BlockData();
        SoundData currentSound = new SoundData();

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

                    currentBlock.position = posStructure + new Vector3Int(x, y, z);
                    currentBlock.color = newBlock.GetColor();
                    currentBlock.delay = Vector3.Distance(currentBlock.position, positionClick) * DelayMultiplier;

                    currentSound.position = posStructure + new Vector3Int(x, y, z);
                    currentSound.blockType = newBlock;
                    currentSound.delay = Vector3.Distance(currentBlock.position, positionClick) * DelayMultiplier;

                    soundsData.Add(currentSound);
                    blocksData.Add(currentBlock);
                    if (maxDelay < currentBlock.delay) { maxDelay = currentBlock.delay; }
                }


        for(int i = startIndex; i < blocksData.Count; i++)
        {
            BlockData b = blocksData[i];   
            b.liveTime = maxDelay;
            blocksData[i] = b;
        }
        return maxDelay + TimeToSleep + TimeToTargetRandom;
    }

    public void EnqueueRemove(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                              Vector3 positionClick)
    {
        PosClick = positionClick;
        if (oldStructure == null) return;   

        int index = 0;
        
        BlockData currentBlock = new BlockData();
        SoundData currentSound = new SoundData();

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

                    currentBlock.position = pos;
                    currentBlock.color = oldBlock.GetColor();
                    currentBlock.delay = 0f;
                    currentBlock.liveTime = Vector3.Distance(pos, positionClick) * DelayMultiplier;

                    currentSound.position = posStructure + new Vector3Int(x, y, z);
                    currentSound.blockType = newBlock;
                    currentSound.delay = Vector3.Distance(pos, positionClick) * DelayMultiplier;

                    soundsData.Add(currentSound);
                    blocksData.Add(currentBlock);

                }
    }
    private void LateUpdate()
    {
        if (blocksData.Count == 0) return;

        SetDataAndPlaySound();
        SetDataParicle(blocksData.ToArray());
        blocksData.Clear();
        soundsData.Clear();

    }

    private void SetDataAndPlaySound()
    {
        soundsData.Sort();
        float lastdelay = float.NegativeInfinity;

        for (int i = 0; i < soundsData.Count; i++)
        {
            if (soundsData[i].delay - lastdelay >= AudioWindow)
            {
                lastdelay = soundsData[i].delay;
                StartCoroutine(StartSound(soundsData[i].delay));
            }
        }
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
        vfx.SetVector3("PosClick", PosClick);
        vfx.SetFloat("TimeToSleep", TimeToSleep);
        vfx.SetFloat("TimeToTargetRandom", TimeToTargetRandom);
        vfx.SendEvent("OnPlay");
    }
    void OnDestroy()
    {
        BlocksDataBuffer?.Release();
    }
}

[VFXType(VFXTypeAttribute.Usage.GraphicsBuffer)]
public struct BlockData : IComparable<BlockData>
{
    public Vector3 position;
    public Vector3 color;
    public float liveTime;
    public float delay;
    public int CompareTo(BlockData other)
    {
        return delay.CompareTo(other.delay);
    }

}

public struct SoundData : IComparable<SoundData>
{
    public Vector3 position;
    public BlockType blockType;
    public float delay;

    public int CompareTo(SoundData other)
    {
        return delay.CompareTo(other.delay);
    }
}
