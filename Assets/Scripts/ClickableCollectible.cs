using UnityEngine;

public class ClickableCollectible : MonoBehaviour
{
    [SerializeField] private int pointValue = 1;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private Camera cam;

    private SpriteRenderer sr;
    private Color originalColor;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    void OnMouseEnter()
    {
        sr.color = Color.yellow;
    }

    void OnMouseExit()
    {
        sr.color = originalColor;
    }

    void OnMouseDown()
    {
        GameManager.Instance.AddScore(pointValue);
        transform.position = GetRandomPosition();
    }

    Vector2 GetRandomPosition()
    {
        float x = Random.Range(-spawnRadius, spawnRadius);
        float y = Random.Range(1f, spawnRadius);
        return new Vector2(x, y);
    }
}
