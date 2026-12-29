using UnityEngine;

namespace Lazaro.Gameplay
{
    public sealed class PrototypeCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(10f, 12f, -10f);

        public void Configure(Transform actor)
        {
            target = actor;
            Follow();
        }

        private void LateUpdate() => Follow();

        private void Follow()
        {
            if (target == null) return;
            Vector3 focus = target.position + Vector3.up;
            transform.SetPositionAndRotation(focus + offset, Quaternion.LookRotation(-offset));
        }
    }
}
