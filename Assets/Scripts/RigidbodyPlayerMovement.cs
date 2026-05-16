using Fusion;
using Unity.Cinemachine;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    public Vector2 moveInput;
    public NetworkBool pushLeft;
    public NetworkBool pushRight;
    public Vector3 camForward;
    public Vector3 camRight;
}

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyPlayerMovement : NetworkBehaviour
{
    [Header("Movement")]
    public float moveForce = 40f;
    public float strafeForce = 25f;
    public float maxSpeed = 8f;
    public float rotationSpeed = 10f;

    [Header("Arm Push")]
    public Transform leftArm;
    public Transform rightArm;
    public float pushForce = 15f;
    public float pushCooldown = 0.5f;

    private float leftCooldown;
    private float rightCooldown;

    [Networked] private Vector3 NetworkedPos { get; set; }
    [Networked] private Quaternion NetworkedRot { get; set; }

    private Rigidbody rb;
    private Camera cam;
    private Vector3 camForward;
    private Vector3 camRight;
public override void Render()
{
    if (!HasStateAuthority)
    {
        transform.position = NetworkedPos;
        transform.rotation = NetworkedRot;
    }
}
public override void Spawned()
{
    Debug.Log($"Spawned: HasInputAuthority={HasInputAuthority} HasStateAuthority={HasStateAuthority} IsSharedModeMasterClient={Runner.IsSharedModeMasterClient}");

    rb = GetComponent<Rigidbody>();
    rb.constraints = RigidbodyConstraints.FreezeRotationX |
                     RigidbodyConstraints.FreezeRotationY |
                     RigidbodyConstraints.FreezeRotationZ;
    rb.linearDamping = 4f;

    if (HasInputAuthority)
    {
        rb.isKinematic = false;
        cam = Camera.main;
        var vcam = FindAnyObjectByType<CinemachineCamera>();
        if (vcam != null)
        {
            vcam.Follow = transform;
            vcam.LookAt = transform;
        }
    }
    else if (HasStateAuthority)
    {
        rb.isKinematic = false;
    }
    else
    {
        rb.isKinematic = true;
    }

    NetworkedPos = transform.position;
    NetworkedRot = transform.rotation;
}

    void TryPush(Transform arm, ref float cooldown)
    {
        if (cooldown > 0f || arm == null) return;

        // if (cooldown > 0f) return;

        Vector3[] dirs = {
            -transform.up,
            transform.forward,
            transform.right,
            -transform.right
        };

        foreach (Vector3 dir in dirs)
        {
            if (Physics.Raycast(arm.position, dir, out RaycastHit hit, 1.8f))
            {
                if (hit.collider.gameObject == gameObject) continue;
                rb.AddForce(hit.normal * pushForce, ForceMode.Impulse);
                cooldown = pushCooldown;
                break;
            }
        }
    }

public override void FixedUpdateNetwork()
{
    if (HasStateAuthority)
    {
        leftCooldown  -= Runner.DeltaTime;
        rightCooldown -= Runner.DeltaTime;

        if (GetInput(out NetworkInputData data))
        {
            Vector3 forward = data.camForward;
            Vector3 right   = data.camRight;

            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            if (Mathf.Abs(data.moveInput.y) > 0.01f && flatVel.magnitude < maxSpeed)
                rb.AddForce(forward * data.moveInput.y * moveForce, ForceMode.Force);

            if (Mathf.Abs(data.moveInput.x) > 0.01f && flatVel.magnitude < maxSpeed)
                rb.AddForce(right * data.moveInput.x * strafeForce, ForceMode.Force);

            if (flatVel.magnitude > maxSpeed)
            {
                Vector3 clamped = flatVel.normalized * maxSpeed;
                rb.linearVelocity = new Vector3(clamped.x, rb.linearVelocity.y, clamped.z);
            }

            Vector3 rotDir = forward * Mathf.Max(data.moveInput.y, 0f) + right * data.moveInput.x;
            if (rotDir.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(rotDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Runner.DeltaTime);
            }

            if (data.pushLeft)  TryPush(leftArm,  ref leftCooldown);
            if (data.pushRight) TryPush(rightArm, ref rightCooldown);
        }

        NetworkedPos = transform.position;
        NetworkedRot = transform.rotation;
    }
    // else
    // {
    //     // Debug.Log($"RemotePos: {NetworkedPos}");
    //     Debug.Log($"ELSE BRANCH — NetworkedPos:{NetworkedPos}");

    //     // if (NetworkedRot != Quaternion.identity || NetworkedPos != Vector3.zero)
    //     // {
    //         transform.position = Vector3.Lerp(transform.position, NetworkedPos, Time.deltaTime * 30f);
    //         transform.rotation = Quaternion.Lerp(transform.rotation, NetworkedRot, Time.deltaTime * 30f);
    //     // }
    // }
}
}