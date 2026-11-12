using System;
using UnityEngine;

public class PlaneWorldSpawner : MonoBehaviour
{

    private int sizeCell = 16 * 8;
    private Vector3Int lastPosCell;

    private void OnEnable()
    {
        MouseInpute.Main.LeftClicked += OnLeftClick;
        MouseInpute.Main.UpdateHit += OnUpdateHit;
    }
    private void OnDisable()
    {
        MouseInpute.Main.LeftClicked -= OnLeftClick;
        MouseInpute.Main.UpdateHit -= OnUpdateHit;

    }
    private void OnUpdateHit(RaycastHit hit)
    {
        if (hit.collider == null || hit.collider.gameObject != gameObject) return;

        if (GetPosCell(hit) != lastPosCell)
        {
            lastPosCell = GetPosCell(hit);
            AudioManager.Main.PlaySoundSelectPlatformCell();
        }
    }



    private void OnLeftClick(RaycastHit hit)
    {
        if (hit.collider.gameObject != gameObject) return;

        AudioManager.Main.PlaySoundSpawnPlatform();
        PlaneManager.Main.SpawnNewPlane(hit.point);
    }
    private Vector3Int GetPosCell(RaycastHit hit) => Vector3Int.FloorToInt(hit.point / sizeCell) * sizeCell;

}
