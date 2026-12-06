using UnityEngine;

namespace AxoFootball
{
    public class FootballCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 7f, -8f);
        [SerializeField] private float smoothSpeed = 6f;
        [SerializeField] private float lookHeight = 1.2f;

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.position + target.TransformDirection(offset);
            transform.position = Vector3.Lerp(transform.position, desired,
                smoothSpeed * Time.deltaTime);
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(lookPoint - transform.position),
                smoothSpeed * Time.deltaTime);
        }
    }
}
