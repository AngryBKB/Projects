using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Test : MonoBehaviour
{
    [SerializeField]
    private float distance = 0.51f;

    [SerializeField]
    private Vector3 orbitAngle;

    [SerializeField]
    private List<int> lists = new List<int>();

    private Rigidbody cacehRigidbody;

    private void Awake()
    {
        var r = new System.Random(100);
    
        lists.Clear();
        // for (var i = 0; i < 300; i++)
        // {
        //     //var v = r.Next(0, 100);
        //     var v = Random.Range(0, 1000);
        //     InsertList(v);
        // }

        cacehRigidbody = GetComponent<Rigidbody>();
    }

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

        if (Input.GetKeyDown(KeyCode.M))
        {
            move = true;
        }
    }

    private void InsertList(int value)
    {
        var index = FindInsertIndex(value);
        lists.Insert(index, value);
    }

    private int FindInsertIndex(int value)
    {
        var start = 0;
        var end = lists.Count - 1;
        while (start <= end)
        {
            var mid = (start + end) / 2;
            var current = lists[mid];
            if (current >= value)
            {
                start = mid + 1;
            }
            else
            {
                end = mid - 1;
            }
        }
        
        return start;
    }

    private bool move;
    private void FixedUpdate()
    {
        if (move)
        {
            cacehRigidbody.MovePosition(cacehRigidbody.position + Vector3.up);
            cacehRigidbody.MovePosition(cacehRigidbody.position + Vector3.up);
            move = false;
        }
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