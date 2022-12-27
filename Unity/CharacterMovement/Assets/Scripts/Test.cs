using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField]
    private float distance = 0.51f;
    
    private void Update()
    {
        var start = Vector3.up * 0.515f;
        var direction = Vector3.down;
        RaycastHit[] cache = new RaycastHit[4];
        var a = Physics.SphereCastNonAlloc(start, 0.5f, direction, cache, distance);
        //Debug.DrawRay(start, direction * distance, Color.red);
        Debug.LogError(a);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(Vector3.up * .515f, 0.5f);
            
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Vector3.up * .515f + Vector3.down * 0.51f, 0.5f);
    }
}