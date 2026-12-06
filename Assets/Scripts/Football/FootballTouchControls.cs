using UnityEngine;
using UnityEngine.UI;

namespace AxoFootball
{
    public class FootballTouchControls : MonoBehaviour
    {
        [SerializeField] private FootballPlayerController player;
        [SerializeField] private FootballTeamController teamController;
        [Header("Kick power UI")]
        [SerializeField] private Image kickPowerFill;
        [SerializeField] private float joystickDoubleTapWindow = 0.32f;
        [SerializeField] private float joystickTapThreshold = 0.2f;

        private float lastJoystickTapTime = -10f;
        private bool joystickWasPressed;
        private FootballPlayerController CurrentPlayer =>
            teamController != null && teamController.ActivePlayer != null ? teamController.ActivePlayer : player;

        private void Awake()
        {
            if (player != null) player.SetKeyboardInputEnabled(false);
            SetPowerBar(0f);
        }

        private void Update()
        {
            if (kickPowerFill != null && CurrentPlayer != null) SetPowerBar(CurrentPlayer.KickCharge01);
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

        public void SprintPressed() { if (CurrentPlayer != null) CurrentPlayer.SetSprint(true); }
        public void SprintReleased() { if (CurrentPlayer != null) CurrentPlayer.SetSprint(false); }
        public void BeginGroundPass() => BeginCharge(FootballPlayerController.KickType.GroundPass);
        public void BeginLoftedPass() => BeginCharge(FootballPlayerController.KickType.LoftedPass);
        public void BeginThroughPass() => BeginCharge(FootballPlayerController.KickType.ThroughPass);
        public void BeginShot() => BeginCharge(FootballPlayerController.KickType.Shot);
        public void ReleaseKick() { if (CurrentPlayer != null) CurrentPlayer.ReleaseKickCharge(); SetPowerBar(0f); }
        public void CancelKick() { if (CurrentPlayer != null) CurrentPlayer.CancelKickCharge(); SetPowerBar(0f); }
        public void GroundPass() { if (CurrentPlayer != null) CurrentPlayer.Pass(false); }
        public void LoftedPass() { if (CurrentPlayer != null) CurrentPlayer.Pass(true); }
        public void ThroughPass() { if (CurrentPlayer != null) CurrentPlayer.ThroughPass(); }
        public void Shoot() { if (CurrentPlayer != null) CurrentPlayer.Shoot(); }
        public void ToggleCloseControl() { if (CurrentPlayer != null) CurrentPlayer.ToggleCloseControl(); }
        public void SwitchPlayer() { if (teamController != null) teamController.SwitchToClosestPlayer(); }
        public void SwitchToNextPlayer() { if (teamController != null) teamController.SwitchToNextPlayer(); }
        public void PressurePressed() { if (teamController != null) teamController.PressurePressed(); }
        public void PressureReleased() { if (teamController != null) teamController.PressureReleased(); }

        private void BeginCharge(FootballPlayerController.KickType type)
        {
            if (CurrentPlayer != null) CurrentPlayer.BeginKickCharge(type);
        }

        private void SetPowerBar(float value)
        {
            if (kickPowerFill != null) kickPowerFill.fillAmount = Mathf.Clamp01(value);
        }
    }
}