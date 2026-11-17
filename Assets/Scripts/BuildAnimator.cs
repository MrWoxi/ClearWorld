using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using static BuildGrid;
public class BuildAnimator : MonoBehaviour
{

    BuildRules buildRules;
    BuildGrid buildGrid;

    private const float timeKadar = 0.02f;

    StructureData[] oldCells;
    public StructureData[] cells;
    (int version, float time)[] versionTokensHouse;


    private void Awake()
    {
        buildGrid = GetComponent<BuildGrid>();
        buildRules = GetComponent<BuildRules>();
    }

    private void Start()
    {
        versionTokensHouse = new (int version, float time)[countStructureInArea];
        cells = new StructureData[countStructureInArea];
        oldCells = new StructureData[countStructureInArea];
        Array.Fill(cells, buildRules.AirStructure, 0, cells.Length);
        Array.Fill(oldCells, buildRules.AirStructure, 0, cells.Length);

    }



    public void SpawnStructur(int index, Vector3 ClicPos)
    {
        if (!buildRules.AddHouse(index)) return;

        Array.Copy(cells, oldCells, countStructureInArea);
        cells = buildRules.GetUpdateCells();

        BuildVisual(ClicPos);
    }

    public void DeleteStructur(int index, Vector3 ClicPos)
    {
        if (!buildRules.RemoveHouse(index)) return;

        Array.Copy(cells, oldCells, countStructureInArea);
        cells = buildRules.GetUpdateCells();

        RemoveVisual(ClicPos);
    }
    private void BuildVisual(Vector3 ClicPos)
    {
        List<int> indexs = new List<int>();

        for(int i = 0; i < countStructureInArea; i++)
        {
            if (oldCells[i] == cells[i]) continue; 

            indexs.Add(i);
        }

        float[] durations = new float[indexs.Count];
        for (int i = 0; i < indexs.Count; i++)
        {
            int index = indexs[i];
            durations[i] = VFXAnimationBuild.Main.EnqueueBuild(buildGrid.GetWorldPos(index), cells[index], oldCells[index], ClicPos, versionTokensHouse[index].time) - timeKadar;
            versionTokensHouse[index].time = Time.time + durations[i];
            versionTokensHouse[index].version = versionTokensHouse[index].version + 1;

        }

        for (int i = 0; i < indexs.Count; i++)
        {
            int index = indexs[i];
            StartCoroutine(SpawnStructureBuild(index, cells[index], durations[i], versionTokensHouse[index]));
            
        }
    }

    private void RemoveVisual(Vector3 ClicPos)
    {
        List<int> indexs = new List<int>();

        for (int i = 0; i < countStructureInArea; i++)
        {
            if (oldCells[i] == cells[i]) continue;

            indexs.Add(i);
        }

        for (int i = 0; i < indexs.Count; i++)
        {
            int index = indexs[i];
            if(versionTokensHouse[index].time != 0)
            {
                versionTokensHouse[index].time += timeKadar*2;
            }
            versionTokensHouse[index].version += 1;
            StartCoroutine(VFXRemoveStart(index, ClicPos, versionTokensHouse[index]));
            StartCoroutine(SpawnStructureRemove(index, cells[index], versionTokensHouse[index]));
            
        }
    }
    private IEnumerator SpawnStructureBuild(int index, StructureData structureData, float delay, (int version, float time) token)
    {
        yield return new WaitForSeconds(delay);
        if(token.version == versionTokensHouse[index].version)
        {
            versionTokensHouse[index].time = 0;
        }
        ChunkManager.Main.ReplaceOnStructure(buildGrid.GetWorldPos(index), structureData);
        oldCells[index] = structureData;
    }
    private IEnumerator VFXRemoveStart(int index, Vector3 ClicPos, (int version, float time) token)
    {
        if (token.time > 0) yield return new WaitForSeconds(token.time - Time.time);
        VFXAnimationBuild.Main.EnqueueRemove(buildGrid.GetWorldPos(index), cells[index], oldCells[index], ClicPos);
    }
    private IEnumerator SpawnStructureRemove(int index, StructureData structureData, (int version, float time) token)
    {
        if(token.time > 0) yield return new WaitForSeconds(token.time - Time.time);
        if (token.version == versionTokensHouse[index].version)
        {
            versionTokensHouse[index].time = 0;
        }
        ChunkManager.Main.ReplaceOnStructure(buildGrid.GetWorldPos(index), structureData);
        oldCells[index] = structureData;
    }





}