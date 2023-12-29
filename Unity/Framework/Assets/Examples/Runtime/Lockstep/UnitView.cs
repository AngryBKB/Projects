using UnityEngine;

namespace Examples
{
    public class UnitView : MonoBehaviour
    {
        public Unit unit { get; private set; }

        private Transform cachedTranform;
        private PlayerController playerController;

        private Vector2 input;

        private void Awake()
        {
            cachedTranform = transform;
            playerController = GetComponent<PlayerController>();
        }

        public void Setup(Unit u)
        {
            unit = u;
            unit.onTick += OnTick;

            var position = u.data.tranform.position;
            cachedTranform.SetPositionAndRotation(new Vector3(position[0], position[1], position[2]), Quaternion.Euler(0, u.data.tranform.rotation, 0));
        }

        private void Update()
        {
            input.x = Input.GetAxis("Horizontal");
            input.y = Input.GetAxis("Vertical");
        }

        private void OnTick()
        {
            if (unit.isLocalPlayer)
            {
                playerController.Move(input, Time.fixedDeltaTime);
            }
        }

        public void Dispose()
        {
            unit.onTick -= OnTick;
        }
    }
}