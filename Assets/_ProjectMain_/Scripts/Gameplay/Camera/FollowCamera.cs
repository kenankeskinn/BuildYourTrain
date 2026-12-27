using UnityEngine;

namespace BuildYourTrain.Gameplay
{
    public class FollowCamera : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform target;

        private float forwardOffset;

        private void Awake()
        {
            forwardOffset = transform.position.z - target.position.z;
        }

        private void LateUpdate()
        {
            Vector3 position = transform.position;
            position.z = target.position.z + forwardOffset;
            transform.position = position;
        }
    }
}
