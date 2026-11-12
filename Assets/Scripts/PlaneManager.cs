using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class PlaneManager : Singleton<PlaneManager>
{
    [SerializeField] private SpawnerBuildArea spawnerBuildArea;
    [SerializeField] private SpawnerPlane spawnerPlane;

    private int sizePlane = 16 * 8;
    private int sizeCell = 16;



    [NonSerialized] public Dictionary<Vector3Int, BuildArea> BuilderStructures = new Dictionary<Vector3Int, BuildArea>();
    [NonSerialized] public Dictionary<Vector3Int, GameObject> planeGameObjects = new Dictionary<Vector3Int, GameObject>();

    private Vector3Int lastPosCell;
    public void SpawnNewPlane(Vector3 posClick)
    {
        posClick.y = 0;
        Vector3Int posCellPlane = Vector3Int.FloorToInt(
            posClick / sizePlane) * sizePlane;
        BuildArea addBuildArea = spawnerBuildArea.SpawnNewBuildArea(posCellPlane).GetComponent<BuildArea>();
        GameObject addPlane = spawnerPlane.SpawnNewPlane(posCellPlane);

        addBuildArea.planeManager = this;


        BuilderStructures.Add(posCellPlane, addBuildArea);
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
        MouseInpute.Main.RightClicked+= OnRightClick;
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

        if (BuilderStructures.TryGetValue(posCellPlane, out BuildArea buildArea))
            buildArea.SpawnStructur(hit);
    }
    private void OnRightClick(RaycastHit hit)
    {

        Vector3Int posCellPlane = GetPosArea(hit);

        if (BuilderStructures.TryGetValue(posCellPlane, out BuildArea buildArea))
            buildArea.DeleteStructur(hit);
    }
    private void OnUpdateHit(RaycastHit hit)
    {
        if (!BuilderStructures.TryGetValue(GetPosArea(hit), out BuildArea area)) return;
        if (GetPosCell(hit) != lastPosCell)
        {
            lastPosCell = GetPosCell(hit);
            AudioManager.Main.PlaySoundSelectCell();
        }
    }

    private Vector3Int GetPosCell(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / sizeCell) * sizeCell;

    private Vector3Int GetPosArea(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / sizePlane) * sizePlane;
    private Vector3Int GetPosArea(Vector3 pos) => Vector3Int.FloorToInt(pos / sizePlane) * sizePlane;

}
