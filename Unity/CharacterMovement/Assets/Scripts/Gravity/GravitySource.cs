using UnityEngine;

public class GravitySource : MonoBehaviour
{
    [SerializeField]
    protected float gravityStrength = 9.81f;
    
    public virtual Vector3 GetGravity(Vector3 position)
    {
        return Vector3.down * gravityStrength;
    }

    private void OnTriggerEnter(Collider other)
    {
        var gravity = other.GetComponent<Gravity>();
        if (gravity)
        {
            gravity.RegisterGravitySource(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var gravity = other.GetComponent<Gravity>();
        if (gravity)
        {
            gravity.UnregisterGravitySource(this);
        }
    }
}