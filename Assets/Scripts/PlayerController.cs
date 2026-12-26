
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4f;

    private Animator animator;
    private Vector2 movement;
    private string lastDirection = "Front";
    private string currentAnimation = "";

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        if (movement.x > 0)
            lastDirection = "Right";
        else if (movement.x < 0)
            lastDirection = "Left";
        else if (movement.y > 0)
            lastDirection = "Back";
        else if (movement.y < 0)
            lastDirection = "Front";

        string animationName = movement.sqrMagnitude > 0
            ? "Walk_" + lastDirection
            : "Idle_" + lastDirection;

        if (currentAnimation != animationName)
        {
            currentAnimation = animationName;
            animator.Play(animationName);
        }
    }

    void LateUpdate()
    {
        transform.position += (Vector3)(movement * moveSpeed * Time.deltaTime);
    }
}
