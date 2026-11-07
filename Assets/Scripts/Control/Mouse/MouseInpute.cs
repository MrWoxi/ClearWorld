using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
public class MouseInpute : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] public BuilderStructure generator;
    private InputSystem_Actions inputSystem;
    private bool hasHit;
    RaycastHit hit;
    private void Awake()
    {
        if(!camera)
            camera = Camera.main;
        
        inputSystem = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        inputSystem.Enable();
        inputSystem.Player.MouseLeft.started += MouseClickLeft;
        inputSystem.Player.MouseRight.started += MouseClickRight;

    }
    private void OnDisable()
    {
        inputSystem.Player.MouseLeft.started -= MouseClickLeft;
        inputSystem.Player.MouseRight.started -= MouseClickRight;
        inputSystem.Disable();
    }



    private void Update()
    {
        CheckMousePosition();
    }
    private void CheckMousePosition()
    {
        Vector2 PosScreen = Mouse.current.position.ReadValue();
        Ray ray = camera.ScreenPointToRay(PosScreen);
        hasHit = Physics.Raycast(ray, out hit, 1000f);
        if (hasHit)
        {
            Vector3Int pointWorld = Vector3Int.RoundToInt(hit.point);
            Shader.SetGlobalFloat(Backlight.SelActiveId, 1f);
        }
        else
        {
            Shader.SetGlobalFloat(Backlight.SelActiveId, 0f);
        }

        Vector3 blockPos = Vector3Int.FloorToInt(hit.point - hit.normal * 0.01f); 
        Shader.SetGlobalVector(Backlight.SelBlockId, blockPos);

    }

    private void MouseClickRight(InputAction.CallbackContext context)
    {
        if (generator == null) return;
        if (!hasHit) return;
        generator.DeleteStructur(hit.point - hit.normal * 0.01f);
    }
    private void MouseClickLeft(InputAction.CallbackContext context)
    {
        if (generator == null) return;
        if (!hasHit) return;
        generator.SpawnStructur(hit.point + hit.normal * 8f);
    }

    private void OnDrawGizmos()
    {
        if (!hasHit) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(camera.transform.position, hit.point);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(hit.point, 1f);
    }

}
