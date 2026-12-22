using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private float initialMoveSpeed = 12f;
    [SerializeField] private float maxMoveSpeed = 18f;
    [SerializeField] private float rampTime = 60f;
    [SerializeField] private float margin = 0.7f;

    private Rigidbody2D rb;
    private float input;
    private float limit;
    private float elapsed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Camera cam = Camera.main;
        limit = cam.orthographicSize * cam.aspect - margin;
    }

    private void Update()
    {
        input = 0f;
        Keyboard k = Keyboard.current;
        if (k == null) return;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) input -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) input += 1f;
    }

    private void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;
        float speed = Mathf.Lerp(initialMoveSpeed, maxMoveSpeed, elapsed / rampTime);

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x + input * speed * Time.fixedDeltaTime, -limit, limit);
        rb.MovePosition(pos);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
            gift.Catch();
    }
}