using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class PlaneManager : MonoBehaviour
{
    [SerializeField] public ChunkManager chunkManager;
    [SerializeField] public VFXAnimationBuild _VFXAnimationBuild;
    [SerializeField] private SpawnerBuildArea spawnerBuildArea;
    [SerializeField] private SpawnerPlane spawnerPlane;
    private int SizePlane = 16 * 8;
    [SerializeField] MouseInpute input;

    [NonSerialized] public Dictionary<Vector3Int, BuildArea> BuilderStructures = new Dictionary<Vector3Int, BuildArea>();
    [NonSerialized] public Dictionary<Vector3Int, GameObject> planeGameObjects = new Dictionary<Vector3Int, GameObject>();


    public void SpawnNewPlane(Vector3 posClick)
    {
        posClick.y = 0;
        Vector3Int posCellPlane = Vector3Int.FloorToInt(
            posClick / SizePlane) * SizePlane;
        BuildArea addBuildArea = spawnerBuildArea.SpawnNewBuildArea(posCellPlane).GetComponent<BuildArea>();
        GameObject addPlane = spawnerPlane.SpawnNewPlane(posCellPlane);

        addBuildArea.planeManager = this;


        BuilderStructures.Add(posCellPlane, addBuildArea);
        planeGameObjects.Add(posCellPlane, addPlane);

    }


    private void OnEnable()
    {
        input.LeftClicked += OnLeftClick;
        input.RightClicked+= OnRightClick;

    }

    private void OnDisable()
    {
        input.LeftClicked -= OnLeftClick;
        input.RightClicked -= OnRightClick;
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
    private Vector3Int GetPosArea(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / SizePlane) * SizePlane;
    private Vector3Int GetPosArea(Vector3 pos) => Vector3Int.FloorToInt(pos / SizePlane) * SizePlane;

}
