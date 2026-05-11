using UnityEngine;

public class PlayerTag : MonoBehaviour
{
    public bool isIt = false;
    public Material normalMaterial;
    public Material itMaterial;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        UpdateColor();
    }

    public void BecomeIt()
    {
        isIt = true;
        UpdateColor();
    }

    public void StopBeingIt()
    {
        isIt = false;
        UpdateColor();
    }

    void UpdateColor()
    {
        if (rend != null)
            rend.material = isIt ? itMaterial : normalMaterial;
    }

    void OnCollisionEnter(Collision col)
    {
        if (!isIt) return;
        PlayerTag other = col.gameObject.GetComponent<PlayerTag>();
        if (other != null && !other.isIt)
        {
            other.BecomeIt();
            StopBeingIt();
        }
    }
}