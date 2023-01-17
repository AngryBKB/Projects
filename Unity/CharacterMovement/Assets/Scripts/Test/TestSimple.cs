using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Test
{
    public class TestSimple : MonoBehaviour
    {
        // [SerializeField]
        // private float distance = 0.51f;
        //
        // [SerializeField]
        // private Vector3 orbitAngle;

        [SerializeField]
        private List<int> lists = new List<int>();

        private Rigidbody cacehRigidbody;
        private CharacterController characterController;

        public List<GameObject> gos;

        private void Awake()
        {
            var r = new System.Random(100);
    
            lists.Clear();
            for (var i = 0; i < 30; i++)
            {
                //var v = r.Next(0, 100);
                var v = Random.Range(0, 1000);
                v %= 10;
                InsertList(v);
            }

            cacehRigidbody = GetComponent<Rigidbody>();
            characterController = GetComponent<CharacterController>();

            var m = gos[0].AddComponent<Mover>();
            m.otherRb = FindObjectOfType<PathMovement>().GetComponent<Rigidbody>();
        }

        private void Update()
        {
            //var start = new Vector3(-0.0311788153f, 0.514999986f, 3.52882195f);
            //var direction = Vector3.down;
            //RaycastHit[] cache = new RaycastHit[4];
            //var a = Physics.SphereCastNonAlloc(start, 0.5f, direction, cache, distance);
            //Debug.DrawRay(start, direction * distance, Color.red);
            //Debug.LogError(a);

            var point = new Vector3(1.17000067f, 0.151446939f, -1.95582187f);
            var normal = new Vector3(-0.707106531f, 0, -0.707106948f);
            var hitRight = Vector3.Cross(normal, Vector3.up);
            var hitUp = Vector3.Cross(hitRight, normal);
            var tangent = MathLibrary.GetTangent(new Vector3(0, 0, 7), hitUp, Vector3.up);
        
            Debug.DrawRay(point, normal, Color.red);
            Debug.DrawRay(point, hitRight, Color.blue);
            Debug.DrawRay(point, hitUp, Color.green);
            Debug.DrawRay(point, tangent, Color.cyan);

            //UpdateRotation();

            if (Input.GetKeyDown(KeyCode.M))
            {
                move = true;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                var index = FindInsertIndex(6);
                for (var i = index - 1; i >= 0; i--)
                {
                    if (lists[i] == 6)
                    {
                        lists.RemoveAt(i);
                        Debug.LogError(i);
                        break;
                    }
                }
            }
        
            if (Input.GetKeyDown(KeyCode.Z))
            {
                cacehRigidbody.AddForce(Vector3.forward * 5, ForceMode.Acceleration);
                Debug.LogError(cacehRigidbody.velocity);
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
                cacehRigidbody.MovePosition(cacehRigidbody.position + Vector3.up * 3 + Vector3.forward * 3);
                //cacehRigidbody.MovePosition(cacehRigidbody.position + Vector3.forward * 3);
                move = false;
            }

            if (characterController)
            {
                characterController.SimpleMove(Vector3.forward * 7.5f);
            }
        }

        private void UpdateRotation()
        {
            var rotation = transform.rotation;
            var yawInput = Input.GetAxis("Mouse X");
            var pitchInput = -Input.GetAxis("Mouse Y");

            var targetUp = Vector3.up;
            const float minInput = 0.001f;
            if (Mathf.Abs(yawInput) > minInput || Mathf.Abs(pitchInput) > minInput)
            {
                var yawDelta = Quaternion.AngleAxis(yawInput * 400 * Time.unscaledDeltaTime, targetUp);
            
                var angleToUp = Vector3.Angle(transform.forward, targetUp);
                var minPitch = -angleToUp + (90f + -30);
                var maxPitch = 180f - angleToUp - (90f - 70);
                var pitchAngle = Mathf.Clamp(pitchInput * 400 * Time.unscaledDeltaTime, minPitch, maxPitch);

                var pitchDelta = Quaternion.AngleAxis(pitchAngle, Vector3.right);
                rotation *= yawDelta * pitchDelta;
                transform.rotation = rotation;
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

    public class Mover : MonoBehaviour
    {
        public Rigidbody otherRb;

        private Rigidbody rb;

        private Vector3 p;
    
        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            StartCoroutine(A());
        }

        private void Update()
        {
            if (p.sqrMagnitude > 0)
                transform.position = p;
        }

        private Vector3 v;
        private void FixedUpdate()
        {
            if (p.sqrMagnitude > 0)
                rb.position = p;

            //v = otherRb.velocity;
            //rb.velocity = v;
            //rb.MovePosition(rb.position + v * Time.deltaTime);
        }

        private IEnumerator A()
        {
            var wait = new WaitForFixedUpdate();
            while (true)
            {
                yield return wait;
            
                rb.MovePosition(rb.position + (otherRb.velocity - v) * Time.deltaTime);
                //p = rb.position;
            }
        }
    }

// public class RigidbodyController : MonoBehaviour
// {
//     public float speed = 2;
//     
//     private Rigidbody rb;
//
//     private void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//     }
//
//     private void FixedUpdate()
//     {
//         rb.velocity = Vector3.zero;
//         if (Input.GetKey(KeyCode.A))
//         {
//             rb.velocity = Vector3.left * speed;
//         }
//
//         if (Input.GetKey(KeyCode.D))
//         {
//             rb.velocity = Vector3.right * speed;
//         }
//     }
// }
}