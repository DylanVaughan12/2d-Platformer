using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    public bool CanAttack = true;
    public bool CanMove = true;
    public float moveSpeed = 3f;
    public float detectionRange = 5f;

    public float enemyDamage = 1f;

    [Header("Jump Settings")]
    public float jumpForce = 7f;
    public float minJumpDelay = 1f;
    public float maxJumpDelay = 3f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    private bool shouldFlip = false;

    private Transform player;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool canJump = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // allow gravity, but no spinning

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure the player object has the 'Player' tag.");
        }
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        Physics2D.IgnoreLayerCollision(gameObject.layer, enemyLayer, true);
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // Ground check
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        float distance = Vector2.Distance(rb.position, player.position);

        if (distance <= detectionRange && CanMove)
        {
            // Move only horizontally
            float directionX = Mathf.Sign(player.position.x - rb.position.x);
            rb.velocity = new Vector2(directionX * moveSpeed, rb.velocity.y);

            Flip(directionX);

            // Random jump
            if (isGrounded && canJump)
            {
                StartCoroutine(RandomJump());
            }
        }
        else
        {
            // Stop horizontal movement when player leaves range
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    IEnumerator RandomJump()
    {
        canJump = false;

        float delay = Random.Range(minJumpDelay, maxJumpDelay);
        yield return new WaitForSeconds(delay);

        if (isGrounded && CanMove)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        canJump = true;
    }

    void Flip(float directionX)
    {
        if(directionX < 0 && shouldFlip)
        {
            transform.Rotate(0f, 180f, 0f);
            shouldFlip = false;
        }
        else if(directionX > 0 && !shouldFlip)
        {
            transform.Rotate(0f, 180f, 0f);
            shouldFlip = true;
        }
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && CanAttack)
        {
            Debug.Log("Enemy hit the player!");
            iDamageable iDamageable = collision.gameObject.GetComponent<iDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(enemyDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}