using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerData PD;
    public float AirMultiplier;
    public float groundDrag;
    public float PlayerHeight;
    public float JumpCooldownTime;
    public float MovementSpeed;
    public float CrawlYScale;
    float PlayerScaleY;
    bool CanJump = true;
    bool Crawl;
    public LayerMask LayerMaskGround;

    public float MaxSlopeAngle;
    private RaycastHit SlopeHit;
    private bool ExitingSlope;

    public Transform orientation;

    float hInput, vInput;
    Vector3 moveDir;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        PlayerScaleY = transform.localScale.y;
    }
    private void Update()
    {
        PD.HasFloor = Physics.Raycast(transform.position, Vector3.down, PlayerHeight * 0.5f + 0.2f, LayerMaskGround);

        Inputs();
        UpdateSpeed();

        if (PD.HasFloor)
        { rb.drag = groundDrag; }
        else
        { rb.drag = 0; }

        if (Crawl != PD.Crawl)
        {
            Crawl = PD.Crawl;
            if (Crawl)
            {
                transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * CrawlYScale, transform.localScale.z);
                if(PD.HasFloor){rb.AddForce(Vector3.down * 5, ForceMode.Impulse); }
            }
            else
            {
                transform.localScale = new Vector3(transform.localScale.x, PlayerScaleY, transform.localScale.z);
            }
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void UpdateSpeed()
    {
        float result = PD.WalkSpeed;
        if (PD.Keyboard[KeyCode.LeftShift])
        {
            result = PD.RunSpeed;
        }
        else if (PD.Keyboard[KeyCode.LeftControl])
        {
            result = PD.CrawlSpeed;
        }

        if (PD.Crawl)
        {
            result = PD.CrawlSpeed;
        }

        MovementSpeed = result;
    }
    private void Inputs()
    {
        hInput = Input.GetAxisRaw("Horizontal");
        vInput = Input.GetAxisRaw("Vertical");

        if (PD.Keyboard[KeyCode.Space] && CanJump && !PD.Crawl)
        {
            ExitingSlope = true;
            Jump();
            CanJump = false;
            Invoke(nameof(JumpCooldown), JumpCooldownTime);
        }
    }

    private void JumpCooldown()
    {
        CanJump = true;
        ExitingSlope = false;
    }

    private void MovePlayer()
    {
        moveDir = orientation.forward * vInput + orientation.right * hInput;

        if (FloorIsSlope() && !ExitingSlope)
        {
            rb.AddForce(GetSlopeMovingDirection() * MovementSpeed * 10, ForceMode.Force);

            if (rb.velocity.y > 0)
            {
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
            }
        }
        if (PD.HasFloor)
        {
            rb.AddForce(moveDir.normalized * MovementSpeed * 10f, ForceMode.Force);
        }
        else
        {
            rb.AddForce(moveDir.normalized * MovementSpeed * 10f * AirMultiplier, ForceMode.Force);
        }
    }

    private void Jump()
    {
        if (PD.HasFloor && CanJump)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(transform.up * PD.JumpPower, ForceMode.Impulse);
        }
    }

    private bool FloorIsSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out SlopeHit, PlayerHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, SlopeHit.normal);
            return angle < MaxSlopeAngle && angle != 0;
        }
        return false;
    }

    private Vector3 GetSlopeMovingDirection()
    {
        return Vector3.ProjectOnPlane(moveDir, SlopeHit.normal).normalized;
    }
}
