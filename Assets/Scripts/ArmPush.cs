using Fusion;
using UnityEngine;

public class ArmPush : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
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
        var no = GetComponent<NetworkObject>();
        if (no != null && !no.HasInputAuthority) return;

        leftCooldown  -= Time.deltaTime;
        rightCooldown -= Time.deltaTime;

        AnimateArm(KeyCode.Q, leftArm,  leftRestPos,  ref leftCooldown);
        AnimateArm(KeyCode.E, rightArm, rightRestPos, ref rightCooldown);
    }

    void AnimateArm(KeyCode key, Transform arm, Vector3 restPos, ref float cooldown)
    {
        if (Input.GetKey(key))
        {
            arm.localPosition = Vector3.Lerp(arm.localPosition,
                restPos + Vector3.forward * 0.4f, Time.deltaTime * 15f);
        }
        else
        {
            arm.localPosition = Vector3.Lerp(arm.localPosition,
                restPos, Time.deltaTime * 10f);
        }
    }
}