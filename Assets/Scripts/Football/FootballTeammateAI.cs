using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballTeammateAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FootballBall ball;
        [SerializeField] private Transform ownGoal;
        [SerializeField] private Transform supportAnchor;

        [Header("Tactical role")]\n        [SerializeField] private PlayerRole role = PlayerRole.Support;\n        [SerializeField] private float defensiveLineDistance = 7f;\n        [SerializeField] private float wingerWidth = 5f;\n        [SerializeField] private float roleChangeSmoothness = 5f;\n\n        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float turnSpeed = 8f;
        [SerializeField] private float supportDistance = 3.5f;
        [SerializeField] private float sideOffset = 2f;
        [SerializeField] private float stopDistance = 0.35f;

        private Rigidbody body;\n        private bool teamHasPossession;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (ball == null) return;

            Vector3 attackDirection = ownGoal != null
                ? (ownGoal.position - transform.position).normalized
                : transform.forward;
            attackDirection.y = 0f;
            if (attackDirection.sqrMagnitude < 0.001f) attackDirection = transform.forward;

            Vector3 right = Vector3.Cross(Vector3.up, attackDirection).normalized;
            Vector3 desiredPosition = supportAnchor != null
                ? supportAnchor.position
                : ball.transform.position - attackDirection * supportDistance + right * sideOffset;

            desiredPosition.y = body.position.y;
            desiredPosition = Vector3.Lerp(body.position, desiredPosition, roleChangeSmoothness * Time.fixedDeltaTime);\n            Vector3 offset = desiredPosition - body.position;
            if (offset.magnitude > stopDistance)
            {
                Vector3 step = offset.normalized * moveSpeed * Time.fixedDeltaTime;
                if (step.magnitude > offset.magnitude) step = offset;
                body.MovePosition(body.position + step);

                Vector3 faceDirection = ball.transform.position - transform.position;
                faceDirection.y = 0f;
                if (faceDirection.sqrMagnitude > 0.001f)
                {
                    Quaternion look = Quaternion.LookRotation(faceDirection, Vector3.up);
                    body.MoveRotation(Quaternion.Slerp(body.rotation, look, turnSpeed * Time.fixedDeltaTime));
                }
            }
        }

        public void SetBall(FootballBall targetBall) => ball = targetBall;\n        public void SetRole(PlayerRole newRole) => role = newRole;\n        public void SetTeamHasPossession(bool value) => teamHasPossession = value;
        public void SetSupportAnchor(Transform anchor) => supportAnchor = anchor;
    }
}
