using UnityEngine;

public class CircleMoverController : MonoBehaviour
{
    [Header("Целевой объект")]
    [SerializeField] private Transform targetTransform;   // Объект, который будем двигать
    [SerializeField] private Rigidbody2D targetRb;       // Rigidbody2D целевого объекта (опционально)

    [Header("Параметры окружности")]
    [SerializeField] private float radius = 5f;          // Радиус окружности
    [SerializeField] private float speed = 2f;           // Линейная скорость движения по окружности (в единицах/сек)
    [SerializeField] private bool clockwise = true;      // Направление: true - по часовой, false - против

    [Header("Настройки движения")]
    [SerializeField] private bool usePhysics = true;     // Использовать MovePosition (true) или прямое изменение позиции (false)

    private float currentAngle;   // Текущий угол в радианах

    private void Start()
    {
        // Проверяем, назначен ли целевой объект
        if (targetTransform == null)
        {
            Debug.LogError("CircleMoverController: targetTransform не назначен!", this);
            enabled = false;
            return;
        }

        // Если используем физику, но Rigidbody2D не назначен - попробуем получить его с целевого объекта
        if (usePhysics && targetRb == null)
        {
            targetRb = targetTransform.GetComponent<Rigidbody2D>();
            if (targetRb == null)
            {
                Debug.LogWarning("CircleMoverController: У целевого объекта нет Rigidbody2D, переключаемся на перемещение через Transform.", this);
                usePhysics = false;
            }
        }

        // Начальная позиция на окружности (угол = 0)
        currentAngle = 0f;
        UpdatePosition(currentAngle);
    }

    private void FixedUpdate()
    {
        if (targetTransform == null) return;

        // Вычисляем приращение угла за кадр (линейная скорость -> угловая)
        float angularSpeed = speed / radius; // радиан в секунду
        float deltaAngle = angularSpeed * (usePhysics ? Time.fixedDeltaTime : Time.deltaTime);
        if (!clockwise) deltaAngle = -deltaAngle;

        currentAngle += deltaAngle;

        // Нормализация угла (опционально, чтобы не расти бесконечно)
        if (currentAngle > Mathf.PI * 2f) currentAngle -= Mathf.PI * 2f;
        if (currentAngle < 0f) currentAngle += Mathf.PI * 2f;

        UpdatePosition(currentAngle);
    }

    private void UpdatePosition(float angleRad)
    {
        Vector2 newPosition = new Vector2(
            Mathf.Cos(angleRad) * radius,
            Mathf.Sin(angleRad) * radius
        );

        if (usePhysics && targetRb != null)
        {
            targetRb.MovePosition(newPosition);
        }
        else
        {
            targetTransform.position = newPosition;
        }
    }

    // Визуализация окружности в редакторе
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            Gizmos.color = Color.green;
            const int segments = 50;
            Vector3 prevPoint = new Vector3(Mathf.Cos(0) * radius, Mathf.Sin(0) * radius, 0);
            for (int i = 1; i <= segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                Vector3 newPoint = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
                Gizmos.DrawLine(prevPoint, newPoint);
                prevPoint = newPoint;
            }

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, 0.1f);
        }
    }
}