using Fusion;
using UnityEngine;
// using Fusion.Addons.Physics;

// [RequireComponent(typeof(NetworkRigidbody))]
[RequireComponent(typeof(Rigidbody))]
public class RigidbodyPlayerMovement : NetworkBehaviour
{
    [Header("Movement")]
    public float moveForce = 40f;
    public float strafeForce = 25f;
    public float maxSpeed = 8f;
    public float rotationSpeed = 10f;

    private Rigidbody rb;
    private Camera cam;
    private Vector3 camForward;
    private Vector3 camRight;
    private float h, v;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;
        rb.linearDamping = 4f;

        if (HasInputAuthority)
            cam = Camera.main;
    }

    void Update()
    {
        if (!HasInputAuthority) return;

        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        camForward = cam.transform.forward;
        camRight = cam.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 rotDir = camForward * Mathf.Max(v, 0f) + camRight * h;
        if (rotDir.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(rotDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!HasInputAuthority) return;

        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (Mathf.Abs(v) > 0.01f && flatVel.magnitude < maxSpeed)
            rb.AddForce(camForward * v * moveForce, ForceMode.Force);

        if (Mathf.Abs(h) > 0.01f && flatVel.magnitude < maxSpeed)
            rb.AddForce(camRight * h * strafeForce, ForceMode.Force);

        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 clamped = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(clamped.x, rb.linearVelocity.y, clamped.z);
        }
    }
}