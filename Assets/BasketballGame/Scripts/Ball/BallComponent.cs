using UnityEngine;

namespace BasketballGame.Ball
{
    public class BallComponent : MonoBehaviour
    {
        protected Rigidbody Rigidbody;

        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody>();
        }
    }
}