using System;
using System.Drawing;
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(BuildRules), typeof(BuildAnimator))]
public class BuildGrid : MonoBehaviour
{
    BuildAnimator buildAnimator;
    public Vector3Int startPositions ;
    static public Vector3Int size = new Vector3Int(8, 8 ,8);
    static public int countStructureInArea = size.x * size.y* size.z;

    static public int sizeModul = 64;


    private void Awake()
    {
        buildAnimator = GetComponent<BuildAnimator>();
    }

    public void SpawnStructur(RaycastHit hit)
    {

        Vector3Int posCell = Vector3Int.FloorToInt(
            ((hit.point + hit.normal * sizeModul/2) - startPositions) / sizeModul);
        if (GetIsOut(posCell)) return;
        buildAnimator.SpawnStructur(GetIndex(posCell), hit.point);
    }

    public void DeleteStructur(RaycastHit hit)
    {

        Vector3Int posCell = Vector3Int.FloorToInt(
            ((hit.point - hit.normal * sizeModul / 2) - startPositions) / sizeModul);
        if (GetIsOut(posCell)) return;
        buildAnimator.DeleteStructur(GetIndex(posCell), hit.point);
    }


    private bool GetIsOut(Vector3Int posCell)
    {
        return
           (posCell.x < 0 || posCell.x >= size.x ||
            posCell.y < 0 || posCell.y >= size.y ||
            posCell.z < 0 || posCell.z >= size.z);
    }
    public static int GetIndex(int x, int y, int z) => x + y * size.x + z * size.x * size.y;
    public static int GetIndex(Vector3Int pos) => pos.x + pos.y * size.x + pos.z * size.x * size.y;
    public static void XYZ(int index, out int x, out int y, out int z)
    {
        x = index % size.x;
        y = (index / size.x) % size.y;
        z = index / (size.x * size.y);
    }
    public Vector3Int GetWorldPos(int index)
    {
        int x = index % size.x;
        int y = (index / size.x) % size.y;
        int z = index / (size.x * size.y);
        return new Vector3Int(x, y, z) * sizeModul + startPositions;
    }
    public static Vector3Int GetPosCell(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / sizeModul) * sizeModul;

    public static Vector3Int GetPosArea(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / (size.x * sizeModul)) * (size.x * sizeModul);
    public static Vector3Int GetPosArea(Vector3 pos) => Vector3Int.FloorToInt(pos / (size.x * sizeModul)) * (size.x * sizeModul);
}
