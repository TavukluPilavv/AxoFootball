using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float sprintMultiplier = 1.45f;
        [SerializeField] private float turnSpeed = 12f;

        [Header("Ball control")]
        [SerializeField] private FootballBall ball;
        [SerializeField] private float controlDistance = 1.65f;
        [SerializeField] private Transform ballControlPoint;
        [SerializeField] private Transform passTarget;
        [SerializeField] private float dribbleForce = 18f;
        [SerializeField] private float dribbleDamping = 3f;
        [SerializeField] private bool readKeyboardInput = true;

        private Rigidbody body;
        private Vector2 moveInput;
        private bool sprinting;
        private bool closeControl = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            if (!readKeyboardInput) return;

            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            moveInput = Vector2.ClampMagnitude(moveInput, 1f);
            sprinting = Input.GetKey(KeyCode.LeftShift);

            if (Input.GetKeyDown(KeyCode.LeftControl)) closeControl = !closeControl;
            if (Input.GetKeyDown(KeyCode.E)) Pass(false);
            if (Input.GetKeyDown(KeyCode.Q)) Pass(true);
            if (Input.GetKeyDown(KeyCode.Space)) Shoot();
        }

        private void FixedUpdate()
        {
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (direction.sqrMagnitude > 0.01f)
            {
                Vector3 velocity = direction * moveSpeed * (sprinting ? sprintMultiplier : 1f);
                body.velocity = new Vector3(velocity.x, body.velocity.y, velocity.z);
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                body.MoveRotation(Quaternion.Slerp(body.rotation, target, turnSpeed * Time.fixedDeltaTime));
            }
            else
            {
                body.velocity = new Vector3(0f, body.velocity.y, 0f);
            }

            UpdateDribble();
        }

        private void UpdateDribble()
        {
            if (ball == null || !closeControl) return;
            if (Vector3.Distance(transform.position, ball.transform.position) > controlDistance) return;

            Vector3 target = ballControlPoint != null
                ? ballControlPoint.position
                : transform.position + transform.forward * 0.9f + Vector3.up * 0.18f;

            Vector3 offset = target - ball.transform.position;
            Vector3 desiredVelocity = offset * dribbleForce;
            Vector3 correction = desiredVelocity - ball.Body.velocity;
            ball.Body.AddForce(correction - ball.Body.velocity * dribbleDamping * 0.1f,
                ForceMode.Acceleration);
        }

        public void Pass(bool lofted)
        {
            if (!CanPlayBall()) return;

            Vector3 direction = GetPassDirection();
            if (lofted) ball.LoftedPass(direction);
            else ball.GroundPass(direction);
        }

        public void Shoot()
        {
            if (!CanPlayBall()) return;
            ball.Shoot(GetPlayDirection());
        }

        /// <summary>Assign the teammate that should receive the next pass.</summary>
        public void SetPassTarget(Transform teammate)
        {
            passTarget = teammate != transform ? teammate : null;
        }

        /// <summary>Return to passing in the player's movement/facing direction.</summary>
        public void ClearPassTarget()
        {
            passTarget = null;
        }

        public void SetKeyboardInputEnabled(bool value) => readKeyboardInput = value;
        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetSprint(bool value) => sprinting = value;
        public void SetCloseControl(bool value) => closeControl = value;
        public void ToggleCloseControl() => closeControl = !closeControl;

        private bool CanPlayBall()
        {
            return ball != null &&
                   Vector3.Distance(transform.position, ball.transform.position) <= controlDistance + 0.35f;
        }

        private Vector3 GetPassDirection()
        {
            if (passTarget != null)
            {
                Vector3 toTeammate = passTarget.position - ball.transform.position;
                toTeammate.y = 0f;
                if (toTeammate.sqrMagnitude > 0.001f) return toTeammate.normalized;
            }

            return GetPlayDirection();
        }

        private Vector3 GetPlayDirection()
        {
            Vector3 direction = moveInput.sqrMagnitude > 0.05f
                ? new Vector3(moveInput.x, 0f, moveInput.y)
                : transform.forward;
            return direction.normalized;
        }
    }
}
