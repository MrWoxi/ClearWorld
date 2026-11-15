using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class AnimationVFX : Singleton<AnimationVFX>
{
    public VisualEffect BuildVFX;
    public VisualEffect DestroyVFX;

    public float AudioWindow = 0.1f;
    public float DelayMultiplier = 0.1f;

    GraphicsBuffer BlocksDataBufferBuild;
    GraphicsBuffer BlocksDataBufferDestroy;

    List<BlockData> blocksDataDestroy = new List<BlockData>();
    List<SoundData> soundsDataDestroy = new List<SoundData>();
    Vector3 positionClickDestroy;


    List<BlockData> blocksDataBuild = new List<BlockData>();
    List<SoundData> soundsDataBuild = new List<SoundData>();


    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;
    }
    public float EnqueueBuild(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                           Vector3 positionClick)
    {
        float maxDelay = 0;
        int index = 0;
        BlockData currentBlock = new BlockData();
        SoundData currentSound = new SoundData();

        int startIndex = blocksDataBuild.Count;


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

                    soundsDataBuild.Add(currentSound);
                    blocksDataBuild.Add(currentBlock);
                    if (maxDelay < currentBlock.delay) { maxDelay = currentBlock.delay; }
                }


        for (int i = startIndex; i < blocksDataBuild.Count; i++)
        {
            BlockData b = blocksDataBuild[i];
            b.liveTime = maxDelay;
            blocksDataBuild[i] = b;
        }
        return maxDelay;
    }

    public void EnqueueDestroy(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                              Vector3 positionClick)
    {
        if (oldStructure == null) return;

        positionClickDestroy = positionClick;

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

                    soundsDataDestroy.Add(currentSound);
                    blocksDataDestroy.Add(currentBlock);

                }
    }
    private void LateUpdate()
    {
        if (blocksDataBuild.Count != 0)
        {
            SetDataAndPlaySoundBuild();
            SetDataParicleBuild(blocksDataBuild.ToArray());
            blocksDataBuild.Clear();
            soundsDataBuild.Clear();
        }

        if (blocksDataDestroy.Count != 0)
        {
            SetDataAndPlaySoundDestroy();
            SetDataParicleDestroy(blocksDataDestroy.ToArray());
            blocksDataDestroy.Clear();
            soundsDataDestroy.Clear();
        }
    }


    private void SetDataAndPlaySoundBuild()
    {
        soundsDataBuild.Sort();
        float lastdelay = float.NegativeInfinity;
        int countVoxelInWindow = 0;
        for (int i = 0; i < soundsDataBuild.Count; i++)
        {
            countVoxelInWindow++;
            if (soundsDataBuild[i].delay - lastdelay >= AudioWindow)
            {
                lastdelay = soundsDataBuild[i].delay;
                StartCoroutine(StartSoundBuild(soundsDataBuild[i].delay, (float)countVoxelInWindow / (soundsDataBuild.Count / 10)));
                countVoxelInWindow = 0;
            }
        }
    }
    private IEnumerator StartSoundBuild(float delay, float multiplierVolume)
    {
        yield return new WaitForSeconds(delay);
        AudioManager.Main.PlaySoundBuildVoxel(multiplierVolume);
    }


    public void SetDataParicleBuild(BlockData[] blocksData)
    {
        BlocksDataBufferBuild?.Release();
        int particleCount = blocksData.Length;

        BlocksDataBufferBuild = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            System.Runtime.InteropServices.Marshal.SizeOf<BlockData>()
        );


        BlocksDataBufferBuild.SetData(blocksData, 0, 0, particleCount);
        BuildVFX.SetGraphicsBuffer("BlocksDataBuffer", BlocksDataBufferBuild);
        BuildVFX.SetInt("SpawnCount", particleCount);
        BuildVFX.SendEvent("OnPlay");
    }


    private void SetDataAndPlaySoundDestroy()
    {
        soundsDataDestroy.Sort();
        float lastdelay = float.NegativeInfinity;
        int countVoxelInWindow = 0;
        for (int i = 0; i < soundsDataDestroy.Count; i++)
        {
            countVoxelInWindow++;
            if (soundsDataDestroy[i].delay - lastdelay >= AudioWindow)
            {
                lastdelay = soundsDataDestroy[i].delay;
                StartCoroutine(StartSoundDestroy(soundsDataDestroy[i].delay, (float)countVoxelInWindow / (soundsDataDestroy.Count / 10)));
                countVoxelInWindow = 0;
            }
        }
    }
    private IEnumerator StartSoundDestroy(float delay, float multiplierVolume)
    {
        yield return new WaitForSeconds(delay);
        AudioManager.Main.PlaySoundDestroyVoxel(multiplierVolume);
    }


    public void SetDataParicleDestroy(BlockData[] blocksData)
    {
        BlocksDataBufferDestroy?.Release();
        int particleCount = blocksData.Length;

        BlocksDataBufferDestroy = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            System.Runtime.InteropServices.Marshal.SizeOf<BlockData>()
        );


        BlocksDataBufferDestroy.SetData(blocksData, 0, 0, particleCount);
        DestroyVFX.SetGraphicsBuffer("BlocksDataBuffer", BlocksDataBufferDestroy);
        DestroyVFX.SetInt("SpawnCount", particleCount);
        DestroyVFX.SetVector3("PosClick", positionClickDestroy);
        DestroyVFX.SendEvent("OnPlay");
    }

    void OnDestroy()
    {
        BlocksDataBufferBuild?.Release();
        BlocksDataBufferDestroy?.Release();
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