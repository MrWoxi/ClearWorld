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
    public VisualEffect vfxBuild;
    public VisualEffect vfxDestroy;

    public float AudioWindow = 0.1f;
    public float DelayMultiplier = 0.1f;
    private const float timeKadar = 0.02f;

    GraphicsBuffer BlocksDataBufferBuild;
    GraphicsBuffer BlocksDataBufferDelete;


    List<BlockData> blocksDataBuild = new List<BlockData>();
    List<SoundData> soundsDataBuild = new List<SoundData>();

    List<BlockData> blocksDataDelete = new List<BlockData>();
    List<SoundData> soundsDataDelete = new List<SoundData>();


    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;
    }
    public float EnqueueBuild(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                           Vector3 positionClick, float lastTimeToken)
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


        if (lastTimeToken + timeKadar*2 >= Time.time + maxDelay)
        {
            maxDelay = lastTimeToken - Time.time + timeKadar * 2;
        }

        for (int i = startIndex; i < blocksDataBuild.Count; i++)
        {
            BlockData b = blocksDataBuild[i];
            b.liveTime = maxDelay;
            blocksDataBuild[i] = b;
        }

        return maxDelay;
    }

    public void EnqueueRemove(Vector3Int posStructure, StructureData newStructure, StructureData oldStructure,
                              Vector3 positionClick)
    {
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

                    soundsDataDelete.Add(currentSound);
                    blocksDataDelete.Add(currentBlock);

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

        if (blocksDataDelete.Count != 0)
        {
            SetDataAndPlaySoundDelete();
            SetDataParicleDelete(blocksDataDelete.ToArray());
            blocksDataDelete.Clear();
            soundsDataDelete.Clear();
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
                float Volume = (float)countVoxelInWindow / (soundsDataBuild.Count / 10);
                StartCoroutine(StartSoundBuild(soundsDataBuild[i], Volume));
                countVoxelInWindow = 0;
            }
        }
    }
    private void SetDataAndPlaySoundDelete()
    {
        AudioManager.Main.PlaySoundDestroyVoxel(1, soundsDataDelete[0].position, true);
    }
    private IEnumerator StartSoundBuild(SoundData sound, float multiplierVolume)
    {
        yield return new WaitForSeconds(sound.delay);
        AudioManager.Main.PlaySoundBuildVoxel(multiplierVolume, sound.position, true);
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
        vfxBuild.SetGraphicsBuffer("BlocksDataBuffer", BlocksDataBufferBuild);
        vfxBuild.SetInt("SpawnCount", particleCount);
        vfxBuild.SendEvent("OnPlay");
    }
    public void SetDataParicleDelete(BlockData[] blocksData)
    {
        BlocksDataBufferDelete?.Release();
        int particleCount = blocksData.Length;

        BlocksDataBufferDelete = new GraphicsBuffer(
            GraphicsBuffer.Target.Structured,
            particleCount,
            System.Runtime.InteropServices.Marshal.SizeOf<BlockData>()
        );


        BlocksDataBufferDelete.SetData(blocksData, 0, 0, particleCount);
        vfxDestroy.SetGraphicsBuffer("BlocksDataBuffer", BlocksDataBufferDelete);
        vfxDestroy.SetInt("SpawnCount", particleCount);
        vfxDestroy.SendEvent("OnPlay");
    }
    void OnDestroy()
    {
        BlocksDataBufferBuild?.Release();
        BlocksDataBufferDelete?.Release();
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