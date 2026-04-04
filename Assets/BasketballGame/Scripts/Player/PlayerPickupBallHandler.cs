using BasketballGame.Ball;
using UnityEngine;

namespace BasketballGame.Player
{
    public class PlayerPickupBallHandler : MonoBehaviour
    {
        private PlayerService PlayerService => PlayerService.Instance;
        
        [SerializeField] private Transform ballHoldPoint;
        [SerializeField] private float pickupRange = 2f;
        [SerializeField] private LayerMask ballLayer;

        private BallPickupHandler _currentBall;

        public bool HasBall => _currentBall != null;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (_currentBall == null)
                    TryPickupBall();
                else
                    DropBall();
            }
        }

        private void TryPickupBall()
        {
            Collider[] hits = new Collider[1];
            var size = Physics.OverlapSphereNonAlloc(transform.position, pickupRange, hits, ballLayer);

            if (size == 0) 
                return;

            var ball = hits[0].GetComponent<BallPickupHandler>();
            if (ball == null) 
                return;

            PickupBall(ball);
            PlayerService.OnPickUpBall(ball.gameObject);
        }

        private void PickupBall(BallPickupHandler ball)
        {
            _currentBall = ball;
            ball.AttachTo(ballHoldPoint);
        }

        private void DropBall()
        {
            _currentBall.Detach();
            _currentBall = null;
            PlayerService.OnDropBall();
        }
    }
}