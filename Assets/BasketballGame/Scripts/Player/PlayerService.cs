using BasketballGame.Ball;
using UnityEngine;

namespace BasketballGame.Player
{
    public class PlayerService : MonoBehaviour
    {
        public static PlayerService Instance;

        [SerializeField] 
        private PlayerPickupBallHandler pickupBallHandler;
        [SerializeField] 
        private PlayerShootBallHandler shootBallHandler;
        [SerializeField]
        private PlayerPickupBallAnimation pickupBallAnimation;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        
        public bool HasBall => pickupBallHandler.HasBall;

        public void OnPickUpBall(GameObject ball)
        {
            shootBallHandler.SetBallHandler(ball.GetComponent<BallShootHandler>());
            pickupBallAnimation.SetHolding(true);
        }

        public void OnDropBall()
        {
            shootBallHandler.SetBallHandler(null);
            pickupBallAnimation.SetHolding(false);
        }

        public void OnShootBall()
        {
            pickupBallAnimation.SetHolding(false);
        }
        
        private void OnDestroy()
        {
            Instance = null;
        }
    }
}