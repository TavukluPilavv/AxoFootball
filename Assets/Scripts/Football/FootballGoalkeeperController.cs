using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballGoalkeeperController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FootballBall ball;
        [SerializeField] private Transform goalCenter;

        [Header("Positioning")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float goalHalfWidth = 3.2f;
        [SerializeField] private float trackingDistance = 22f;
        [SerializeField] private float turnSpeed = 10f;
        [SerializeField] private float predictionTime = 0.28f;

        [Header("Automatic saves")]
        [SerializeField] private float saveReach = 1.45f;
        [SerializeField] private float maximumSaveHeight = 2.35f;
        [SerializeField] private float saveCooldown = 0.85f;
        [SerializeField] private float saveImpulse = 8.5f;
        [SerializeField] private float diveImpulse = 3.5f;

        private Rigidbody body;
        private float goalLineDepth;
        private float nextSaveTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            Transform anchor = goalCenter != null ? goalCenter : transform;
            goalLineDepth = Vector3.Dot(transform.position - anchor.position, anchor.forward);
        }

        private void FixedUpdate()
        {
            if (ball == null) return;
            Transform anchor = goalCenter != null ? goalCenter : transform;
            Vector3 toBall = ball.transform.position - body.position;
            if (toBall.sqrMagnitude > trackingDistance * trackingDistance) return;

            Vector3 predictedBall = ball.transform.position + ball.Body.velocity * predictionTime;
            float acrossGoal = Vector3.Dot(predictedBall - anchor.position, anchor.right);
            float clampedAcross = Mathf.Clamp(acrossGoal, -goalHalfWidth, goalHalfWidth);
            Vector3 target = anchor.position + anchor.right * clampedAcross + anchor.forward * goalLineDepth;
            target.y = body.position.y;
            body.MovePosition(Vector3.MoveTowards(body.position, target, moveSpeed * Time.fixedDeltaTime));

            Vector3 faceDirection = ball.transform.position - transform.position;
            faceDirection.y = 0f;
            if (faceDirection.sqrMagnitude > 0.001f)
                body.MoveRotation(Quaternion.Slerp(body.rotation,
                    Quaternion.LookRotation(faceDirection, Vector3.up), turnSpeed * Time.fixedDeltaTime));

            TryAutomaticSave(anchor);
        }

        private void TryAutomaticSave(Transform anchor)
        {
            if (Time.time < nextSaveTime || ball.Body.isKinematic) return;
            Vector3 toBall = ball.transform.position - body.position;
            if (toBall.magnitude > saveReach || ball.transform.position.y > maximumSaveHeight) return;

            Vector3 awayFromGoal = (body.position - anchor.position).normalized;
            awayFromGoal.y = 0.18f;
            Vector3 lateral = Vector3.Cross(Vector3.up, anchor.forward).normalized;
            float side = Mathf.Sign(Vector3.Dot(toBall, lateral));
            Vector3 saveDirection = (awayFromGoal + lateral * side * 0.55f + Vector3.up * 0.35f).normalized;
            ball.Body.AddForce(saveDirection * saveImpulse, ForceMode.Impulse);
            body.AddForce(lateral * side * diveImpulse + Vector3.up * (diveImpulse * 0.25f), ForceMode.Impulse);
            nextSaveTime = Time.time + saveCooldown;
        }

        public void SetBall(FootballBall targetBall) { ball = targetBall; }
        public void SetGoalCenter(Transform center) { goalCenter = center; }
    }
}