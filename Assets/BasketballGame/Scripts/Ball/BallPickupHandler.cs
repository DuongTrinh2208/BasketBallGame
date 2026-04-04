using BasketballGame.World;
using UnityEngine;

namespace BasketballGame.Ball
{
    public class BallPickupHandler : BallComponent
    {
        private WorldSystem WorldSystem => WorldSystem.Instance;
        public void AttachTo(Transform parent)
        {
            Rigidbody.linearVelocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
            Rigidbody.interpolation = RigidbodyInterpolation.None;
            Rigidbody.useGravity = false;
            Rigidbody.isKinematic = true;

            transform.SetParent(parent);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        public void Detach()
        {
            transform.SetParent(WorldSystem.root);
            Rigidbody.isKinematic = false;
            Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            Rigidbody.useGravity = true;
        }
    }
}