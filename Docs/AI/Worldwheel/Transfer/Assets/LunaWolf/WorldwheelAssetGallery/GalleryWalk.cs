using UnityEngine;
using UnityEngine.InputSystem;

namespace LunaWolf.Worldwheel
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(CharacterController))]
    public sealed class GalleryWalk : MonoBehaviour
    {
        [SerializeField] Camera follow;
        [SerializeField] Vector3 start;
        [SerializeField] Transform[] checkpoints;
        CharacterController body;
        Transform ride;
        Vector3 localRide;
        Vector3 lastRide;
        float verticalSpeed;
        int station;

        public void Configure(Camera camera, Vector3 spawn, Transform[] stations)
        {
            follow = camera;
            start = spawn;
            checkpoints = stations;
        }

        void Awake() => body = GetComponent<CharacterController>();

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null) return;
            if (ride != null)
            {
                Vector3 point = ride.TransformPoint(localRide);
                body.Move(point - lastRide);
            }

            if (keys.rightBracketKey.wasPressedThisFrame) JumpTo(station + 1);
            if (keys.leftBracketKey.wasPressedThisFrame) JumpTo(station - 1);
            if (keys.rKey.wasPressedThisFrame || transform.position.y < -12) JumpTo(station);

            float x = (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0);
            float z = (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0);
            if (body.isGrounded) verticalSpeed = keys.spaceKey.wasPressedThisFrame ? 8 : -2;
            verticalSpeed -= 20 * Time.deltaTime;
            var movement = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1) * 6;
            body.Move((movement + Vector3.up * verticalSpeed) * Time.deltaTime);
            ride = null;
            if (verticalSpeed <= 0 && Physics.Raycast(transform.position + Vector3.up * .14f,
                    Vector3.down, out var hit, .38f, ~0, QueryTriggerInteraction.Ignore))
            {
                var moving = hit.collider.GetComponentInParent<PlatformMotion>();
                if (moving != null)
                {
                    ride = moving.transform;
                    localRide = ride.InverseTransformPoint(transform.position);
                    lastRide = ride.TransformPoint(localRide);
                    moving.RegisterContact();
                }
            }
        }

        void JumpTo(int target)
        {
            if (checkpoints == null || checkpoints.Length == 0) return;
            station = Mathf.Clamp(target, 0, checkpoints.Length - 1);
            body.enabled = false;
            transform.position = checkpoints[station] ? checkpoints[station].position : start;
            body.enabled = true;
            ride = null;
            verticalSpeed = 0;
        }

        void LateUpdate()
        {
            if (follow == null) return;
            var p = transform.position;
            follow.transform.position = p + new Vector3(-3.5f, 4.5f, -7.5f);
            follow.transform.LookAt(p + new Vector3(1.4f, 1.1f, 5f));
        }

        void OnGUI()
        {
            GUI.Box(new Rect(15, 15, 420, 60), "");
            GUI.Label(new Rect(26, 23, 400, 24), "WORLDWHEEL  |  Walk, jump and inspect each environment");
            GUI.Label(new Rect(26, 46, 400, 18), "WASD move  Space jump   [ / ] stations   R return");
        }
    }
}
