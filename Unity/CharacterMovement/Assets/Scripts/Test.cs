using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField]
    private float distance = 0.51f;

    [SerializeField]
    private Vector3 orbitAngle;
    
    private void Update()
    {
        var start = new Vector3(-0.0311788153f, 0.514999986f, 3.52882195f);
        var direction = Vector3.down;
        RaycastHit[] cache = new RaycastHit[4];
        var a = Physics.SphereCastNonAlloc(start, 0.5f, direction, cache, distance);
        //Debug.DrawRay(start, direction * distance, Color.red);
        //Debug.LogError(a);

        Debug.DrawLine(Vector3.zero, new Vector3(-0.5f, 0.707106829f, -0.500000298f), Color.red);
        Debug.DrawLine(Vector3.zero, new Vector3(-0.87282443f, 2.23458242f, 6.62717485f), Color.blue);
        Debug.DrawLine(Vector3.zero, new Vector3(-1.52136862f, 3.15176249f, 5.97863054f), Color.green);

        orbitAngle.y += Input.GetAxis("Mouse X");
        orbitAngle.x -= Input.GetAxis("Mouse Y");
        var qua = Quaternion.Euler(orbitAngle);
        transform.rotation = qua;
    }

    private void OnDrawGizmos()
    {
        // Gizmos.color = Color.blue;
        // Gizmos.DrawWireSphere(Vector3.up * .515f, 0.5f);
        //     
        // Gizmos.color = Color.red;
        // Gizmos.DrawWireSphere(Vector3.up * .515f + Vector3.down * 0.51f, 0.5f);
    }
}