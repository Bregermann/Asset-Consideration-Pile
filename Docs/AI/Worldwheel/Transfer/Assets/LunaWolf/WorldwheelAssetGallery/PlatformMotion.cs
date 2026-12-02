using UnityEngine;

namespace LunaWolf.Worldwheel
{
    public sealed class PlatformMotion : MonoBehaviour
    {
        public enum Motion { Move, Rotate, Crumble }
        [SerializeField] Motion motion;
        [SerializeField] Vector3 travel;
        [SerializeField] float seconds = 4;
        Vector3 start;
        Quaternion initialRotation;
        float collapseAt = float.PositiveInfinity;

        public void Configure(Motion kind, Vector3 displacement, float period)
        {
            motion = kind;
            travel = displacement;
            seconds = Mathf.Max(0.5f, period);
        }

        void Awake()
        {
            start = transform.localPosition;
            initialRotation = transform.localRotation;
        }

        public void RegisterContact()
        {
            if (motion == Motion.Crumble && float.IsPositiveInfinity(collapseAt))
                collapseAt = Time.time + 0.8f;
        }

        void Update()
        {
            float phase = Mathf.PingPong(Time.time / seconds * 2, 1);
            switch (motion)
            {
                case Motion.Move:
                    transform.localPosition = start + travel * Mathf.SmoothStep(0, 1, phase);
                    break;
                case Motion.Rotate:
                    transform.localRotation = initialRotation * Quaternion.Euler(travel * (Time.time / seconds));
                    break;
                case Motion.Crumble:
                    float elapsed = Time.time - collapseAt;
                    transform.localPosition = start + travel * Mathf.Clamp01(elapsed / .55f);
                    if (elapsed >= seconds) collapseAt = float.PositiveInfinity;
                    break;
            }
            Physics.SyncTransforms();
        }
    }
}
