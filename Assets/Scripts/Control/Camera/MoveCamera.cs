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

    [Header("Зум стрелками")]
    public float ZoomSpeed = 1f;       // скорость зума (1 = ~63% дистанции за секунду)
    public float MinDistance = 10f;    // минимальная дистанция до центра
    public float MaxDistance = 500f;   // максимальная дистанция до центра

    [Header("Центр круга")]
    public Vector3 Target = Vector3.zero;

    private void LateUpdate()
    {
        if (Keyboard.current != null)
        {
            // Вращение вокруг центра: A / D
            float rotate = 0f;
            if (Keyboard.current.dKey.isPressed) rotate += 1f;
            if (Keyboard.current.aKey.isPressed) rotate -= 1f;
            AngleDegrees += rotate * Speed * Time.deltaTime;

            // Зум: стрелка вверх = ближе, вниз = дальше
            float zoom = 0f;
            if (Keyboard.current.wKey.isPressed) zoom += 1f;
            if (Keyboard.current.sKey.isPressed) zoom -= 1f;

            if (zoom != 0f)
                Zoom(zoom * Time.deltaTime);
        }

        ApplyPosition();
    }

    /// <summary>
    /// Зум к центру. amount > 0 — приближение, amount < 0 — отдаление.
    /// Радиус и высота масштабируются одним коэффициентом, поэтому
    /// камера движется строго по линии "камера -> центр".
    /// </summary>
    public void Zoom(float amount)
    {
        float distance = Mathf.Sqrt(Radius * Radius + Height * Height);
        if (distance < 0.0001f) return;

        float factor = Mathf.Exp(-amount * ZoomSpeed);
        float newDistance = Mathf.Clamp(distance * factor, MinDistance, MaxDistance);
        float k = newDistance / distance;

        Radius *= k;
        Height *= k;

        // Не даём радиусу уйти ниже минимума (с сохранением пропорции)
        if (Radius < MinRadius)
        {
            float fix = MinRadius / Mathf.Max(Radius, 0.0001f);
            Radius *= fix;
            Height *= fix;
        }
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