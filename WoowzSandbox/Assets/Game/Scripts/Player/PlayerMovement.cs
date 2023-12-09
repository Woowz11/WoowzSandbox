using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float WalkSpeed;
    public float JumpPower;
    public float AirMultiplier;
    public float groundDrag;
    public float PlayerHeight;
    public float JumpCooldownTime;
    bool CanJump = true;
    public LayerMask LayerMaskGround;
    bool HasFloor;


    public Transform orientation;

    float hInput, vInput;
    Vector3 moveDir;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }
    private void Update()
    {
        HasFloor = Physics.Raycast(transform.position, Vector3.down, PlayerHeight * 0.5f + 0.2f, LayerMaskGround);

        Inputs();
        SpeedControl();

        if (HasFloor)
        { rb.drag = groundDrag; }
        else
        { rb.drag = 0; }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void Inputs()
    {
        hInput = Input.GetAxisRaw("Horizontal");
        vInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(KeyCode.Space) && CanJump)
        {
            Jump();
            CanJump = false;
            Invoke(nameof(JumpCooldown),JumpCooldownTime);
        }
    }

    private void JumpCooldown()
    {
        CanJump = true;
    }

    private void MovePlayer()
    {
        moveDir = orientation.forward * vInput + orientation.right * hInput;

        if (HasFloor)
        {
            rb.AddForce(moveDir.normalized * WalkSpeed * 10f, ForceMode.Force);
        }
        else
        {
            rb.AddForce(moveDir.normalized * WalkSpeed * 10f * AirMultiplier, ForceMode.Force);
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        if (flatVel.magnitude > WalkSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * WalkSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z); //по идее игрок не сможет быстро перемещаться на платформах там или транспорте, будет втыкаться в литит своей скорости, нужно будет изменить!
        }
    }

    private void Jump()
    {
        if (HasFloor && CanJump)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(transform.up * JumpPower, ForceMode.Impulse);
        }
    }
}
