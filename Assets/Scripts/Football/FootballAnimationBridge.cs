using UnityEngine;

namespace AxoFootball
{
    // Connect an Animator and create matching parameters in its Animator Controller.
    public class FootballAnimationBridge : MonoBehaviour
    {
        [SerializeField] private FootballPlayerController player;
        [SerializeField] private Animator animator;
        [SerializeField, Min(0.01f)] private float speedDampTime = 0.12f;

        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int Sprinting = Animator.StringToHash("Sprinting");
        private static readonly int HasBall = Animator.StringToHash("HasBall");
        private static readonly int Pressuring = Animator.StringToHash("Pressuring");
        private static readonly int ChargingKick = Animator.StringToHash("ChargingKick");

        private void Reset()
        {
            if (player == null) player = GetComponent<FootballPlayerController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            if (player == null || animator == null) return;
            animator.SetFloat(Speed, player.Movement01, speedDampTime, Time.deltaTime);
            animator.SetBool(Sprinting, player.IsSprinting);
            animator.SetBool(HasBall, player.HasBall);
            animator.SetBool(Pressuring, player.IsPressuring);
            animator.SetBool(ChargingKick, player.IsChargingKick);
        }
    }
}