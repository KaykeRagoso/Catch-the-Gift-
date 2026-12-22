using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Gift : MonoBehaviour
{
    [SerializeField] private int points = 1;
    [SerializeField] private bool isBad;

    private float bottom;
    private bool done;

    private void Awake()
    {
        Camera cam = Camera.main;
        bottom = cam.transform.position.y - cam.orthographicSize - 1f;
    }

    public void Launch(float fallSpeed)
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
    }

    private void Update()
    {
        if (done || transform.position.y > bottom) return;
        done = true;
        if (!isBad) GameManager.Instance.LoseLife();
        Destroy(gameObject);
    }

    public void Catch()
    {
        if (done) return;
        done = true;
        if (isBad) GameManager.Instance.LoseLife();
        else GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}