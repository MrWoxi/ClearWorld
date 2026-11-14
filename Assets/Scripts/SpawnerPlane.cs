using UnityEngine;
using UnityEngine.UIElements;

public class SpawnerPlane : MonoBehaviour
{
    [SerializeField] GameObject prefabPlane;
    [SerializeField] CameraDataUpdate animation;
    public GameObject SpawnNewPlane(Vector3Int posSpawn)
    {
        GameObject plain  = Instantiate(prefabPlane, posSpawn, Quaternion.identity, transform);
        animation.AnimationSpawn(plain.transform.GetChild(0).position);

        return plain;
    }
}
