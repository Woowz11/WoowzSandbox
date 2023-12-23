using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Animator anim;
    public bool HasAnimator;
    private PlayerData PD;
    public float MovingSpeed;
    public float MovingAcceleration = 0.1f;

    private int xVelHash, yVelHash;
    private Vector2 CurrentVelocity;

    public float xRot;


    private void Start()
    {
        PD = GetComponent<PlayerData>();
        HasAnimator = TryGetComponent<Animator>(out anim);
        rb = GetComponent<Rigidbody>();

        xVelHash = Animator.StringToHash("X_Velocity");
        yVelHash = Animator.StringToHash("Y_Velocity");
    }

    public void FixedUpdate()
    {
        Moving();
    }

    public void Update()
    {
        Inputs();
    }

    public float GetSpeed()
    {
        float result = 0;
        if (PD.Moving)
        {
            result = PD.SpeedWalk;
        }
        if (PD.Running)
        {
            result = PD.SpeedRun;
        }

        MovingSpeed = Mathf.Clamp(MovingSpeed + MovingAcceleration, 0, result);
        return MovingSpeed;
    }

    private void Inputs()
    {
        PD.Running = (PD.PK.Inputs[KeyCode.LeftShift] && PD.Moving);
    }
    private void Moving()
    {
        if (!HasAnimator) { return; }
        float xInput = Input.GetAxisRaw("Horizontal");
        float yInput = Input.GetAxisRaw("Vertical");
        PD.Moving = (xInput != 0 || yInput != 0);
        float Speed = GetSpeed();

        CurrentVelocity.x = Mathf.Lerp(CurrentVelocity.x, Speed * xInput, PD.AnimationBlend * Time.fixedDeltaTime);
        CurrentVelocity.y = Mathf.Lerp(CurrentVelocity.y, Speed * yInput, PD.AnimationBlend * Time.fixedDeltaTime);

        float xVelDiff = CurrentVelocity.x - rb.velocity.x; float zVelDiff = CurrentVelocity.y - rb.velocity.z;

        rb.AddForce(transform.TransformVector(new Vector3(xVelDiff, 0, zVelDiff)), ForceMode.VelocityChange);

        anim.SetFloat(xVelHash, CurrentVelocity.x);
        anim.SetFloat(yVelHash, CurrentVelocity.y);
    }
}
