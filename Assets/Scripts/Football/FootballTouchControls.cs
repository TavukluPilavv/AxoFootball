using UnityEngine;

namespace AxoFootball
{
    // Connect UI joystick and button events to these public methods in the Unity Inspector.
    public class FootballTouchControls : MonoBehaviour
    {
        [SerializeField] private FootballPlayerController player;

        private void Awake()
        {
            if (player != null) player.SetKeyboardInputEnabled(false);
        }

        public void Move(Vector2 direction)
        {
            if (player != null) player.SetMoveInput(direction);
        }

        public void StopMoving()
        {
            if (player != null) player.SetMoveInput(Vector2.zero);
        }

        public void SprintPressed()
        {
            if (player != null) player.SetSprint(true);
        }

        public void SprintReleased()
        {
            if (player != null) player.SetSprint(false);
        }

        public void GroundPass()
        {
            if (player != null) player.Pass(false);
        }

        public void LoftedPass()
        {
            if (player != null) player.Pass(true);
        }

        public void Shoot()
        {
            if (player != null) player.Shoot();
        }

        public void ToggleCloseControl()
        {
            if (player != null) player.SetCloseControl(true);
        }
    }
}
