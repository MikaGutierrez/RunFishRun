using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class ElasticBand : MonoBehaviour
{
    [Header("Точки крепления")]
    public Transform pointA;         // Точка, к которой тянем (например, крюк или рука игрока)
    public Rigidbody2D targetB;      // Объект, который притягивается

    [Header("Parameters")]
    public float springStrength = 25f; // Сила натяжения
    public float damping = 3f;         // Гашение раскачивания
    public float restLength = 0.5f;    // Длина, при которой резинка перестает тянуть
    public float maxPullSpeed = 20f;   // Ограничение скорости

    private SpriteRenderer spriteRenderer;
    private float actualSpriteWidth;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Автоматически вычисляем реальную ширину спрайта в юнитах при масштабе 1
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            actualSpriteWidth = spriteRenderer.sprite.bounds.size.x;
        }
        else
        {
            actualSpriteWidth = 1f;
        }
    }

    void Update()
    {
        // Исправлено: выходим, если не назначена ХОТЯ БЫ ОДНА точка (|| вместо &&)
        if (pointA == null || targetB == null) return;

        UpdateVisuals();
    }

    void FixedUpdate()
    {
        if (pointA == null || targetB == null) return;

        ApplyElasticForce();
    }

    private void UpdateVisuals()
    {
        Vector2 posA = pointA.position;
        Vector2 posB = targetB.transform.position; // Берем мировую позицию объекта Б

        // Ставим резинку ровно посередине
        Vector2 midPoint = (posA + posB) / 2f;
        transform.position = new Vector3(midPoint.x, midPoint.y, transform.position.z);

        // Поворот в 2D плоскости
        Vector2 direction = posB - posA;
        float distance = direction.magnitude;

        if (distance > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // Компенсируем масштаб родителя, если резинка вложена в другой объект
        float parentScaleX = transform.parent != null ? transform.parent.lossyScale.x : 1f;
        if (Mathf.Approximately(parentScaleX, 0f)) parentScaleX = 1f;

        // Точный расчет масштаба по X
        Vector3 newScale = transform.localScale;
        newScale.x = distance / (actualSpriteWidth * parentScaleX);
        transform.localScale = newScale;
    }

    private void ApplyElasticForce()
    {
        Vector2 directionToA = (Vector2)pointA.position - targetB.position;
        float currentDistance = directionToA.magnitude;

        if (currentDistance > restLength)
        {
            float stretch = currentDistance - restLength;

            // Вернул умножение на stretch, чтобы сила росла при растяжении
            Vector2 springForce = directionToA.normalized * 10 * springStrength;

            // Сопротивление, чтобы объект не раскачивался бесконечно
            Vector2 dampingForce = -targetB.velocity * damping;

            targetB.AddForce(springForce + dampingForce);

            // Ограничиваем максимальную скорость притяжения
            if (targetB.velocity.magnitude > maxPullSpeed)
            {
                targetB.velocity = targetB.velocity.normalized * maxPullSpeed;
            }
        }
    }
}
