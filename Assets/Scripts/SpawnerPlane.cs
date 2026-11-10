using UnityEngine;
using UnityEngine.UIElements;

public class SpawnerPlane : MonoBehaviour
{
    [SerializeField] GameObject prefabPlane;
    public GameObject SpawnNewPlane(Vector3Int posSpawn)
    {
        return Instantiate(prefabPlane, posSpawn, Quaternion.identity, transform);    
    }
}
