using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Collider))]
    public class FootballGoalTrigger : MonoBehaviour
    {
        [SerializeField] private FootballMatchManager matchManager;
        [SerializeField, Range(0, 1)] private int scoringTeam;

        private void Reset()
        {
            Collider goalCollider = GetComponent<Collider>();
            goalCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (matchManager == null) return;
            FootballBall ball = other.GetComponent<FootballBall>();
            if (ball == null) ball = other.GetComponentInParent<FootballBall>();
            if (ball != null) matchManager.RegisterGoal(scoringTeam);
        }
    }
}