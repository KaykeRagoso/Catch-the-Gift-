using UnityEngine;

[RequireComponent(typeof(Animator))]
public class NoelAnim : MonoBehaviour
{
    private Animator animator;
    private float ultimoX;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ultimoX = transform.position.x;
    }

    private void LateUpdate()
    {
        float x = transform.position.x;
        animator.SetBool("Andando", Mathf.Abs(x - ultimoX) > 0.001f);
        ultimoX = x;
    }
}