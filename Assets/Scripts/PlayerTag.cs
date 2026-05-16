using Fusion;
using UnityEngine;

public class PlayerTag : NetworkBehaviour
{
    public Material normalMaterial;
    public Material itMaterial;

    [Networked] public NetworkBool IsIt { get; set; }
    [Networked] public TickTimer TagCooldown { get; set; }

    private Renderer rend;

    public override void Spawned()
    {
        rend = GetComponent<Renderer>();
        UpdateColor();
    }

    public override void Render()
    {
        UpdateColor();
    }

    void UpdateColor()
    {
        if (rend == null) rend = GetComponent<Renderer>();
        rend.material = IsIt ? itMaterial : normalMaterial;
    }

    void OnCollisionEnter(Collision col)
    {
        if (!IsIt || !HasInputAuthority) return;
        if (!TagCooldown.ExpiredOrNotRunning(Runner)) return;

        PlayerTag other = col.gameObject.GetComponent<PlayerTag>();
        if (other == null || other.IsIt) return;

        // We own ourselves → write directly
        TagCooldown = TickTimer.CreateFromSeconds(Runner, 2f);
        IsIt = false;

        RPC_TagTarget(other.Object);
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.All)]
    void RPC_TagTarget(NetworkObject targetObj)
    {
        var other = targetObj.GetComponent<PlayerTag>();
        if (other == null) return;

        // Only target's owner can write their networked vars
        if (other.HasStateAuthority)
        {
            other.IsIt = true;
            other.TagCooldown = TickTimer.CreateFromSeconds(Runner, 2f);
        }
    }
}