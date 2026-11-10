using UnityEngine;

public class PlaneWorldSpawner : MonoBehaviour
{
    [SerializeField] PlaneManager planeManager;
    [SerializeField] MouseInpute input;

    private void OnEnable()
    {
        input.LeftClicked += OnLeftClick;
    }

    private void OnDisable()
    {
        input.LeftClicked -= OnLeftClick;
    }

    private void OnLeftClick(RaycastHit hit)
    {
        if(hit.collider.gameObject == gameObject)
            planeManager.SpawnNewPlane(hit.point);
    }

}
