using UnityEngine;

/// <summary>
/// A falling object: either a gift to catch or a bad item (coal) to avoid.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Gift : MonoBehaviour
{
    [SerializeField] private int points = 1;
    [SerializeField] private bool isBad;

    private float bottomLimit;
    private bool isResolved; // prevents counting the same object twice

    private void Awake()
    {
        Camera cam = Camera.main;
        bottomLimit = cam.transform.position.y - cam.orthographicSize - 1f;
    }

    public void Launch(float fallSpeed)
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
    }

    private void Update()
    {
        if (isResolved || transform.position.y > bottomLimit) return;

        // Only a missed gift costs a life; dodged coal is fine.
        if (!isBad) GameManager.Instance.LoseLife();
        Resolve();
    }

    public void Catch()
    {
        if (isResolved) return;

        if (isBad) GameManager.Instance.LoseLife();
        else GameManager.Instance.AddScore(points);
        Resolve();
    }

    private void Resolve()
    {
        isResolved = true;
        Destroy(gameObject);
    }
}