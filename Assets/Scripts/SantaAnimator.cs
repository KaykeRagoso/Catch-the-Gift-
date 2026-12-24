using UnityEngine;

/// <summary>
/// Switches between idle and walk animations based on horizontal movement.
/// </summary>
[RequireComponent(typeof(Animator))]
public class SantaAnimator : MonoBehaviour
{
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    private Animator animator;
    private float lastX;
    private float walkTimer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        lastX = transform.position.x;
    }

    private void LateUpdate()
    {
        float x = transform.position.x;

        // Physics doesn't move the player on every frame, so a short
        // grace period keeps the walk animation from flickering.
        if (Mathf.Abs(x - lastX) > 0.001f) walkTimer = 0.1f;
        else walkTimer -= Time.deltaTime;

        lastX = x;
        animator.SetBool(IsWalking, walkTimer > 0f);
    }
}