using Kickback.Core.Interfaces;
using UnityEngine;

namespace Kickback.Combat
{
    /// <summary>
    /// High-speed projectile using a Kinematic Rigidbody with a SphereCast sweep
    /// each physics step so it never tunnels through tanks or thin walls.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [Header("Ballistics")]
        [SerializeField, Min(0.1f)] private float speed = 45f;
        [SerializeField, Min(0.1f)] private float lifetime = 3f;
        [SerializeField, Min(0.01f)] private float hitRadius = 0.15f;
        [SerializeField] private LayerMask hitLayers = ~0;

        [Header("Impact")]
        [SerializeField, Min(0f)] private float damage = 25f;
        [SerializeField, Min(0f)] private float knockbackForce = 14f;

        private Rigidbody _rb;
        private Transform _ownerRoot;
        private Vector3 _direction;
        private float _despawnTime;
        private readonly RaycastHit[] _hits = new RaycastHit[8];

        private void Awake()
        {
            CacheRigidbody();
        }

        /// <summary>
        /// Initializes projectile trajectory, owner exclusion, and lifetime upon firing.
        /// </summary>
        public void Launch(Transform ownerRoot, Vector3 direction)
        {
            CacheRigidbody();

            _ownerRoot = ownerRoot;
            _direction = direction.normalized;
            _despawnTime = Time.time + lifetime;

            Quaternion rotation = Quaternion.LookRotation(_direction);
            transform.rotation = rotation;
            _rb.position = transform.position;
            _rb.rotation = rotation;
        }

        private void FixedUpdate()
        {
            if (Time.time >= _despawnTime)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 currentPos = _rb.position;
            float stepDistance = speed * Time.fixedDeltaTime;

            if (TryFindClosestHit(currentPos, stepDistance, out RaycastHit closestHit))
            {
                HandleHit(currentPos, closestHit);
                return;
            }

            _rb.MovePosition(currentPos + _direction * stepDistance);
        }

        private void CacheRigidbody()
        {
            if (_rb != null) return;

            _rb = GetComponent<Rigidbody>();
            _rb.isKinematic = true;
            _rb.useGravity = false;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private bool TryFindClosestHit(Vector3 origin, float distance, out RaycastHit closestHit)
        {
            int hitCount = Physics.SphereCastNonAlloc(
                origin,
                hitRadius,
                _direction,
                _hits,
                distance,
                hitLayers,
                QueryTriggerInteraction.Ignore);

            bool found = false;
            float bestDistance = float.MaxValue;
            closestHit = default;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit candidate = _hits[i];
                Transform hitTransform = candidate.collider.transform;

                if (hitTransform == transform || hitTransform.IsChildOf(transform))
                    continue;
                if (_ownerRoot != null && (hitTransform == _ownerRoot || hitTransform.IsChildOf(_ownerRoot)))
                    continue;

                if (candidate.distance < bestDistance)
                {
                    bestDistance = candidate.distance;
                    closestHit = candidate;
                    found = true;
                }
            }

            return found;
        }

        private void HandleHit(Vector3 origin, RaycastHit hit)
        {
            Vector3 impactPos = hit.distance > 0f ? origin + _direction * hit.distance : origin;
            transform.position = impactPos;
            _rb.position = impactPos;

            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(damage);

            IKnockbackable knockbackable = hit.collider.GetComponentInParent<IKnockbackable>();
            if (knockbackable != null)
            {
                Vector3 horizontalDir = new Vector3(_direction.x, 0f, _direction.z);
                horizontalDir = horizontalDir.sqrMagnitude > 0.0001f ? horizontalDir.normalized : _direction;
                knockbackable.ApplyKnockback(horizontalDir * knockbackForce);
            }

            Destroy(gameObject);
        }
    }
}
