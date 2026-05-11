using UnityEngine;

public class ArmPush : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
    public Rigidbody rb;
    public float pushForce = 7f;
    public float pushCooldown = 0.5f;

    private Vector3 leftRestPos;
    private Vector3 rightRestPos;
    private float leftCooldown;
    private float rightCooldown;

    void Start()
    {
        leftRestPos = leftArm.localPosition;
        rightRestPos = rightArm.localPosition;
    }

    void Update()
    {
        leftCooldown -= Time.deltaTime;
        rightCooldown -= Time.deltaTime;

        HandleArm(KeyCode.Q, leftArm, leftRestPos, ref leftCooldown);
        HandleArm(KeyCode.E, rightArm, rightRestPos, ref rightCooldown);
    }

    void HandleArm(KeyCode key, Transform arm, Vector3 restPos, ref float cooldown)
    {
        if (Input.GetKeyDown(key)) // GetKeyDown = one push per press, no sticking
        {
            arm.localPosition = Vector3.Lerp(arm.localPosition,
                restPos + Vector3.forward * 0.4f, Time.deltaTime * 15f);

            if (cooldown <= 0f)
            {
                Vector3[] directions = {
                    -transform.up,
                    transform.forward,
                    transform.right,
                    -transform.right
                };

                foreach (Vector3 dir in directions)
                {
                    if (Physics.Raycast(arm.position, dir, out RaycastHit hit, 1.8f))
                    {
                        if (hit.collider.gameObject == this.gameObject) continue;
                        rb.AddForce(hit.normal * pushForce, ForceMode.Impulse);
                        cooldown = pushCooldown;
                        break;
                    }
                }
            }
        }
        else if (!Input.GetKey(key))
        {
            arm.localPosition = Vector3.Lerp(arm.localPosition,
                restPos, Time.deltaTime * 10f);
        }
    }
}