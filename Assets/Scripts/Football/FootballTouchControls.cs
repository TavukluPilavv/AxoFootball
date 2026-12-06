using UnityEngine;
using UnityEngine.UI;

namespace AxoFootball
{
    public class FootballTouchControls : MonoBehaviour
    {
        [SerializeField] private FootballPlayerController player;
        [SerializeField] private FootballTeamController teamController;
        [SerializeField] private FootballTackleController tackleController;

        [Header("Action labels")]
        [SerializeField] private Text kickActionLabel;
        [SerializeField] private Text sprintLabel;
        [SerializeField] private Text pressureLabel;

        [Header("Action bars")]
        [SerializeField] private Image kickPowerFill;
        [SerializeField] private Image sprintStateFill;
        [SerializeField] private Image pressureStateFill;

        [Header("Stamina display")]
        [SerializeField] private Image staminaFill;
        [SerializeField] private Text staminaLabel;

        [Header("Joystick")]
        [SerializeField, Min(0.05f)] private float joystickDoubleTapWindow = 0.32f;
        [SerializeField, Range(0.05f, 1f)] private float joystickTapThreshold = 0.2f;

        private float lastJoystickTapTime = -10f;
        private bool joystickWasPressed;
        private bool sprintActive;
        private bool pressureActive;

        private FootballPlayerController CurrentPlayer =>
            teamController != null && teamController.ActivePlayer != null ? teamController.ActivePlayer : player;

        private void Awake()
        {
            if (player != null) player.SetKeyboardInputEnabled(false);
            SetPowerBar(0f);
            SetStateBar(sprintStateFill, false);
            SetStateBar(pressureStateFill, false);
            SetStaminaBar(1f);
            RefreshLabels();
        }

        private void Update()
        {
            FootballPlayerController active = CurrentPlayer;
            SetPowerBar(active != null ? active.KickCharge01 : 0f);
            float stamina = active != null ? active.Stamina01 : 1f;
            SetStaminaBar(stamina);
            if (staminaLabel != null) staminaLabel.text = "DAYANIKLILIK " + Mathf.RoundToInt(stamina * 100f) + "%";
            if (kickActionLabel != null)
                kickActionLabel.text = active != null && active.IsChargingKick
                    ? active.ChargedKickLabel + "  " + Mathf.RoundToInt(active.KickCharge01 * 100f) + "%"
                    : "PAS / ŞUT";
        }

        public void Move(Vector2 direction)
        {
            FootballPlayerController active = CurrentPlayer;
            if (active == null) return;

            bool pressed = direction.sqrMagnitude >= joystickTapThreshold * joystickTapThreshold;
            if (pressed && !joystickWasPressed)
            {
                float now = Time.unscaledTime;
                if (now - lastJoystickTapTime <= joystickDoubleTapWindow)
                {
                    active.CancelKickCharge();
                    SetPowerBar(0f);
                    if (kickActionLabel != null) kickActionLabel.text = "PAS İPTAL";
                    lastJoystickTapTime = -10f;
                }
                else lastJoystickTapTime = now;
            }

            joystickWasPressed = pressed;
            active.SetMoveInput(direction);
        }

        public void StopMoving()
        {
            joystickWasPressed = false;
            if (CurrentPlayer != null) CurrentPlayer.SetMoveInput(Vector2.zero);
        }

        public void SprintPressed()
        {
            sprintActive = true;
            if (CurrentPlayer != null) CurrentPlayer.SetSprint(true);
            SetStateBar(sprintStateFill, true);
            RefreshLabels();
        }

        public void SprintReleased()
        {
            sprintActive = false;
            if (CurrentPlayer != null) CurrentPlayer.SetSprint(false);
            SetStateBar(sprintStateFill, false);
            RefreshLabels();
        }

        public void BeginGroundPass() => BeginCharge(FootballPlayerController.KickType.GroundPass);
        public void BeginLoftedPass() => BeginCharge(FootballPlayerController.KickType.LoftedPass);
        public void BeginThroughPass() => BeginCharge(FootballPlayerController.KickType.ThroughPass);
        public void BeginShot() => BeginCharge(FootballPlayerController.KickType.Shot);

        public void ReleaseKick()
        {
            if (CurrentPlayer != null) CurrentPlayer.ReleaseKickCharge();
            SetPowerBar(0f);
        }

        public void CancelKick()
        {
            if (CurrentPlayer != null) CurrentPlayer.CancelKickCharge();
            SetPowerBar(0f);
            if (kickActionLabel != null) kickActionLabel.text = "PAS İPTAL";
        }

        public void GroundPass() { if (CurrentPlayer != null) CurrentPlayer.Pass(false); }
        public void LoftedPass() { if (CurrentPlayer != null) CurrentPlayer.Pass(true); }
        public void ThroughPass() { if (CurrentPlayer != null) CurrentPlayer.ThroughPass(); }
        public void Shoot() { if (CurrentPlayer != null) CurrentPlayer.Shoot(); }
        public void Tackle() { if (tackleController != null) tackleController.TryTackle(); }
        public void ToggleCloseControl() { if (CurrentPlayer != null) CurrentPlayer.ToggleCloseControl(); }
        public void SwitchPlayer() { if (teamController != null) teamController.SwitchToClosestPlayer(); }
        public void SwitchToNextPlayer() { if (teamController != null) teamController.SwitchToNextPlayer(); }

        public void PressurePressed()
        {
            pressureActive = true;
            if (teamController != null) teamController.PressurePressed();
            else if (CurrentPlayer != null) CurrentPlayer.SetPressure(true);
            SetStateBar(pressureStateFill, true);
            RefreshLabels();
        }

        public void PressureReleased()
        {
            pressureActive = false;
            if (teamController != null) teamController.PressureReleased();
            else if (CurrentPlayer != null) CurrentPlayer.SetPressure(false);
            SetStateBar(pressureStateFill, false);
            RefreshLabels();
        }

        private void BeginCharge(FootballPlayerController.KickType type)
        {
            FootballPlayerController active = CurrentPlayer;
            if (active == null) return;
            active.BeginKickCharge(type);
            if (kickActionLabel != null) kickActionLabel.text = type.ToString().ToUpperInvariant();
        }

        private void RefreshLabels()
        {
            if (sprintLabel != null) sprintLabel.text = sprintActive ? "DEPAR: AÇIK" : "DEPAR";
            if (pressureLabel != null) pressureLabel.text = pressureActive ? "BASKI: AÇIK" : "BASKI";
        }

        private void SetPowerBar(float value)
        {
            if (kickPowerFill != null) kickPowerFill.fillAmount = Mathf.Clamp01(value);
        }

        private void SetStaminaBar(float value)
        {
            if (staminaFill != null) staminaFill.fillAmount = Mathf.Clamp01(value);
        }

        private void SetStateBar(Image bar, bool active)
        {
            if (bar != null) bar.fillAmount = active ? 1f : 0f;
        }
    }
}