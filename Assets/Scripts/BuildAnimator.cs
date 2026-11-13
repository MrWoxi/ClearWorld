using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BuildGrid;
public class BuildAnimator : MonoBehaviour
{

    BuildRules buildRules;
    BuildGrid buildGrid;


    StructureData[] oldCells;
    StructureData[] cells;

    private void Awake()
    {
        buildGrid = GetComponent<BuildGrid>();
        buildRules = GetComponent<BuildRules>();
    }

    private void Start()
    {
        cells = buildRules.GetUpdateCells();
        oldCells = new StructureData[countStructureInArea];
        Array.Copy(cells, oldCells, cells.Length);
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
            durations[i] = VFXAnimationBuild.Main.EnqueueBuild(buildGrid.GetWorldPos(index), cells[index], oldCells[index], ClicPos, 0.1f) - 0.01f;
        }

        for (int i = 0; i < indexs.Count; i++)
        {
            int index = indexs[i];
            StartCoroutine(SpawnStructure(index, cells[index], durations[i]));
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
            VFXAnimationBuild.Main.EnqueueRemove(buildGrid.GetWorldPos(index), cells[index], oldCells[index], ClicPos, 0.1f);
        }

        for (int i = 0; i < indexs.Count; i++)
        {
            int index = indexs[i];
            ChunkManager.Main.ReplaceOnStructure(buildGrid.GetWorldPos(index), cells[index]);
        }
    }
    private IEnumerator SpawnStructure(int index, StructureData structureData, float delay)
    {
        yield return new WaitForSeconds(delay);
        ChunkManager.Main.ReplaceOnStructure(buildGrid.GetWorldPos(index), structureData);
        oldCells[index] = structureData;
    }





}