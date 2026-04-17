using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerMovement : MonoBehaviour, iSpeedable
{
    public float speed;
    public Rigidbody2D body;

    public Transform GroundCheck;
    public float groundCheckRadius;
    public LayerMask Ground;

    public ProjectileBehavior projectileBehavior;
    public Transform LaunchOffset;

    public float lowJumpMultiplier = 2f;
    private bool isGrounded;
    public float sprintMultiplier = 1.5f;
    private bool canDoubleJump = true;

    public Animator animator;

    private bool shouldFlip = true;

    public float ShootDelay = 0.5f;

    private bool canShoot = true;
    

    private bool canFallJump = false;
    public float previousPlayerPositionY;
    public float previousPlayerPositionX;
    public float previousPlayerPositionZ;

    public float maxSpeed = 15f;

    public float jumpForce = 10f;
    //public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, Ground);
        float xInput = Input.GetAxis("Horizontal");

        if(xInput < 0 && shouldFlip && !UserInput.instance.controls.Fire.Fire.IsPressed())
        {
            FlipObject();
            shouldFlip = false;
        }
        if(xInput > 0 && !shouldFlip && !UserInput.instance.controls.Fire.Fire.IsPressed())
        {
            FlipObject();
            shouldFlip = true;
        }

        if(Mathf.Abs(xInput) > 0)
        {
            body.velocity = new Vector2(xInput * speed, body.velocity.y);
            animator.SetFloat("Movement", Mathf.Abs(xInput));
        }

        if (!isGrounded && canFallJump)
        {
            canDoubleJump = true;
            canFallJump = false;
        }
        if(UserInput.instance.controls.Jump.Jump.WasPressedThisFrame() && isGrounded)
        {
            body.velocity = new Vector2(body.velocity.x, jumpForce);
            isGrounded = false;
            canDoubleJump = true;
            if(Mathf.Abs(xInput) == 0)
            {
                animator.SetBool("is_idle_jump", !isGrounded);
                Debug.Log("JUMP SUCCESS");
            }
            if(Mathf.Abs(xInput) > 0)
            {
                animator.SetBool("is_run_jump", !isGrounded);
            }
        }
        else if(UserInput.instance.controls.Jump.Jump.WasPressedThisFrame() && !isGrounded && canDoubleJump)
        {
            body.velocity = new Vector2(body.velocity.x, jumpForce);
            canDoubleJump = false;
        }
        if(isGrounded)
        {
            canFallJump = true;
            previousPlayerPositionY = transform.position.y;
            previousPlayerPositionX = transform.position.x;
            previousPlayerPositionZ = transform.position.z;
        }
        if(speed >= 12 && Mathf.Abs(xInput) > 0)
        {
            animator.SetFloat("Sprint", 1);
        }
        else if(speed < 12)
        {
            animator.SetFloat("Sprint", 0);
        }
        if(speed >= maxSpeed)
        {
            speed = maxSpeed;
        }
        animator.SetBool("is_idle_jump", !isGrounded);
        animator.SetBool("is_run_jump", !isGrounded);

    }

    void FixedUpdate()
    {
        body.velocity *= 0.9f;
    }

    public void FlipObject()
    {
        transform.Rotate(0f, 180f, 0f);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public float GetSpeed()
    {
        return speed;
    }

    /*void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = Physics2D.Raycast (transform.position, new Vector2 (0, -1), LayerMask.GetMask ("Ground"));
            isJumping = false;
        }
    }*/
}
