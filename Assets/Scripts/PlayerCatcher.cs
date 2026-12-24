using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player movement and catches falling objects.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private float initialMoveSpeed = 12f;
    [SerializeField] private float maxMoveSpeed = 18f;
    [SerializeField] private float rampTime = 60f;
    [SerializeField] private float margin = 0.7f;

    private Rigidbody2D body;
    private float input;
    private float horizontalLimit;
    private float elapsed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        Camera cam = Camera.main;
        horizontalLimit = cam.orthographicSize * cam.aspect - margin;
    }

    // Input is read every frame so no key press is missed.
    private void Update()
    {
        input = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
    }

    // Movement runs on the physics step and speeds up along with the game.
    private void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;
        float speed = Mathf.Lerp(initialMoveSpeed, maxMoveSpeed, elapsed / rampTime);

        Vector2 position = body.position;
        position.x = Mathf.Clamp(
            position.x + input * speed * Time.fixedDeltaTime,
            -horizontalLimit,
            horizontalLimit);
        body.MovePosition(position);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
            gift.Catch();
    }
}