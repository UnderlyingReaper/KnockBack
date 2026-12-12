using Unity.Cinemachine;
using UnityEngine;

namespace Kickback.Visuals
{
    /// <summary>
    /// Keeps all spawned tanks framed inside the Cinemachine 3 camera by automatically registering them
    /// with a CinemachineTargetGroup and clamping dolly distance between Min Distance and Max Distance.
    /// </summary>
    [RequireComponent(typeof(CinemachineCamera), typeof(CinemachinePositionComposer), typeof(CinemachineGroupFraming))]
    public class ArenaCameraRig : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CinemachineTargetGroup targetGroup;

        [Header("Framing Limits")]
        [SerializeField, Min(1f)] private float minDistance = 12f;
        [SerializeField, Min(1f)] private float maxDistance = 38f;
        [SerializeField, Range(0.1f, 1.5f)] private float framingSize = 0.75f;
        [SerializeField, Range(0f, 20f)] private float zoomDamping = 2f;

        [Header("Target Settings")]
        [SerializeField, Min(0f)] private float tankWeight = 1f;
        [SerializeField, Min(0f)] private float tankRadius = 2.5f;

        private CinemachineCamera _camera;
        private CinemachinePositionComposer _positionComposer;
        private CinemachineGroupFraming _groupFraming;

        private void Awake()
        {
            CacheComponents();
            _camera.Follow = targetGroup.transform;
            ApplyFramingSettings();
        }

        private void OnEnable()
        {
            CacheComponents();
            _camera.Follow = targetGroup.transform;
            ApplyFramingSettings();

            GameEvents.OnTankSpawned += HandleTankSpawned;
            GameEvents.OnTankRemoved += HandleTankRemoved;
        }

        private void OnDisable()
        {
            GameEvents.OnTankSpawned -= HandleTankSpawned;
            GameEvents.OnTankRemoved -= HandleTankRemoved;
        }

        private void OnValidate()
        {
            maxDistance = Mathf.Max(minDistance, maxDistance);
            CacheComponents();
            ApplyFramingSettings();
        }

        /// <summary>
        /// Adds a tank transform to the CinemachineTargetGroup if it is not already tracked.
        /// </summary>
        public void AddTarget(Transform target)
        {
            if (targetGroup.FindMember(target) < 0)
                targetGroup.AddMember(target, tankWeight, tankRadius);
        }

        /// <summary>
        /// Removes a tank transform from the CinemachineTargetGroup.
        /// </summary>
        public void RemoveTarget(Transform target)
        {
            targetGroup.RemoveMember(target);
        }

        private void CacheComponents()
        {
            if (_camera == null)
                _camera = GetComponent<CinemachineCamera>();
            if (_positionComposer == null)
                _positionComposer = GetComponent<CinemachinePositionComposer>();
            if (_groupFraming == null)
                _groupFraming = GetComponent<CinemachineGroupFraming>();
        }

        private void ApplyFramingSettings()
        {
            _positionComposer.CameraDistance = minDistance;

            _groupFraming.FramingMode = CinemachineGroupFraming.FramingModes.HorizontalAndVertical;
            _groupFraming.SizeAdjustment = CinemachineGroupFraming.SizeAdjustmentModes.DollyOnly;
            _groupFraming.LateralAdjustment = CinemachineGroupFraming.LateralAdjustmentModes.ChangePosition;
            _groupFraming.FramingSize = framingSize;
            _groupFraming.Damping = zoomDamping;
            // CinemachineGroupFraming dollies backward via negative offsets from CameraDistance.
            _groupFraming.DollyRange = new Vector2(-(maxDistance - minDistance), 0f);
        }

        private void HandleTankSpawned(GameObject tank)
        {
            AddTarget(tank.transform);
        }

        private void HandleTankRemoved(GameObject tank)
        {
            RemoveTarget(tank.transform);
        }
    }
}
