using UnityEngine;

namespace AxoFootball
{
    [RequireComponent(typeof(Rigidbody))]
    public class FootballBall : MonoBehaviour
    {
        [SerializeField] private float groundPassForce = 8f;
        [SerializeField] private float loftPassForce = 9f;
        [SerializeField] private float shotForce = 15f;
        [SerializeField] private float shotLift = 0.12f;
        [SerializeField, Range(0f, 1f)] private float momentumRetentionOnKick = 0.25f;

        private Rigidbody body;
        public Rigidbody Body => body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.maxAngularVelocity = 30f;
        }

        public void Kick(Vector3 direction, float force, float lift = 0f)
        {
            if (direction.sqrMagnitude < 0.001f) return;

            body.isKinematic = false;

            // Reduce leftover movement so a new pass or shot follows its intended direction.
            Vector3 velocity = body.velocity * momentumRetentionOnKick;
            body.velocity = velocity;

            Vector3 launchDirection = (direction.normalized + Vector3.up * lift).normalized;
            body.AddForce(launchDirection * force, ForceMode.Impulse);
        }

        public void GroundPass(Vector3 direction) => Kick(direction, groundPassForce);
        public void LoftedPass(Vector3 direction) => Kick(direction, loftPassForce, 0.32f);
        public void Shoot(Vector3 direction) => Kick(direction, shotForce, shotLift);
    }
}
