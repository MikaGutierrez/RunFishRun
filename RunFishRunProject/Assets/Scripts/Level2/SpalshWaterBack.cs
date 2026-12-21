
using System.Collections;
using UnityEngine;

public class SpalshWaterBack : MonoBehaviour
{
    public Transform landingPoint;
    public float jumpHeight = 3f;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        Rigidbody2D rb = other.attachedRigidbody;

        if (rb == null || landingPoint == null) return;

        CharacterMovement movement = rb.GetComponent<CharacterMovement>();

        if (movement == null) return;

        movement.YeldWork = true;
        movement.isJumping = false;

        StartCoroutine(Launch(rb, movement));
    }

    private IEnumerator Launch(Rigidbody2D rb, CharacterMovement movement)
    {
        Vector2 start = rb.position;
        Vector2 target = landingPoint.position;

        float gravity = Mathf.Abs(
            Physics2D.gravity.y * rb.gravityScale
        );

        if (gravity <= 0f || jumpHeight <= 0f)
        {
            movement.YeldWork = false;
            yield break;
        }

        float peakY = start.y + jumpHeight;

        if (target.y >= peakY)
        {
            Debug.LogError("LandingPoint должен быть ниже вершины прыжка!");
            movement.YeldWork = false;
            yield break;
        }

        float timeUp = Mathf.Sqrt(2f * jumpHeight / gravity);

        float timeDown = Mathf.Sqrt(
            2f * (peakY - target.y) / gravity
        );

        float totalTime = timeUp + timeDown;

        float oldDrag = rb.drag;

        rb.drag = 0f;

        float velocityX = (target.x - start.x) / totalTime;
        float velocityY = Mathf.Sqrt(2f * gravity * jumpHeight);

        rb.velocity = new Vector2(velocityX, velocityY);

        yield return new WaitForSeconds(totalTime);

        rb.drag = oldDrag;
    }
}
