using UnityEngine;
using UnityEngine.InputSystem;

public class MoveCamera : MonoBehaviour
{
    [Header("Положение на круге")]
    public float AngleDegrees = 45f;   // угол на круге (0 = ось +X, 90 = ось +Z)
    public float Height = 80f;         // высота камеры над Target.y
    public float Radius = 150f;        // радиус круга

    [Header("Наклон камеры")]
    [Range(-89f, 89f)]
    public float Pitch = 30f;          // + смотрит вниз, - смотрит вверх

    [Header("Управление")]
    public float Speed = 60f;          // градусов в секунду при A/D
    public float MinRadius = 5f;

    [Header("Центр круга")]
    public Vector3 Target = Vector3.zero;

    private void LateUpdate()
    {
        if (Keyboard.current != null)
        {
            float input = 0f;
            if (Keyboard.current.dKey.isPressed) input += 1f;
            if (Keyboard.current.aKey.isPressed) input -= 1f;
            AngleDegrees += input * Speed * Time.deltaTime;
        }

        ApplyPosition();
    }

    private void ApplyPosition()
    {
        float a = AngleDegrees * Mathf.Deg2Rad;

        transform.position = Target + new Vector3(
            Mathf.Cos(a) * Radius,
            Height,
            Mathf.Sin(a) * Radius);

        // Горизонтальное направление: из камеры к центру, высота игнорируется
        Vector3 toCenter = Target - transform.position;
        toCenter.y = 0f;

        float yaw = Mathf.Atan2(toCenter.x, toCenter.z) * Mathf.Rad2Deg;

        // Euler(pitch, yaw, 0): pitch вокруг X, yaw вокруг Y
        transform.rotation = Quaternion.Euler(Pitch, yaw, 0f);
    }

    public void ChangeRadius(float delta)
    {
        Radius = Mathf.Max(MinRadius, Radius + delta);
    }

    private void OnValidate()
    {
        ApplyPosition();
    }
}