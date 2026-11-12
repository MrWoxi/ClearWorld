using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class MouseInpute : Singleton<MouseInpute>
{
    [SerializeField] private Camera camera;
    [SerializeField] private float timeSleepStart = 0.3f;
    private bool isActive = false;


    private InputSystem_Actions inputSystem;
    private bool hasHit;
    RaycastHit hit;

    public event Action<RaycastHit> LeftClicked;
    public event Action<RaycastHit> RightClicked;
    public event Action<RaycastHit> UpdateHit;
    

    private Vector3Int lastHitPoint;

    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;

        if (!camera)
            camera = Camera.main;
        
        inputSystem = new InputSystem_Actions();
    }

    private IEnumerator TimeSleepStart(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        isActive = true;
    }
    private void Start()
    {
        CheckMousePosition();
        StartCoroutine(TimeSleepStart(timeSleepStart));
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
        IsUpdateHit();
    }
    private void CheckMousePosition()
    {

        lastHitPoint = Vector3Int.FloorToInt(hit.point);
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
    private void IsUpdateHit()
    {
        if(Vector3Int.FloorToInt(hit.point) != lastHitPoint) { UpdateHit?.Invoke(hit); }
    }
        


    private void MouseClickRight(InputAction.CallbackContext context)
    {
        if (!hasHit || !isActive) return;
            RightClicked?.Invoke(hit);
    }
    private void MouseClickLeft(InputAction.CallbackContext context)
    {
        if (!hasHit || !isActive) return;
            LeftClicked?.Invoke(hit);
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
