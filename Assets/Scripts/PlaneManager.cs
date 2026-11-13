using System;
using System.Collections.Generic;
using UnityEngine;
using static BuildGrid;

public class PlaneManager : Singleton<PlaneManager>
{
    [SerializeField] private SpawnerBuildArea spawnerBuildArea;
    [SerializeField] private SpawnerPlane spawnerPlane;

    [NonSerialized] public Dictionary<Vector3Int, BuildGrid> BuildGrids = new Dictionary<Vector3Int, BuildGrid>();
    [NonSerialized] public Dictionary<Vector3Int, GameObject> planeGameObjects = new Dictionary<Vector3Int, GameObject>();

    private Vector3Int lastPosCell;
    public void SpawnNewPlane(Vector3 posClick)
    {
        posClick.y = 0;
        Vector3Int posCellPlane = Vector3Int.FloorToInt(
            posClick / (size.x * sizeModul)) * (size.x * sizeModul);

        if (BuildGrids.ContainsKey(posCellPlane)) return;

        BuildGrid addBuildArea = spawnerBuildArea.SpawnNewBuildArea(posCellPlane).GetComponent<BuildGrid>();
        GameObject addPlane = spawnerPlane.SpawnNewPlane(posCellPlane);

        BuildGrids.Add(posCellPlane, addBuildArea);
        planeGameObjects.Add(posCellPlane, addPlane);

    }
    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;

    }

    private void OnEnable()
    {
        MouseInpute.Main.LeftClicked += OnLeftClick;
        MouseInpute.Main.RightClicked += OnRightClick;
        MouseInpute.Main.UpdateHit += OnUpdateHit;


    }

    private void OnDisable()
    {
        MouseInpute.Main.LeftClicked -= OnLeftClick;
        MouseInpute.Main.RightClicked -= OnRightClick;
        MouseInpute.Main.UpdateHit -= OnUpdateHit;

    }

    private void OnLeftClick(RaycastHit hit)
    {
        Vector3Int posCellPlane = GetPosArea(hit);

        if (BuildGrids.TryGetValue(posCellPlane, out BuildGrid buildGrid))
            buildGrid.SpawnStructur(hit);
    }
    private void OnRightClick(RaycastHit hit)
    {

        Vector3Int posCellPlane = GetPosArea(hit);

        if (BuildGrids.TryGetValue(posCellPlane, out BuildGrid buildGrid))
            buildGrid.DeleteStructur(hit);
    }
    private void OnUpdateHit(RaycastHit hit)
    {
        if (!BuildGrids.TryGetValue(GetPosArea(hit), out BuildGrid buildGrid)) return;
        if (GetPosCell(hit) != lastPosCell)
        {
            lastPosCell = GetPosCell(hit);
            AudioManager.Main.PlaySoundSelectCell();
        }
    }
}
