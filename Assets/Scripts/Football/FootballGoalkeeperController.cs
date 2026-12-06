using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballGoalkeeperController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FootballBall ball;
        [SerializeField] private Transform goalCenter;

        [Header("Goal line movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float goalHalfWidth = 3.2f;
        [SerializeField] private float trackingDistance = 22f;
        [SerializeField] private float turnSpeed = 10f;

        private Rigidbody body;
        private float goalLineDepth;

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

            float ballAcrossGoal = Vector3.Dot(ball.transform.position - anchor.position, anchor.right);
            float clampedAcrossGoal = Mathf.Clamp(ballAcrossGoal, -goalHalfWidth, goalHalfWidth);

            Vector3 target = anchor.position
                + anchor.right * clampedAcrossGoal
                + anchor.forward * goalLineDepth;
            target.y = body.position.y;

            Vector3 next = Vector3.MoveTowards(body.position, target, moveSpeed * Time.fixedDeltaTime);
            body.MovePosition(next);

            Vector3 faceDirection = ball.transform.position - transform.position;
            faceDirection.y = 0f;
            if (faceDirection.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(faceDirection, Vector3.up);
                body.MoveRotation(Quaternion.Slerp(body.rotation, look, turnSpeed * Time.fixedDeltaTime));
            }
        }

        public void SetBall(FootballBall targetBall) => ball = targetBall;
        public void SetGoalCenter(Transform center) => goalCenter = center;
    }
}
