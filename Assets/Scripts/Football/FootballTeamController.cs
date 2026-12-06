using UnityEngine;

namespace AxoFootball
{
    // Add the players from one team in the Inspector, then connect the mobile switch/pressure buttons.
    public class FootballTeamController : MonoBehaviour
    {
        [SerializeField] private FootballPlayerController[] teamPlayers;
        [SerializeField] private FootballBall ball;
        [SerializeField] private int startingPlayerIndex;
        [SerializeField] private float switchSearchRadius = 100f;

        private int activeIndex;
        public FootballPlayerController ActivePlayer =>
            teamPlayers != null && teamPlayers.Length > 0 && activeIndex >= 0 && activeIndex < teamPlayers.Length
                ? teamPlayers[activeIndex] : null;

        private void Awake()
        {
            if (teamPlayers == null || teamPlayers.Length == 0) return;
            activeIndex = Mathf.Clamp(startingPlayerIndex, 0, teamPlayers.Length - 1);
            ApplyActivePlayer();
        }

        public void SwitchToNextPlayer()
        {
            if (teamPlayers == null || teamPlayers.Length < 2) return;
            activeIndex = (activeIndex + 1) % teamPlayers.Length;
            ApplyActivePlayer();
        }

        public void SwitchToClosestPlayer()
        {
            if (ball == null || teamPlayers == null || teamPlayers.Length == 0) return;
            int closest = activeIndex;
            float bestDistance = switchSearchRadius * switchSearchRadius;
            for (int i = 0; i < teamPlayers.Length; i++)
            {
                if (teamPlayers[i] == null) continue;
                float distance = (teamPlayers[i].transform.position - ball.transform.position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; closest = i; }
            }
            activeIndex = closest;
            ApplyActivePlayer();
        }

        public void PressurePressed()
        {
            if (ActivePlayer != null) ActivePlayer.SetPressure(true);
        }

        public void PressureReleased()
        {
            if (ActivePlayer != null) ActivePlayer.SetPressure(false);
        }

        private void ApplyActivePlayer()
        {
            for (int i = 0; i < teamPlayers.Length; i++)
            {
                if (teamPlayers[i] == null) continue;
                teamPlayers[i].SetKeyboardInputEnabled(false);
                teamPlayers[i].SetControlActive(i == activeIndex);
            }
        }
    }
}