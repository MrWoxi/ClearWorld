using UnityEngine;

public class SpawnerBuildArea : MonoBehaviour
{
    [SerializeField] GameObject prefabBuildArea;
    public GameObject SpawnNewBuildArea(Vector3Int posSpawn)
    {
        return Instantiate(prefabBuildArea, posSpawn, Quaternion.identity, transform);
    }
}
