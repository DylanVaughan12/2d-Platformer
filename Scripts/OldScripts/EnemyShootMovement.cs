using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyShootMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float detectionRange = 5f;

    public float shootCooldown = 1f;
    public float projectileSpawnDistance = 0.8f;

    [Header("Jump Settings")]
    public float jumpForce = 7f;
    public float minJumpDelay = 1f;
    public float maxJumpDelay = 3f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool shouldFlip = false;

    private Transform player;
    private Rigidbody2D rb;

    private bool canShoot = true;
    private bool canJump = true;
    private bool isGrounded;

    public EnemyProjectileBehavior projectileBehavior;
    public Transform LaunchOffset;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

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

        if (distance <= detectionRange)
        {
            // Horizontal movement only
            float directionX = Mathf.Sign(player.position.x - rb.position.x);
            rb.velocity = new Vector2(directionX * moveSpeed, rb.velocity.y);

            // Flip sprite
            Flip(directionX);

            // Random jump
            if (isGrounded && canJump)
            {
                StartCoroutine(RandomJump());
            }

            if (canShoot)
            {
                StartCoroutine(ShootAtPlayer());
            }
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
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

    IEnumerator RandomJump()
    {
        canJump = false;

        float delay = Random.Range(minJumpDelay, maxJumpDelay);
        yield return new WaitForSeconds(delay);

        if (isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        canJump = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy hit the player!");
            iDamageable iDamageable = collision.gameObject.GetComponent<iDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(1f);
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

    private IEnumerator ShootAtPlayer()
    {
        canShoot = false;
        Instantiate(
            projectileBehavior,
            LaunchOffset.position + LaunchOffset.right * projectileSpawnDistance,
            LaunchOffset.rotation
        );
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;
    }
}