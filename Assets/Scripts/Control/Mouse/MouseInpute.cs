using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class MouseInpute : Singleton<MouseInpute>
{
    [SerializeField] private Camera camera;
    [SerializeField] private float timeSleepStart = 0.3f;
    [SerializeField] private float timeSleepClickGo = 0.05f;
    [SerializeField] private float timeSleepClickStop = 0.3f;


    private bool isActive = false;
    private Vector2 lastScrenPoint;
    [SerializeField] private int lenPixel = 5;
    private InputSystem_Actions inputSystem;
    private bool hasHit;
    RaycastHit hit;

    public event Action<RaycastHit> LeftClicked;
    public event Action<RaycastHit> RightClicked;
    public event Action<RaycastHit> UpdateHit;
    
    private bool rightActive = false;
    private bool leftActive = false;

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
        inputSystem.Player.MouseLeft.started += MouseClickLeftStart;
        inputSystem.Player.MouseRight.started += MouseClickRightStart;

        inputSystem.Player.MouseLeft.canceled += MouseClickLeftEnd;
        inputSystem.Player.MouseRight.canceled += MouseClickRightEnd;

    }
    private void OnDisable()
    {
        inputSystem.Player.MouseLeft.started -= MouseClickLeftStart;
        inputSystem.Player.MouseRight.started -= MouseClickRightStart;

        inputSystem.Player.MouseLeft.canceled -= MouseClickLeftEnd;
        inputSystem.Player.MouseRight.canceled -= MouseClickRightEnd;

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
        


    private IEnumerator MouseClickRight()
    {
        lastScrenPoint = Mouse.current.position.ReadValue();

        while (rightActive)
        {
            if (hasHit && isActive)
            {
                RightClicked?.Invoke(hit);
            }
            Vector2 curentScrenPoint = Mouse.current.position.ReadValue();
            if (Vector2.Distance(curentScrenPoint, lastScrenPoint) >= lenPixel)
            {
                yield return new WaitForSeconds(timeSleepClickGo);
            }
            else
            {
                yield return new WaitForSeconds(timeSleepClickStop);
            }
            lastScrenPoint = curentScrenPoint;
        }
    }

    private IEnumerator MouseClickLeft()
    {
        lastScrenPoint = Mouse.current.position.ReadValue();

        while (leftActive)
        {
            if (hasHit && isActive)
            {
                LeftClicked?.Invoke(hit);
            }
            Vector2 curentScrenPoint = Mouse.current.position.ReadValue();
            if (Vector2.Distance(curentScrenPoint, lastScrenPoint) >= lenPixel)
            {
                yield return new WaitForSeconds(timeSleepClickGo);
            }
            else
            {
                yield return new WaitForSeconds(timeSleepClickStop);
            }
            lastScrenPoint = curentScrenPoint;

        }
    }

    private void MouseClickRightStart(InputAction.CallbackContext context) 
    {
        rightActive = true;
        StartCoroutine(MouseClickRight());
    } 

    private void MouseClickLeftStart(InputAction.CallbackContext context)
    {
        leftActive = true;
        StartCoroutine(MouseClickLeft());
    }
    private void MouseClickLeftEnd(InputAction.CallbackContext context) => leftActive = false;
    private void MouseClickRightEnd(InputAction.CallbackContext context) => rightActive = false;



    private void OnDrawGizmos()
    {
        if (!hasHit) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(camera.transform.position, hit.point);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(hit.point, 1f);
    }

}
