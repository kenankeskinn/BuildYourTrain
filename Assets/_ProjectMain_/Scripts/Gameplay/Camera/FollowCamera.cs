using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class FollowCamera : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform target;

        [Header("Settings")]
        [SerializeField] private float viewSharpness = 4f;

        private float forwardOffset;
        private Transform view;

        private void Awake()
        {
            forwardOffset = transform.position.z - target.position.z;
        }

        private void LateUpdate()
        {
            if (view != null)
            {
                float blend = 1f - Mathf.Exp(-viewSharpness * Time.deltaTime);
                transform.SetPositionAndRotation(
                    Vector3.Lerp(transform.position, view.position, blend),
                    Quaternion.Slerp(transform.rotation, view.rotation, blend));
                return;
            }

            Vector3 position = transform.position;
            position.z = target.position.z + forwardOffset;
            transform.position = position;
        }

        public void MoveTo(Transform newView)
        {
            view = newView;
        }
    }
}
