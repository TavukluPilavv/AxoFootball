using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballPlayerController : MonoBehaviour
    {
        public enum KickType { GroundPass, LoftedPass, ThroughPass, Shot }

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

        [Header("Stamina")]
        [SerializeField, Min(1f)] private float maximumStamina = 100f;
        [SerializeField, Min(0f)] private float sprintStaminaDrain = 22f;
        [SerializeField, Min(0f)] private float staminaRecovery = 14f;
        [SerializeField, Range(0f, 1f)] private float minimumSprintStamina01 = 0.08f;

        [Header("Kick charge")]
        [SerializeField, Min(0.1f)] private float maximumChargeTime = 1.25f;
        [SerializeField, Range(0.1f, 1f)] private float minimumKickPower = 0.25f;

        private Rigidbody body;
        private Vector2 moveInput;
        private bool sprinting;
        private bool closeControl = true;
        private bool isCharging;
        private float chargeElapsed;
        private KickType chargedKick;
        private bool pressureHeld;
        private bool sentOff;
        private bool controlActive = true;\n        private float currentStamina;

        public float KickCharge01 => isCharging ? Mathf.Clamp01(chargeElapsed / maximumChargeTime) : 0f;
        public bool IsChargingKick => isCharging;
        public bool IsSprinting => sprinting;
        public bool IsPressuring => pressureHeld;
        public float Movement01 => moveInput.magnitude;
        public bool HasBall => ball != null && CanPlayBall();
        public string ChargedKickLabel => chargedKick.ToString();\n        public float Stamina01 => maximumStamina > 0f ? Mathf.Clamp01(currentStamina / maximumStamina) : 0f;\n        public bool IsExhausted => Stamina01 <= minimumSprintStamina01;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;\n            currentStamina = Mathf.Max(1f, maximumStamina);
        }

        private void Update()
        {
            if (isCharging) chargeElapsed = Mathf.Min(chargeElapsed + Time.deltaTime, maximumChargeTime);\n            UpdateStamina(Time.deltaTime);
            if (sentOff || !controlActive || !readKeyboardInput) return;

            moveInput = Vector2.ClampMagnitude(
                new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            sprinting = Input.GetKey(KeyCode.LeftShift) && !IsExhausted;
            if (Input.GetKeyDown(KeyCode.LeftControl)) closeControl = !closeControl;
            if (Input.GetKeyDown(KeyCode.E)) Pass(false);
            if (Input.GetKeyDown(KeyCode.Q)) Pass(true);
            if (Input.GetKeyDown(KeyCode.Space)) Shoot();
        }

        private void FixedUpdate()
        {
            if (sentOff || !controlActive)
            {
                body.velocity = new Vector3(0f, body.velocity.y, 0f);
                return;
            }

            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (pressureHeld && ball != null)
            {
                Vector3 toBall = ball.transform.position - transform.position;
                toBall.y = 0f;
                if (toBall.sqrMagnitude > 0.04f) direction = toBall.normalized;
            }

            if (direction.sqrMagnitude > 0.01f)
            {
                Vector3 velocity = direction * moveSpeed * (sprinting && !IsExhausted ? sprintMultiplier : 1f);
                body.velocity = new Vector3(velocity.x, body.velocity.y, velocity.z);
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                body.MoveRotation(Quaternion.Slerp(body.rotation, target, turnSpeed * Time.fixedDeltaTime));
            }
            else body.velocity = new Vector3(0f, body.velocity.y, 0f);

            UpdateDribble();
        }

        private void UpdateStamina(float deltaTime)\n        {\n            bool activelySprinting = sprinting && moveInput.sqrMagnitude > 0.04f && !sentOff && controlActive;\n            if (activelySprinting)\n            {\n                currentStamina = Mathf.Max(0f, currentStamina - sprintStaminaDrain * deltaTime);\n                if (Stamina01 <= minimumSprintStamina01) sprinting = false;\n            }\n            else currentStamina = Mathf.Min(maximumStamina, currentStamina + staminaRecovery * deltaTime);\n        }\n\n        private void UpdateDribble()
        {
            if (ball == null || !closeControl ||
                Vector3.Distance(transform.position, ball.transform.position) > controlDistance) return;

            Vector3 target = ballControlPoint != null
                ? ballControlPoint.position
                : transform.position + transform.forward * 0.9f + Vector3.up * 0.18f;
            Vector3 correction = (target - ball.transform.position) * dribbleForce - ball.Body.velocity;
            ball.Body.AddForce(correction - ball.Body.velocity * dribbleDamping * 0.1f, ForceMode.Acceleration);
        }

        public void Pass(bool lofted)
        {
            if (!CanPlayBall()) return;
            if (lofted) ball.LoftedPass(GetPassDirection());
            else ball.GroundPass(GetPassDirection());
        }

        public void Shoot()
        {
            if (CanPlayBall()) ball.Shoot(GetPlayDirection());
        }

        public void BeginKickCharge(KickType type)
        {
            if (!controlActive || sentOff || !CanPlayBall()) return;
            chargedKick = type;
            chargeElapsed = 0f;
            isCharging = true;
        }

        public void ReleaseKickCharge()
        {
            if (!isCharging) return;
            float power = Mathf.Lerp(minimumKickPower, 1f, KickCharge01);
            KickType kick = chargedKick;
            isCharging = false;
            chargeElapsed = 0f;
            if (!controlActive || sentOff || !CanPlayBall()) return;

            switch (kick)
            {
                case KickType.GroundPass: ball.GroundPass(GetPassDirection(), power); break;
                case KickType.LoftedPass: ball.LoftedPass(GetPassDirection(), power); break;
                case KickType.ThroughPass: ball.ThroughPass(GetPassDirection(), power); break;
                case KickType.Shot: ball.Shoot(GetPlayDirection(), power); break;
            }
        }

        public void CancelKickCharge() { isCharging = false; chargeElapsed = 0f; }
        public void ThroughPass() { if (CanPlayBall()) ball.ThroughPass(GetPassDirection()); }
        public void SetPassTarget(Transform teammate) { passTarget = teammate != transform ? teammate : null; }
        public void ClearPassTarget() { passTarget = null; }
        public void SetKeyboardInputEnabled(bool value) { readKeyboardInput = value; }

        // Selection and keyboard input are deliberately independent for mobile play.
        public void SetControlActive(bool value)
        {
            controlActive = value;
            if (!value)
            {
                moveInput = Vector2.zero;
                sprinting = false;
                pressureHeld = false;
                CancelKickCharge();
            }
        }

        public void SetPressure(bool value)
        {
            if (sentOff || !controlActive) return;
            pressureHeld = value;
        }

        public void SetSentOff(bool value)
        {
            sentOff = value;
            if (value)
            {
                moveInput = Vector2.zero;
                sprinting = false;
                pressureHeld = false;
                CancelKickCharge();
            }
        }

        public bool IsSentOff => sentOff;
        public void SetMoveInput(Vector2 value)
        {
            if (controlActive && !sentOff) moveInput = Vector2.ClampMagnitude(value, 1f);
        }
        public void SetSprint(bool value) { if (controlActive && !sentOff) sprinting = value; }
        public void SetCloseControl(bool value) { closeControl = value; }
        public void ToggleCloseControl() { closeControl = !closeControl; }

        private bool CanPlayBall() =>
            ball != null && Vector3.Distance(transform.position, ball.transform.position) <= controlDistance + 0.35f;

        private Vector3 GetPassDirection()
        {
            if (passTarget != null)
            {
                Vector3 to = passTarget.position - ball.transform.position;
                to.y = 0f;
                if (to.sqrMagnitude > 0.001f) return to.normalized;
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