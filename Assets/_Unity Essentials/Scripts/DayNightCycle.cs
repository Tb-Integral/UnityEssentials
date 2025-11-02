using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Настройки цикла дня")]
    [Tooltip("Количество секунд, за которое совершается полный оборот (один день).")]
    [SerializeField] private float dayDurationInSeconds = 120f;

    [Tooltip("Начальный угол вращения источника света.")]
    [SerializeField] private float startRotation = 0f;

    private void Start()
    {
        // Устанавливаем начальное положение света
        transform.rotation = Quaternion.Euler(startRotation, 0f, 0f);
    }

    private void Update()
    {
        // Если значение некорректно — выходим
        if (dayDurationInSeconds <= 0f) return;

        // Скорость вращения в градусах в секунду
        float rotationSpeed = 360f / dayDurationInSeconds;

        // Поворачиваем свет вокруг оси X
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
