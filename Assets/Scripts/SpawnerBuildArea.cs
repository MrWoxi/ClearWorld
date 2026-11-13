using UnityEngine;

public class SpawnerBuildArea : MonoBehaviour
{
    [SerializeField] GameObject prefabBuildArea;
    public GameObject SpawnNewBuildArea(Vector3Int posSpawn)
    {
        GameObject area =  Instantiate(prefabBuildArea, posSpawn, Quaternion.identity, transform);
        area.GetComponent<BuildGrid>().startPositions = posSpawn;
        return area;
    }
}
