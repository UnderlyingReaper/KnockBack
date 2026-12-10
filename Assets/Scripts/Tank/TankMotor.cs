using System;
using Kickback.Core.Data;
using Kickback.Core.Interfaces;
using UnityEngine;

namespace Kickback.Tank
{
    /// <summary>
    /// Physics-driven tank locomotion: rotates 360 degrees, jumps when grounded, and moves solely via cannon recoil.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TankMotor : MonoBehaviour
    {
        [Header("Movement & Recoil")]
        [SerializeField] private float turnSpeed = 180f;
        [SerializeField] private float recoilForce = 12f;
        [SerializeField] private float maxHorizontalSpeed = 18f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 8.5f;
        [SerializeField] private float groundCheckDistance = 0.08f;
        [SerializeField] private LayerMask groundLayers = ~0;

        public event Action OnFired;
        public event Action OnJumped;

        public bool IsGrounded { get; private set; }

        private Rigidbody _rb;
        private Collider _collider;
        private ITankInputSource _inputSource;
        private readonly Collider[] _groundHits = new Collider[8];

        private void Awake()
        {
            EnsureReferences();
        }

        private void OnEnable()
        {
            EnsureReferences();
        }

        /// <summary>
        /// Allows external spawners (local, AI, or future NGO) to inject an input source.
        /// </summary>
        public void SetInputSource(ITankInputSource inputSource)
        {
            _inputSource = inputSource;
        }

        private void FixedUpdate()
        {
            IsGrounded = CheckGrounded();

            TankInputData input = _inputSource.ConsumeInput();

            // Prevent physics collisions from inducing unintended spin.
            _rb.angularVelocity = Vector3.zero;

            if (Mathf.Abs(input.Rotate) > 0.001f)
            {
                Quaternion delta = Quaternion.Euler(0f, input.Rotate * turnSpeed * Time.fixedDeltaTime, 0f);
                _rb.MoveRotation(_rb.rotation * delta);
            }

            if (input.FirePressed)
            {
                _rb.AddForce(-transform.forward * recoilForce, ForceMode.Impulse);
                OnFired?.Invoke();
            }

            if (input.JumpPressed && IsGrounded)
            {
                Vector3 velocity = _rb.linearVelocity;
                if (velocity.y < 0f)
                {
                    velocity.y = 0f;
                    _rb.linearVelocity = velocity;
                }

                _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                OnJumped?.Invoke();
            }

            ClampHorizontalVelocity();
        }

        private void EnsureReferences()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _inputSource = GetComponent<ITankInputSource>();
        }

        private bool CheckGrounded()
        {
            GetGroundCheckBox(_collider, out Vector3 center, out Vector3 halfExtents);

            int hitCount = Physics.OverlapBoxNonAlloc(center, halfExtents, _groundHits, Quaternion.identity,
                groundLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _groundHits[i];
                if (hit.transform != transform && !hit.transform.IsChildOf(transform))
                    return true;
            }

            return false;
        }

        private void GetGroundCheckBox(Collider targetCollider, out Vector3 center, out Vector3 halfExtents)
        {
            Bounds b = targetCollider.bounds;
            float horizontalHalf = Mathf.Min(b.extents.x, b.extents.z) * 0.8f;
            center = new Vector3(b.center.x, b.min.y, b.center.z);
            halfExtents = new Vector3(horizontalHalf, groundCheckDistance, horizontalHalf);
        }

        private void ClampHorizontalVelocity()
        {
            Vector3 velocity = _rb.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);

            if (horizontal.sqrMagnitude > maxHorizontalSpeed * maxHorizontalSpeed)
            {
                horizontal = horizontal.normalized * maxHorizontalSpeed;
                _rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Collider col = _collider != null ? _collider : GetComponent<Collider>();
            GetGroundCheckBox(col, out Vector3 center, out Vector3 halfExtents);

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(center, halfExtents * 2f);
        }
    }
}
