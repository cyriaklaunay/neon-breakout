using UnityEngine;

namespace MagicLegends.Combat3D
{
    public class BattleCamera : MonoBehaviour
    {
        [Header("Default Side View")]
        [SerializeField] private Vector3 defaultPosition = new(0f, 3.5f, -8f);
        [SerializeField] private Vector3 defaultRotation = new(15f, 0f, 0f);
        [SerializeField] private float defaultFov = 40f;

        [Header("Active Unit Tracking")]
        [SerializeField] private Vector3 trackingOffset = new(0f, 2f, -5f);
        [SerializeField] private float trackingSmoothTime = 0.3f;

        [Header("T2 Cinematic")]
        [SerializeField] private float cinematicZoomFov = 28f;
        [SerializeField] private Vector3 cinematicOffset = new(1.5f, 1.5f, -3f);
        [SerializeField] private float cinematicHoldDuration = 0.8f;

        [Header("Transition")]
        [SerializeField] private float returnSmoothTime = 0.4f;

        private Camera cam;
        private Transform trackTarget;
        private Vector3 velocity;
        private float fovVelocity;

        private CameraState state = CameraState.Default;
        private float cinematicTimer;
        private float speedMultiplier = 1f;

        private enum CameraState { Default, Tracking, Cinematic, Returning }

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = gameObject.AddComponent<Camera>();
            ResetToDefault();
        }

        public void ResetToDefault()
        {
            transform.position = defaultPosition;
            transform.eulerAngles = defaultRotation;
            cam.fieldOfView = defaultFov;
            state = CameraState.Default;
            trackTarget = null;
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(1f, multiplier);
        }

        public void TrackUnit(Transform unit)
        {
            if (unit == null)
            {
                ReturnToDefault();
                return;
            }
            trackTarget = unit;
            state = CameraState.Tracking;
        }

        public void PlayCinematic(Transform unit)
        {
            if (unit == null) return;
            trackTarget = unit;
            state = CameraState.Cinematic;
            cinematicTimer = cinematicHoldDuration;
        }

        public void ReturnToDefault()
        {
            trackTarget = null;
            state = CameraState.Returning;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime * speedMultiplier;
            float smooth;

            switch (state)
            {
                case CameraState.Default:
                    break;

                case CameraState.Tracking:
                    if (trackTarget == null) { state = CameraState.Returning; break; }
                    smooth = trackingSmoothTime / speedMultiplier;
                    Vector3 goal = trackTarget.position + trackingOffset;
                    transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smooth);
                    transform.LookAt(trackTarget.position + Vector3.up * 1.2f);
                    cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, defaultFov, ref fovVelocity, smooth);
                    break;

                case CameraState.Cinematic:
                    if (trackTarget == null) { state = CameraState.Returning; break; }
                    smooth = 0.15f / speedMultiplier;
                    Vector3 cGoal = trackTarget.position + cinematicOffset;
                    transform.position = Vector3.SmoothDamp(transform.position, cGoal, ref velocity, smooth);
                    transform.LookAt(trackTarget.position + Vector3.up * 1f);
                    cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, cinematicZoomFov, ref fovVelocity, smooth);
                    cinematicTimer -= dt;
                    if (cinematicTimer <= 0f)
                        state = CameraState.Returning;
                    break;

                case CameraState.Returning:
                    smooth = returnSmoothTime / speedMultiplier;
                    transform.position = Vector3.SmoothDamp(transform.position, defaultPosition, ref velocity, smooth);
                    cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, defaultFov, ref fovVelocity, smooth);

                    Quaternion targetRot = Quaternion.Euler(defaultRotation);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, dt / Mathf.Max(smooth, 0.01f));

                    if (Vector3.Distance(transform.position, defaultPosition) < 0.05f)
                    {
                        ResetToDefault();
                        state = CameraState.Default;
                    }
                    break;
            }
        }
    }
}
