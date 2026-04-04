using BasketballGame.World;
using UnityEngine;

namespace BasketballGame.Ball
{
    public class BallShootHandler : BallComponent
    {
        private WorldSystem WorldSystem => WorldSystem.Instance;
        
        [SerializeField]
        private BallTrail ballTrail;
        public void Shoot(Vector3 velocity, float backSpinTorque = 0f, Transform shootReference = null)
        {
            transform.SetParent(WorldSystem.root);
            Rigidbody.isKinematic = false;
            Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            Rigidbody.useGravity = true;
            Rigidbody.linearVelocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;

            Rigidbody.AddForce(velocity, ForceMode.VelocityChange);

            if (shootReference != null && backSpinTorque != 0f)
            {
                Rigidbody.AddTorque(-shootReference.right * backSpinTorque, ForceMode.Impulse);
            }
            
            ballTrail.PlayTrail();
        }
    }
}