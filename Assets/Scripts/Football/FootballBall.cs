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
            body.AddForce((direction.normalized + Vector3.up * lift).normalized * force,
                ForceMode.Impulse);
        }

        public void GroundPass(Vector3 direction) => Kick(direction, groundPassForce);
        public void LoftedPass(Vector3 direction) => Kick(direction, loftPassForce, 0.32f);
        public void Shoot(Vector3 direction) => Kick(direction, shotForce, shotLift);
    }
}
