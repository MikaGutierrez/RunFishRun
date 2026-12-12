using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PolygonCollider2D))]
public class InflatablePillar2D : MonoBehaviour
{
    [Header("Spring Physics")]
    [SerializeField] private float springStrength = 18f;
    [SerializeField] private float damping = 4f;

    [Header("Impact")]
    [SerializeField] private float impactMultiplier = 0.8f;
    [SerializeField] private float maxBendAngle = 65f;

    [Header("Mesh")]
    [SerializeField, Min(2)] private int verticalSegments = 48;
    [SerializeField, Min(1)] private int horizontalSegments = 4;
    [SerializeField, Min(4)] private int colliderSegments = 32;

    private SpriteRenderer spriteRenderer;
    private PolygonCollider2D polygonCollider;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Mesh mesh;
    private Material runtimeMaterial;

    private Vector3[] vertices;
    private Vector2[] uv;
    private Vector2[] colliderPoints;

    // Текущий угол изгиба и его скорость.
    // Угол измеряется в радианах.
    private float bendAngle;
    private float bendVelocity;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private float centerX;
    private float width;
    private float length;

    private float MaxAngleRadians =>
        maxBendAngle * Mathf.Deg2Rad;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        polygonCollider = GetComponent<PolygonCollider2D>();

        InitializeMesh();
        InitializeCollider();

        // Исходный спрайт больше не нужен.
        spriteRenderer.enabled = false;
    }

    private void FixedUpdate()
    {
        SimulateSpring();
        UpdateCollider();
    }

    private void LateUpdate()
    {
        UpdateMesh();
    }

    // --------------------------------
    // SPRING PHYSICS
    // --------------------------------

    private void SimulateSpring()
    {
        float acceleration =
            -bendAngle * springStrength
            - bendVelocity * damping;

        bendVelocity += acceleration * Time.fixedDeltaTime;
        bendAngle += bendVelocity * Time.fixedDeltaTime;

        float maxAngle = MaxAngleRadians;

        if (bendAngle > maxAngle)
        {
            bendAngle = maxAngle;
            bendVelocity = Mathf.Min(bendVelocity, 0f);
        }
        else if (bendAngle < -maxAngle)
        {
            bendAngle = -maxAngle;
            bendVelocity = Mathf.Max(bendVelocity, 0f);
        }
    }

    // --------------------------------
    // ARC GEOMETRY
    // --------------------------------

    private Vector2 GetDeformedPoint(float x, float y)
    {
        // Расстояние от неподвижного основания.
        float s = Mathf.Clamp(y - minY, 0f, length);

        // Доля длины трубки.
        float t = s / length;

        // Угол касательной в данной точке дуги.
        float theta = bendAngle * t;

        float centerOffsetX;
        float centerOffsetY;

        if (Mathf.Abs(bendAngle) < 0.0001f)
        {
            // Почти прямая трубка.
            centerOffsetX = 0f;
            centerOffsetY = s;
        }
        else
        {
            // Точная окружная дуга.
            float radius = length / bendAngle;

            centerOffsetX =
                radius * (1f - Mathf.Cos(theta));

            centerOffsetY =
                radius * Mathf.Sin(theta);
        }

        // Центр поперечного сечения.
        Vector2 center = new Vector2(
            centerX + centerOffsetX,
            minY + centerOffsetY
        );

        // Нормаль к центральной линии.
        Vector2 normal = new Vector2(
            Mathf.Cos(theta),
            -Mathf.Sin(theta)
        );

        // Исходное расстояние от центральной линии.
        float lateralOffset = x - centerX;

        // Переносим сечение перпендикулярно дуге.
        return center + normal * lateralOffset;
    }

    // --------------------------------
    // MESH INITIALIZATION
    // --------------------------------

    private void InitializeMesh()
    {
        Sprite sprite = spriteRenderer.sprite;

        Bounds bounds = sprite.bounds;

        minX = bounds.min.x;
        maxX = bounds.max.x;
        minY = bounds.min.y;
        maxY = bounds.max.y;

        centerX = (minX + maxX) * 0.5f;

        width = maxX - minX;
        length = maxY - minY;

        meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
            meshFilter = gameObject.AddComponent<MeshFilter>();

        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer == null)
            meshRenderer = gameObject.AddComponent<MeshRenderer>();

        int columns = horizontalSegments + 1;
        int rows = verticalSegments + 1;

        vertices = new Vector3[columns * rows];
        uv = new Vector2[vertices.Length];

        int[] triangles =
            new int[horizontalSegments * verticalSegments * 6];

        Rect textureRect = sprite.textureRect;

        float textureWidth = sprite.texture.width;
        float textureHeight = sprite.texture.height;

        // Создаём сетку.
        for (int y = 0; y < rows; y++)
        {
            float t = (float)y / verticalSegments;

            for (int x = 0; x < columns; x++)
            {
                float u = (float)x / horizontalSegments;

                int index = y * columns + x;

                vertices[index] = new Vector3(
                    Mathf.Lerp(minX, maxX, u),
                    Mathf.Lerp(minY, maxY, t),
                    0f
                );

                uv[index] = new Vector2(
                    (textureRect.x + u * textureRect.width)
                        / textureWidth,

                    (textureRect.y + t * textureRect.height)
                        / textureHeight
                );
            }
        }

        // Создаём треугольники.
        int triangleIndex = 0;

        for (int y = 0; y < verticalSegments; y++)
        {
            for (int x = 0; x < horizontalSegments; x++)
            {
                int i = y * columns + x;

                triangles[triangleIndex++] = i;
                triangles[triangleIndex++] = i + 1;
                triangles[triangleIndex++] = i + columns;

                triangles[triangleIndex++] = i + 1;
                triangles[triangleIndex++] = i + columns + 1;
                triangles[triangleIndex++] = i + columns;
            }
        }

        mesh = new Mesh();
        mesh.name = "InflatablePillarMesh";
        mesh.MarkDynamic();

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        mesh.RecalculateBounds();

        meshFilter.sharedMesh = mesh;

        // Материал спрайта.
        Shader shader = Shader.Find("Sprites/Default");

        runtimeMaterial = new Material(shader);
        runtimeMaterial.mainTexture = sprite.texture;
        runtimeMaterial.color = spriteRenderer.color;

        meshRenderer.sharedMaterial = runtimeMaterial;

        meshRenderer.sortingLayerID =
            spriteRenderer.sortingLayerID;

        meshRenderer.sortingOrder =
            spriteRenderer.sortingOrder;
    }

    // --------------------------------
    // MESH UPDATE
    // --------------------------------

    private void UpdateMesh()
    {
        int columns = horizontalSegments + 1;
        int rows = verticalSegments + 1;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                int index = y * columns + x;

                Vector2 originalPoint = new Vector2(
                    Mathf.Lerp(minX, maxX,
                        (float)x / horizontalSegments),

                    Mathf.Lerp(minY, maxY,
                        (float)y / verticalSegments)
                );

                Vector2 deformed =
                    GetDeformedPoint(
                        originalPoint.x,
                        originalPoint.y
                    );

                vertices[index] = new Vector3(
                    deformed.x,
                    deformed.y,
                    0f
                );
            }
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }

    // --------------------------------
    // COLLIDER
    // --------------------------------

    private void InitializeCollider()
    {
        colliderPoints =
            new Vector2[(colliderSegments + 1) * 2];

        UpdateCollider();
    }

    private void UpdateCollider()
    {
        int count = colliderSegments + 1;

        // Левая сторона.
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / colliderSegments;

            float y = Mathf.Lerp(minY, maxY, t);

            colliderPoints[i] =
                GetDeformedPoint(minX, y);
        }

        // Правая сторона.
        for (int i = 0; i < count; i++)
        {
            float t = 1f - (float)i / colliderSegments;

            float y = Mathf.Lerp(minY, maxY, t);

            colliderPoints[count + i] =
                GetDeformedPoint(maxX, y);
        }

        polygonCollider.SetPath(0, colliderPoints);
    }

    // --------------------------------
    // IMPACT
    // --------------------------------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 impactPoint = transform.InverseTransformPoint(
            collision.GetContact(0).point
        );

        float heightFactor = Mathf.Clamp01(
            (impactPoint.y - minY) / length
        );

        float impactDirection =
            transform.InverseTransformDirection(
                collision.relativeVelocity
            ).x;

        // Чем выше точка столкновения,
        // тем сильнее воздействие.
        float impulse =
            impactDirection *
            impactMultiplier *
            heightFactor;

        // Добавляем импульс к текущей скорости,
        // не сбрасывая существующее движение.
        bendVelocity += impulse;
    }

    // --------------------------------
    // CLEANUP
    // --------------------------------

    private void OnDestroy()
    {
        if (mesh != null)
            Destroy(mesh);

        if (runtimeMaterial != null)
            Destroy(runtimeMaterial);
    }
}