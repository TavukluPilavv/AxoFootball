using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(FootballPlayerController))]
    public class FootballTackleController : MonoBehaviour
    {
        [SerializeField] private FootballBall ball;
        [SerializeField, Min(0.5f)] private float tackleRange = 1.8f;
        [SerializeField, Range(0f, 180f)] private float tackleAngle = 110f;
        [SerializeField, Min(0f)] private float cooldown = 1.1f;
        [SerializeField, Min(0f)] private float ballImpulse = 4.5f;
        [SerializeField, Min(0f)] private float liftImpulse = 0.25f;

        private FootballPlayerController player;
        private float nextTackleTime;

        public bool CanTackle => player != null && !player.IsSentOff && Time.time >= nextTackleTime;

        private void Awake()
        {
            player = GetComponent<FootballPlayerController>();
        }

        public bool TryTackle()
        {
            if (!CanTackle || ball == null || ball.Body == null) return false;

            Vector3 toBall = ball.transform.position - transform.position;
            toBall.y = 0f;
            if (toBall.sqrMagnitude > tackleRange * tackleRange) return false;
            if (toBall.sqrMagnitude < 0.001f) toBall = transform.forward;
            if (Vector3.Angle(transform.forward, toBall) > tackleAngle * 0.5f) return false;

            Vector3 impulseDirection = (toBall.normalized + transform.forward * 0.35f + Vector3.up * liftImpulse).normalized;
            ball.Body.isKinematic = false;
            ball.Body.AddForce(impulseDirection * ballImpulse, ForceMode.Impulse);
            nextTackleTime = Time.time + cooldown;
            return true;
        }

        public void SetBall(FootballBall targetBall) { ball = targetBall; }
    }
}
