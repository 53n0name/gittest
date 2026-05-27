using UnityEngine;

public class SquareMoverController : MonoBehaviour
{
    [Header("Целевой объект")]
    [SerializeField] private Transform targetTransform;   // Объект, который будем двигать
    [SerializeField] private Rigidbody2D targetRb;       // Rigidbody2D целевого объекта (опционально)

    [Header("Параметры квадрата")]
    [SerializeField] private float sideLength = 5f;      // Длина стороны квадрата
    [SerializeField] private float speed = 2f;           // Скорость движения
    [SerializeField] private bool clockwise = true;      // Направление: true - по часовой, false - против

    [Header("Настройки движения")]
    [SerializeField] private float stoppingDistance = 0.05f;  // Допуск для смены угла
    [SerializeField] private bool usePhysics = true;          // Использовать MovePosition (true) или прямое изменение позиции (false)

    private Vector2[] corners;       // Углы квадрата
    private int targetCornerIndex;   // Индекс текущего целевого угла
    private Vector2 targetPosition;  // Позиция текущего целевого угла

    private void Start()
    {
        // Проверяем, назначен ли целевой объект
        if (targetTransform == null)
        {
            Debug.LogError("SquareMoverController: targetTransform не назначен!", this);
            enabled = false;
            return;
        }

        // Если используем физику, но Rigidbody2D не назначен - попробуем получить его с целевого объекта
        if (usePhysics && targetRb == null)
        {
            targetRb = targetTransform.GetComponent<Rigidbody2D>();
            if (targetRb == null)
            {
                Debug.LogWarning("SquareMoverController: У целевого объекта нет Rigidbody2D, переключаемся на перемещение через Transform.", this);
                usePhysics = false;
            }
        }

        // Вычисляем половину длины стороны
        float half = sideLength * 0.5f;

        // Определяем углы квадрата с центром в (0,0)
        Vector2 bl = new Vector2(-half, -half);
        Vector2 br = new Vector2(half, -half);
        Vector2 tr = new Vector2(half, half);
        Vector2 tl = new Vector2(-half, half);

        // Формируем массив углов в порядке обхода
        if (clockwise)
        {
            corners = new Vector2[] { bl, br, tr, tl };
        }
        else
        {
            corners = new Vector2[] { bl, tl, tr, br };
        }

        // Начинаем движение к первому углу
        targetCornerIndex = 0;
        targetPosition = corners[targetCornerIndex];
    }

    private void FixedUpdate()
    {
        if (targetTransform == null) return;

        if (usePhysics && targetRb != null)
        {
            MoveWithPhysics();
        }
        else
        {
            MoveWithTransform();
        }
    }

    private void MoveWithPhysics()
    {
        Vector2 currentPos = targetRb.position;

        if (Vector2.Distance(currentPos, targetPosition) <= stoppingDistance)
        {
            targetCornerIndex = (targetCornerIndex + 1) % corners.Length;
            targetPosition = corners[targetCornerIndex];
        }

        Vector2 newPosition = Vector2.MoveTowards(currentPos, targetPosition, speed * Time.fixedDeltaTime);
        targetRb.MovePosition(newPosition);
    }

    private void MoveWithTransform()
    {
        Vector2 currentPos = targetTransform.position;

        if (Vector2.Distance(currentPos, targetPosition) <= stoppingDistance)
        {
            targetCornerIndex = (targetCornerIndex + 1) % corners.Length;
            targetPosition = corners[targetCornerIndex];
        }

        targetTransform.position = Vector2.MoveTowards(currentPos, targetPosition, speed * Time.deltaTime);
    }

    // Визуализация квадрата в редакторе
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            float half = sideLength * 0.5f;
            Vector3 bl = new Vector3(-half, -half, 0);
            Vector3 br = new Vector3(half, -half, 0);
            Vector3 tr = new Vector3(half, half, 0);
            Vector3 tl = new Vector3(-half, half, 0);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(bl, br);
            Gizmos.DrawLine(br, tr);
            Gizmos.DrawLine(tr, tl);
            Gizmos.DrawLine(tl, bl);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, 0.1f);
        }
    }
}